using Microsoft.AspNetCore.Mvc;
using MyApp.Shared.Dtos;

namespace MyApp.WebApi.Controllers;

[ApiController]
[Route("api/month-name")]
public class MonthNameController : ControllerBase
{
    private static readonly string[] MonthNames =
    [
        "január", "február", "március", "április", "május", "június",
        "július", "augusztus", "szeptember", "október", "november", "december"
    ];

    [HttpGet]
    public IActionResult Get()
    {
        var monthNumber = DateTime.Now.Month;
        var monthName = MonthNames[monthNumber - 1];

        // Feladat: az előkészített adatból készíts DTO-t, és add át az Ok metódusnak.
        return Ok(new MonthResponse{MonthNumber=monthNumber,MonthName=monthName});
    }
}
