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
            var buffer = new byte[4096];

            // Read receive-job command
            var read = await stream.ReadAsync(buffer);
            receivedBytes.AddRange(buffer.Take(read));
            stream.WriteByte(0); // ack

            // Read control subfile
            read = await stream.ReadAsync(buffer);
            receivedBytes.AddRange(buffer.Take(read));
            stream.WriteByte(0); // ack

            // Read data subfile
            read = await stream.ReadAsync(buffer);
            receivedBytes.AddRange(buffer.Take(read));
            stream.WriteByte(0); // ack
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
}
