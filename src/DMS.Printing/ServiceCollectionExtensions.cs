using Microsoft.Extensions.DependencyInjection;

namespace DMS.Printing;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPrinting(
        this IServiceCollection services,
        Action<PrintingOptions> configure)
    {
        var options = new PrintingOptions();
        configure(options);
        services.AddSingleton(options);
        services.AddSingleton<IPrintDispatcher>(sp =>
            new LprPrintDispatcher(sp.GetRequiredService<PrintingOptions>()));
        return services;
    }
}
