
using MDMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditLogsController : ControllerBase
{
    private readonly IAuditLogService _service;

    public AuditLogsController(
        IAuditLogService service)
    {
        _service = service;
    }

    private static bool InvalidRange(
        DateTime? from,
        DateTime? to)
    {
        return
            (from.HasValue &&
             to.HasValue &&
             from.Value.Date > to.Value.Date)
            ||
            (to.HasValue &&
             to.Value.Date == DateTime.MaxValue.Date);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? userId,
        [FromQuery] string? action,
        [FromQuery] string? resource,
        [FromQuery] string? status,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int limit = 500,
        CancellationToken cancellationToken = default)
    {
        if (InvalidRange(from, to))
        {
            return BadRequest("Invalid date range.");
        }

        if (limit < 1 || limit > 5000)
        {
            return BadRequest(
                "Limit must be between 1 and 5000.");
        }

        return Ok(await _service.GetAllAsync(
            userId,
            action,
            resource,
            status,
            from,
            to,
            limit,
            cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var log = await _service.GetByIdAsync(
            id, cancellationToken);

        if (log is null)
        {
            return NotFound(new
            {
                message = "Audit log not found."
            });
        }

        return Ok(log);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUser(
        Guid userId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
        {
            return BadRequest("Invalid date range.");
        }

        return Ok(await _service.GetAllAsync(
            userId: userId,
            from: from,
            to: to,
            cancellationToken: cancellationToken));
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetSummaryAsync(
            cancellationToken));
    }

    [HttpGet("actions")]
    public async Task<IActionResult> GetActions(
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetActionsAsync(
            cancellationToken));
    }

    [HttpGet("resources")]
    public async Task<IActionResult> GetResources(
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetResourcesAsync(
            cancellationToken));
    }
}
