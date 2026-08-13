namespace DMS.DocumentGeneration;

public record GenerationRequest
{
    public string CountryCode { get; init; } = string.Empty;
    public string DocumentType { get; init; } = string.Empty;
    public List<InvoiceRecord> Records { get; init; } = new();
}
