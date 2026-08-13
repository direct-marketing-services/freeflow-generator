using DMS.DocumentGeneration.CountryModules;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DMS.DocumentGeneration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDocumentGeneration(this IServiceCollection services)
    {
        services.TryAddSingleton<HungaryVatCalculator>();
        services.TryAddSingleton<ICountryModule, HungaryModule>();
        services.AddSingleton<CountryModuleRegistry>(sp =>
        {
            var modules = sp.GetServices<ICountryModule>();
            return new CountryModuleRegistry(modules);
        });
        return services;
    }
}
