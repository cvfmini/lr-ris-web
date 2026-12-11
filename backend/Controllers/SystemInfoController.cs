using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("")]
public class SystemInfoController : ControllerBase
{
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok("ok");
    }

    [HttpGet("info")]
    public IActionResult Info()
    {
        return Ok(new
        {
            appName = "Tatenergo KIP Web API",
            version = "1.0.0",
            environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development",
            student = "Гайнуллин Айназ Азатович",
            group = "ТРИС-2-23",
            currentLab = "ЛР12 / ЛР13"
        });
    }
}
