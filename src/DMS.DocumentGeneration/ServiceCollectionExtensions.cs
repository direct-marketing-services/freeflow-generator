using Microsoft.Extensions.DependencyInjection;

namespace DMS.DocumentGeneration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDocumentGeneration(this IServiceCollection services)
    {
        services.AddSingleton<CountryModuleRegistry>();
        return services;
    }
}
