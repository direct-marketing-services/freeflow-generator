namespace DMS.Printing;

/// <summary>
/// Configuration options for printing.
/// </summary>
public class PrintingOptions
{
    /// <summary>
    /// Printer hostname or IP address.
    /// </summary>
    public string PrinterHost { get; set; } = string.Empty;

    /// <summary>
    /// Printer port (default 515 for LPR).
    /// </summary>
    public int PrinterPort { get; set; } = 515;

    /// <summary>
    /// Timeout in milliseconds for printer communication.
    /// </summary>
    public int TimeoutMs { get; set; } = 10000;

    /// <summary>
    /// Directory whitelist for allowed file paths.
    /// </summary>
    public string OutputDirectory { get; set; } = string.Empty;

    /// <summary>
    /// Map of logical queue keys to actual printer queue names.
    /// </summary>
    public Dictionary<string, string> QueueMap { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
