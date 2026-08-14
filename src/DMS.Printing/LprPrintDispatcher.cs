using System.Net.Sockets;
using System.Text;

namespace DMS.Printing;

public sealed class LprPrintDispatcher : IPrintDispatcher
{
    private readonly PrintingOptions _options;

    public LprPrintDispatcher(PrintingOptions options)
    {
        _options = options;
    }

    public async Task<PrintResult> DispatchAsync(PrintJob job, CancellationToken ct = default)
    {
        if (!PrintPathValidator.IsValid(job.FilePath, _options.OutputDirectory, out var validationError))
        {
            return PrintResult.Failed(validationError!);
        }

        try
        {
            var host = !string.IsNullOrEmpty(job.PrinterHost) ? job.PrinterHost : _options.PrinterHost;
            var port = job.PrinterPort > 0 ? job.PrinterPort : _options.PrinterPort;
            var queue = !string.IsNullOrEmpty(job.QueueName) ? job.QueueName : "default";

            using var client = new TcpClient();
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(_options.TimeoutMs);

            await client.ConnectAsync(host, port, timeoutCts.Token);
            await using var stream = client.GetStream();

            var fileBytes = await File.ReadAllBytesAsync(job.FilePath, timeoutCts.Token);
            var fileName = Path.GetFileName(job.FilePath);
            var hostname = Environment.MachineName;
            var seq = new Random().Next(100, 999);

            // Step 1: Send receive-job command: \x02<queue>\n
            var receiveJob = Encoding.ASCII.GetBytes($"\x02{queue}\n");
            await stream.WriteAsync(receiveJob, timeoutCts.Token);

            // Step 2: Receive acknowledgment
            var ack = await ReadAckAsync(stream, timeoutCts.Token);
            if (ack != 0)
                return PrintResult.Failed($"Printer rejected receive-job command (ack: {ack})");

            // Step 3: Send control subfile: \x02N cfA<seq><hostname>\n + control content
            var controlFile = Encoding.ASCII.GetBytes($"H{hostname}\nP{fileName}\n");
            var controlHeader = Encoding.ASCII.GetBytes($"\x02N cfA{seq}{hostname}\n");
            await stream.WriteAsync(controlHeader, timeoutCts.Token);
            await stream.WriteAsync(controlFile, timeoutCts.Token);
            await stream.WriteAsync(new byte[] { 0x00 }, timeoutCts.Token);

            ack = await ReadAckAsync(stream, timeoutCts.Token);
            if (ack != 0)
                return PrintResult.Failed($"Printer rejected control subfile (ack: {ack})");

            // Step 4: Send data subfile: \x03<size> dfA<seq><hostname>\n + file bytes + \x00
            var dataHeader = Encoding.ASCII.GetBytes($"\x03{fileBytes.Length} dfA{seq}{hostname}\n");
            await stream.WriteAsync(dataHeader, timeoutCts.Token);
            await stream.WriteAsync(fileBytes, timeoutCts.Token);
            await stream.WriteAsync(new byte[] { 0x00 }, timeoutCts.Token);

            ack = await ReadAckAsync(stream, timeoutCts.Token);
            if (ack != 0)
                return PrintResult.Failed($"Printer rejected data subfile (ack: {ack})");

            return PrintResult.Successful();
        }
        catch (OperationCanceledException)
        {
            return PrintResult.Failed("Print operation timed out or was cancelled.");
        }
        catch (Exception ex) when (ex is SocketException or IOException)
        {
            return PrintResult.Failed($"Printer connection failed: {ex.Message}");
        }
    }

    private static async Task<byte> ReadAckAsync(NetworkStream stream, CancellationToken ct)
    {
        var buffer = new byte[1];
        var read = await stream.ReadAsync(buffer, ct);
        return read == 0 ? (byte)0xFF : buffer[0];
    }
}
