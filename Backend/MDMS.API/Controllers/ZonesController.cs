
using MDMS.Application.DTOs.Zones;
using MDMS.Application.DTOs.Users;
using MDMS.Application.DTOs.Meters;
using MDMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ZonesController : ControllerBase
{
    private readonly IZoneService _zoneService;

    public ZonesController(IZoneService zoneService)
    {
        _zoneService = zoneService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ZoneDto>>>
        GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _zoneService.GetAllAsync(
            cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ZoneDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var zone = await _zoneService.GetByIdAsync(
            id, cancellationToken);

        if (zone is null)
            return NotFound(new { message = "Zone not found." });

        return Ok(zone);
    }

    [HttpGet("summary")]
    public async Task<ActionResult<ZoneSummaryDto>>
        GetSummary(CancellationToken cancellationToken)
    {
        return Ok(await _zoneService.GetSummaryAsync(
            cancellationToken));
    }

    [HttpGet("{id:guid}/meters")]
    public async Task<ActionResult<IReadOnlyList<MeterDto>>>
        GetMeters(
            Guid id,
            CancellationToken cancellationToken)
    {
        var meters = await _zoneService.GetMetersAsync(
            id, cancellationToken);

        if (meters is null)
            return NotFound(new { message = "Zone not found." });

        return Ok(meters);
    }

    [HttpGet("{id:guid}/customers")]
    public async Task<ActionResult<IReadOnlyList<UserDto>>>
        GetCustomers(
            Guid id,
            CancellationToken cancellationToken)
    {
        var customers = await _zoneService.GetCustomersAsync(
            id, cancellationToken);

        if (customers is null)
            return NotFound(new { message = "Zone not found." });

        return Ok(customers);
    }
}
