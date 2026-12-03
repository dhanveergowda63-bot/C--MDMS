
using MDMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReadingsController : ControllerBase
{
    private readonly IReadingService _service;

    public ReadingsController(IReadingService service)
    {
        _service = service;
    }

    private static bool InvalidRange(
        DateTime? from, DateTime? to)
    {
        return
            (from.HasValue && to.HasValue &&
             from.Value.Date > to.Value.Date)
            ||
            (to.HasValue &&
             to.Value.Date == DateTime.MaxValue.Date);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? meterId,
        [FromQuery] Guid? customerId,
        [FromQuery] Guid? zoneId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int limit = 500,
        CancellationToken cancellationToken = default)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        if (limit < 1 || limit > 5000)
            return BadRequest(
                "Limit must be between 1 and 5000.");

        return Ok(await _service.GetReadingsAsync(
            meterId,
            customerId,
            zoneId,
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
        var reading = await _service.GetByIdAsync(
            id, cancellationToken);

        if (reading is null)
            return NotFound("Reading not found.");

        return Ok(reading);
    }

    [HttpGet("meter/{meterId:guid}")]
    public async Task<IActionResult> GetByMeter(
        Guid meterId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        return Ok(await _service.GetReadingsAsync(
            meterId: meterId,
            from: from,
            to: to,
            cancellationToken: cancellationToken));
    }

    [HttpGet("customer/{customerId:guid}")]
    public async Task<IActionResult> GetByCustomer(
        Guid customerId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        return Ok(await _service.GetReadingsAsync(
            customerId: customerId,
            from: from,
            to: to,
            cancellationToken: cancellationToken));
    }

    [HttpGet("zone/{zoneId:guid}")]
    public async Task<IActionResult> GetByZone(
        Guid zoneId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        return Ok(await _service.GetReadingsAsync(
            zoneId: zoneId,
            from: from,
            to: to,
            cancellationToken: cancellationToken));
    }

    [HttpGet("meter/{meterId:guid}/latest")]
    public async Task<IActionResult> GetLatest(
        Guid meterId,
        CancellationToken cancellationToken)
    {
        var reading = await _service.GetLatestAsync(
            meterId, cancellationToken);

        if (reading is null)
            return NotFound("No readings found.");

        return Ok(reading);
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(
        [FromQuery] Guid? meterId,
        [FromQuery] Guid? customerId,
        [FromQuery] Guid? zoneId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        return Ok(await _service.GetSummaryAsync(
            meterId,
            customerId,
            zoneId,
            from,
            to,
            cancellationToken));
    }

    [HttpGet("meter/{meterId:guid}/summary")]
    public async Task<IActionResult> GetMeterSummary(
        Guid meterId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        return Ok(await _service.GetSummaryAsync(
            meterId: meterId,
            from: from,
            to: to,
            cancellationToken: cancellationToken));
    }

    [HttpGet("daily")]
    public async Task<IActionResult> GetDaily(
        [FromQuery] Guid? meterId,
        [FromQuery] Guid? customerId,
        [FromQuery] Guid? zoneId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        return Ok(await _service.GetDailyAsync(
            meterId,
            customerId,
            zoneId,
            from,
            to,
            cancellationToken));
    }

    [HttpGet("monthly")]
    public async Task<IActionResult> GetMonthly(
        [FromQuery] Guid? meterId,
        [FromQuery] Guid? customerId,
        [FromQuery] Guid? zoneId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        return Ok(await _service.GetMonthlyAsync(
            meterId,
            customerId,
            zoneId,
            from,
            to,
            cancellationToken));
    }
}
