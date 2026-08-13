using DMS.DocumentGeneration;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GenerateController : ControllerBase
{
    private readonly CountryModuleRegistry _registry;

    public GenerateController(CountryModuleRegistry registry)
    {
        _registry = registry;
    }

    [HttpPost("invoice")]
    public async Task<IActionResult> Invoice(GenerationRequest request, CancellationToken ct)
    {
        if (!_registry.IsSupported(request.CountryCode))
        {
            return StatusCode(StatusCodes.Status501NotImplemented, $"Country module '{request.CountryCode}' is not registered.");
        }

        var module = _registry.Resolve(request.CountryCode);
        var result = await module.GenerateAsync(request, ct);
        return Ok(result);
    }

    [HttpPost("preview")]
    public async Task<IActionResult> Preview(GenerationRequest request, CancellationToken ct)
    {
        if (!_registry.IsSupported(request.CountryCode))
        {
            return StatusCode(StatusCodes.Status501NotImplemented, $"Country module '{request.CountryCode}' is not registered.");
        }

        var module = _registry.Resolve(request.CountryCode);
        var result = await module.PreviewAsync(request, ct);
        return Ok(result);
    }
}
