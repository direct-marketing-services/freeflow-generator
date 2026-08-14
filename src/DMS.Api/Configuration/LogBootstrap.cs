using Serilog;

namespace DMS.Api.Configuration;

public static class LogBootstrap
{
    public static void ConfigureLogging(HostBuilderContext context, LoggerConfiguration config)
    {
        config.ReadFrom.Configuration(context.Configuration)
            .Enrich.FromLogContext()
            .Destructure.With(new SensitiveDataDestructuringPolicy())
            .WriteTo.Console()
            .WriteTo.File("logs/dms-.log", rollingInterval: RollingInterval.Day);
    }
}
