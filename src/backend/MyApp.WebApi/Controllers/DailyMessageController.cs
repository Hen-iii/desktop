using Microsoft.AspNetCore.Mvc;
using MyApp.Shared.Dtos;

namespace MyApp.WebApi.Controllers;

[ApiController]
[Route("api/daily-message")]
public class DailyMessageController : ControllerBase
{
    private static readonly string message = "Ma 14 órakor könyvtári foglalkozás lesz.";

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new DailyMessageDto { Text = message });
    }
}
