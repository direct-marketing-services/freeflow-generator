namespace DMS.DocumentGeneration;

public sealed class CountryModuleRegistry
{
    private readonly Dictionary<string, ICountryModule> _modules;

    public CountryModuleRegistry(IEnumerable<ICountryModule> modules)
    {
        _modules = modules.ToDictionary(m => m.CountryCode, StringComparer.OrdinalIgnoreCase);
    }

    public ICountryModule Resolve(string countryCode)
    {
        if (!_modules.TryGetValue(countryCode, out var module))
        {
            throw new NotSupportedException($"Country module '{countryCode}' is not registered.");
        }

        return module;
    }

    public bool IsSupported(string countryCode) => _modules.ContainsKey(countryCode);

    public IReadOnlyCollection<string> SupportedCountryCodes => _modules.Keys;
}
