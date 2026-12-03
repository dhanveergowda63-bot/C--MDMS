
using MDMS.Application.Interfaces.Services;
using MDMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlertsController : ControllerBase
{
    private readonly IAlertService _service;

    public AlertsController(IAlertService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? zoneId,
        [FromQuery] Guid? meterId,
        [FromQuery] AlertSeverity? severity,
        [FromQuery] AlertStatus? status,
        CancellationToken cancellationToken)
    {
        if (severity.HasValue &&
            !Enum.IsDefined(severity.Value))
            return BadRequest("Invalid alert severity.");

        if (status.HasValue &&
            !Enum.IsDefined(status.Value))
            return BadRequest("Invalid alert status.");

        return Ok(await _service.GetAllAsync(
            zoneId,
            meterId,
            severity,
            status,
            cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var alert = await _service.GetByIdAsync(
            id, cancellationToken);

        if (alert is null)
            return NotFound("Alert not found.");

        return Ok(alert);
    }

    [HttpGet("zone/{zoneId:guid}")]
    public async Task<IActionResult> GetByZone(
        Guid zoneId,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllAsync(
            zoneId: zoneId,
            cancellationToken: cancellationToken));
    }

    [HttpGet("meter/{meterId:guid}")]
    public async Task<IActionResult> GetByMeter(
        Guid meterId,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllAsync(
            meterId: meterId,
            cancellationToken: cancellationToken));
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(
        [FromQuery] Guid? zoneId,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetSummaryAsync(
            zoneId, cancellationToken));
    }

    [HttpPatch("{id:guid}/acknowledge")]
    public async Task<IActionResult> Acknowledge(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _service.AcknowledgeAsync(
            id, cancellationToken);

        return StatusUpdateResult(result,
            "Alert acknowledged successfully.");
    }

    [HttpPatch("{id:guid}/resolve")]
    public async Task<IActionResult> Resolve(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _service.ResolveAsync(
            id, cancellationToken);

        return StatusUpdateResult(result,
            "Alert resolved successfully.");
    }

    private IActionResult StatusUpdateResult(
        string result, string message)
    {
        return result switch
        {
            "Success" => Ok(new { message }),

            "NotFound" => NotFound(new
            {
                message = "Alert not found."
            }),

            "InvalidTransition" => Conflict(new
            {
                message = "Invalid alert status transition."
            }),

            "Conflict" => Conflict(new
            {
                message = "Alert was modified by another request."
            }),

            _ => StatusCode(500)
        };
    }
}
