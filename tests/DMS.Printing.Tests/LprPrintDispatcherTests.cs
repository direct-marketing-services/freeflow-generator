using System.Net;
using System.Net.Sockets;
using System.Text;
using DMS.Printing;

namespace DMS.Printing.Tests;

public class LprPrintDispatcherTests
{
    [Fact]
    public async Task DispatchAsync_SendsCorrectProtocolBytes()
    {
        var port = GetFreePort();
        var receivedBytes = new List<byte>();

        using var listener = new TcpListener(IPAddress.Loopback, port);
        listener.Start();

        var serverTask = Task.Run(async () =>
        {
            using var client = await listener.AcceptSocketAsync();
            using var stream = new NetworkStream(client);

            // Read receive-job command until newline
            var line = await ReadLineAsync(stream);
            receivedBytes.AddRange(line);
            await stream.WriteAsync(new byte[] { 0 });

            // Read control subfile until terminating null byte
            var control = await ReadUntilNullAsync(stream);
            receivedBytes.AddRange(control);
            await stream.WriteAsync(new byte[] { 0 });

            // Read data subfile until terminating null byte
            var data = await ReadUntilNullAsync(stream);
            receivedBytes.AddRange(data);
            await stream.WriteAsync(new byte[] { 0 });
        });

        var tempDir = Path.GetTempPath();
        var tempFile = Path.Combine(tempDir, $"dms-protocol-{Guid.NewGuid()}.txt");
        await File.WriteAllTextAsync(tempFile, "test content");

        var dispatcher = new LprPrintDispatcher(new PrintingOptions
        {
            PrinterHost = "127.0.0.1",
            PrinterPort = port,
            TimeoutMs = 5000,
            OutputDirectory = tempDir
        });

        try
        {
            var result = await dispatcher.DispatchAsync(new PrintJob
            {
                FilePath = tempFile,
                PrinterHost = "127.0.0.1",
                PrinterPort = port,
                QueueName = "TEST_QUEUE"
            });

            await serverTask.WaitAsync(TimeSpan.FromSeconds(5));

            Assert.True(result.Success);
            Assert.Null(result.ErrorMessage);

            // Verify protocol bytes
            var data = receivedBytes.ToArray();
            Assert.Equal(0x02, data[0]); // receive-job command
            var queueName = Encoding.ASCII.GetString(data.Skip(1).TakeWhile(b => b != '\n').ToArray());
            Assert.Equal("TEST_QUEUE", queueName);
        }
        finally
        {
            File.Delete(tempFile);
            listener.Stop();
        }
    }

    [Fact]
    public async Task DispatchAsync_ConnectionFailure_ReturnsError()
    {
        var tempDir = Path.GetTempPath();
        var tempFile = Path.Combine(tempDir, $"dms-test-{Guid.NewGuid()}.txt");
        await File.WriteAllTextAsync(tempFile, "test content");

        var dispatcher = new LprPrintDispatcher(new PrintingOptions
        {
            PrinterHost = "127.0.0.1",
            PrinterPort = 1, // nothing listening
            TimeoutMs = 1000,
            OutputDirectory = tempDir
        });

        try
        {
            var result = await dispatcher.DispatchAsync(new PrintJob
            {
                FilePath = tempFile,
                PrinterHost = "127.0.0.1",
                PrinterPort = 1
            });

            Assert.False(result.Success);
            Assert.NotNull(result.ErrorMessage);
            Assert.Contains("failed", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            File.Delete(tempFile);
        }
    }

    [Fact]
    public async Task DispatchAsync_Timeout_ReturnsError()
    {
        var port = GetFreePort();

        using var listener = new TcpListener(IPAddress.Loopback, port);
        listener.Start();

        var serverTask = Task.Run(async () =>
        {
            using var client = await listener.AcceptSocketAsync();
            // Accept but never respond — simulate stalled printer
            await Task.Delay(30000);
        });

        var tempDir = Path.GetTempPath();
        var tempFile = Path.Combine(tempDir, $"dms-timeout-{Guid.NewGuid()}.txt");
        await File.WriteAllTextAsync(tempFile, "test");

        var dispatcher = new LprPrintDispatcher(new PrintingOptions
        {
            PrinterHost = "127.0.0.1",
            PrinterPort = port,
            TimeoutMs = 500,
            OutputDirectory = tempDir
        });

        try
        {
            var result = await dispatcher.DispatchAsync(new PrintJob
            {
                FilePath = tempFile,
                PrinterHost = "127.0.0.1",
                PrinterPort = port
            });

            Assert.False(result.Success);
            Assert.NotNull(result.ErrorMessage);
            Assert.Contains("timed out", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            File.Delete(tempFile);
            listener.Stop();
        }
    }

    private static int GetFreePort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private static async Task<byte[]> ReadLineAsync(NetworkStream stream)
    {
        var bytes = new List<byte>();
        var buffer = new byte[1];
        while (true)
        {
            var read = await stream.ReadAsync(buffer);
            if (read == 0) break;
            bytes.Add(buffer[0]);
            if (buffer[0] == (byte)'\n') break;
        }
        return bytes.ToArray();
    }

    private static async Task<byte[]> ReadUntilNullAsync(NetworkStream stream)
    {
        var bytes = new List<byte>();
        var buffer = new byte[1];
        while (true)
        {
            var read = await stream.ReadAsync(buffer);
            if (read == 0) break;
            if (buffer[0] == 0) break;
            bytes.Add(buffer[0]);
        }
        return bytes.ToArray();
    }
}
