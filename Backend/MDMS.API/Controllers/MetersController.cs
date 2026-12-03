
using MDMS.Application.DTOs.Meters;
using MDMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MetersController : ControllerBase
{
    private readonly IMeterService _meterService;

    public MetersController(IMeterService meterService)
    {
        _meterService = meterService;
    }

    // GET: api/meters
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MeterDto>>>
        GetAll(CancellationToken cancellationToken)
    {
        var meters = await _meterService.GetAllAsync(
            cancellationToken);

        return Ok(meters);
    }

    // GET: api/meters/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MeterDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var meter = await _meterService.GetByIdAsync(
            id, cancellationToken);

        if (meter is null)
        {
            return NotFound(new
            {
                message = "Meter not found."
            });
        }

        return Ok(meter);
    }

    // GET: api/meters/customer/{customerId}
    [HttpGet("customer/{customerId:guid}")]
    public async Task<ActionResult<IReadOnlyList<MeterDto>>>
        GetByCustomer(
            Guid customerId,
            CancellationToken cancellationToken)
    {
        var meters =
            await _meterService.GetByCustomerIdAsync(
                customerId, cancellationToken);

        return Ok(meters);
    }

    // GET: api/meters/zone/{zoneId}
    [HttpGet("zone/{zoneId:guid}")]
    public async Task<ActionResult<IReadOnlyList<MeterDto>>>
        GetByZone(
            Guid zoneId,
            CancellationToken cancellationToken)
    {
        var meters =
            await _meterService.GetByZoneIdAsync(
                zoneId, cancellationToken);

        return Ok(meters);
    }

    // GET: api/meters/summary
    [HttpGet("summary")]
    public async Task<ActionResult<MeterSummaryDto>>
        GetSummary(CancellationToken cancellationToken)
    {
        var summary = await _meterService.GetSummaryAsync(
            cancellationToken);

        return Ok(summary);
    }
}
