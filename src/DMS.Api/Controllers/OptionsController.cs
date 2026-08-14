using DMS.Printing;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OptionsController : ControllerBase
{
    private readonly PrintingOptions _options;

    public OptionsController(PrintingOptions options)
    {
        _options = options;
    }

    [HttpGet]
    public IActionResult Get() => Ok(_options.QueueMap);
}
