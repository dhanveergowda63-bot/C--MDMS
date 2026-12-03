using Microsoft.AspNetCore.Mvc;
namespace MDMS.API.Controllers;
[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase { [HttpGet] public IActionResult Get() => Ok(new { status = "ready", database = "not configured" }); }
