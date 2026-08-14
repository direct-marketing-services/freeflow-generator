using DMS.Api.Configuration;
using Serilog;
using Serilog.Core;
using Serilog.Events;

namespace DMS.Api.Tests;

public class SensitiveDataDestructuringPolicyTests
{
    [Fact]
    public void Destructure_RedactsPasswordProperty()
    {
        var events = CaptureLogEvents(log =>
        {
            log.Information("User created {@User}", new { UserName = "alice", Password = "secret123" });
        });

        var rendered = events.Single().RenderMessage();
        Assert.DoesNotContain("secret123", rendered);
        Assert.Contains("[REDACTED]", rendered);
    }

    [Fact]
    public void Destructure_RedactsSenderEmailPasswordProperty()
    {
        var events = CaptureLogEvents(log =>
        {
            log.Information("SMTP config {@Config}", new { Host = "smtp.example.com", SenderEmailPassword = "mailpass" });
        });

        var rendered = events.Single().RenderMessage();
        Assert.DoesNotContain("mailpass", rendered);
        Assert.Contains("[REDACTED]", rendered);
    }

    [Fact]
    public void Destructure_RedactsConnectionStringProperty()
    {
        var events = CaptureLogEvents(log =>
        {
            log.Information("DB config {@Config}", new { Name = "DmsDb", ConnectionString = "Server=db;Password=dbsecret;" });
        });

        var rendered = events.Single().RenderMessage();
        Assert.DoesNotContain("dbsecret", rendered);
        Assert.Contains("[REDACTED]", rendered);
    }

    [Fact]
    public void Destructure_KeepsNonSensitiveProperties()
    {
        var events = CaptureLogEvents(log =>
        {
            log.Information("User created {@User}", new { UserName = "alice", Password = "secret123" });
        });

        var rendered = events.Single().RenderMessage();
        Assert.Contains("alice", rendered);
    }

    private static List<LogEvent> CaptureLogEvents(Action<ILogger> writeAction)
    {
        var events = new List<LogEvent>();
        var logger = new LoggerConfiguration()
            .Destructure.With(new SensitiveDataDestructuringPolicy())
            .WriteTo.Sink(new DelegatingSink(events.Add))
            .CreateLogger();

        writeAction(logger);
        return events;
    }

    private sealed class DelegatingSink : ILogEventSink
    {
        private readonly Action<LogEvent> _onEmit;

        public DelegatingSink(Action<LogEvent> onEmit)
        {
            _onEmit = onEmit;
        }

        public void Emit(LogEvent logEvent) => _onEmit(logEvent);
    }
}
