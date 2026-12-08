
using Microsoft.AspNetCore.Mvc;

namespace MiniHospital.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            message = "MiniHospital API is running!",
            status = "Online"
        });
    }
}
