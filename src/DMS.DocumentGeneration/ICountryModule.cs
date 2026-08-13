namespace DMS.DocumentGeneration;

public interface ICountryModule
{
    string CountryCode { get; }
    Task<GenerationResult> GenerateAsync(GenerationRequest request, CancellationToken ct = default);
    Task<PreviewResult> PreviewAsync(GenerationRequest request, CancellationToken ct = default);
}
