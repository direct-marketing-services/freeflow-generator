namespace DMS.DocumentGeneration;

public record PreviewResult
{
    public bool Success { get; init; }
    public string? HtmlPreview { get; init; }
    public string? ErrorMessage { get; init; }
    public int RecordCount { get; init; }
}
