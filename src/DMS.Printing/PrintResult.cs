namespace DMS.Printing;

/// <summary>
/// Result of a print dispatch operation.
/// </summary>
public record PrintResult
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }

    public static PrintResult Successful() => new() { Success = true };

    public static PrintResult Failed(string error) => new() { Success = false, ErrorMessage = error };
}
