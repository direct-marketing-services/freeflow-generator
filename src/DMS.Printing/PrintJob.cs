namespace DMS.Printing;

/// <summary>
/// Represents a print job to be dispatched.
/// </summary>
public record PrintJob
{
    /// <summary>
    /// Absolute path to the file to print.
    /// </summary>
    public string FilePath { get; init; } = string.Empty;

    /// <summary>
    /// Printer hostname or IP address.
    /// </summary>
    public string PrinterHost { get; init; } = string.Empty;

    /// <summary>
    /// Printer port (default 515 for LPR).
    /// </summary>
    public int PrinterPort { get; init; } = 515;

    /// <summary>
    /// Print queue name.
    /// </summary>
    public string QueueName { get; init; } = string.Empty;
}
