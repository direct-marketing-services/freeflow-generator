namespace DMS.DocumentGeneration;

public record GenerationResult
{
    public bool Success { get; init; }
    public string? OutputFilePath { get; init; }
    public byte[]? OutputBytes { get; init; }
    public int RecordCount { get; init; }
    public decimal TotalAmount { get; init; }
    public string? ErrorMessage { get; init; }
}
