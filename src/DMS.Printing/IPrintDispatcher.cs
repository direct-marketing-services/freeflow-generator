namespace DMS.Printing;

/// <summary>
/// Dispatches print jobs to a printer.
/// </summary>
public interface IPrintDispatcher
{
    /// <summary>
    /// Dispatches the given print job asynchronously.
    /// </summary>
    Task<PrintResult> DispatchAsync(PrintJob job, CancellationToken ct = default);
}
