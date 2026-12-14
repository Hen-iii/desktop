using Microsoft.AspNetCore.Mvc;
using MyApp.Shared.Dtos;

namespace MyApp.WebApi.Controllers;

[Route("api/health")]
[ApiController]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new HealthResponse { Status = "ok" });
    }
}
