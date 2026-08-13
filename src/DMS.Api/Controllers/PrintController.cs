using DMS.Printing;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrintController : ControllerBase
{
    private readonly PrintingOptions _options;
    private readonly IPrintDispatcher _dispatcher;

    public PrintController(PrintingOptions options, IPrintDispatcher dispatcher)
    {
        _options = options;
        _dispatcher = dispatcher;
    }

    [HttpPost]
    public async Task<IActionResult> Print(PrintRequest request, CancellationToken ct)
    {
        if (!_options.QueueMap.TryGetValue(request.QueueKey, out var queueName))
        {
            return BadRequest($"Queue key '{request.QueueKey}' is not configured.");
        }

        var job = new PrintJob
        {
            FilePath = request.FilePath,
            QueueName = queueName
        };

        var result = await _dispatcher.DispatchAsync(job, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}

public record PrintRequest
{
    public string FilePath { get; init; } = string.Empty;
    public string QueueKey { get; init; } = string.Empty;
}
