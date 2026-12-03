
using MDMS.Application.DTOs.Dashboard;
using MDMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(
        IDashboardService service)
    {
        _service = service;
    }

    // GET: api/dashboard/enterprise

    [HttpGet("enterprise")]
    public async Task<ActionResult<EnterpriseDashboardDto>>
        GetEnterpriseDashboard(
            CancellationToken cancellationToken)
    {
        var dashboard = await _service
            .GetEnterpriseDashboardAsync(
                cancellationToken);

        return Ok(dashboard);
    }

    // GET: api/dashboard/zone/{zoneId}

    [HttpGet("zone/{zoneId:guid}")]
    public async Task<ActionResult<ZoneDashboardDto>>
        GetZoneDashboard(
            Guid zoneId,
            CancellationToken cancellationToken)
    {
        var dashboard = await _service
            .GetZoneDashboardAsync(
                zoneId, cancellationToken);

        if (dashboard is null)
        {
            return NotFound(new
            {
                message = "Zone not found."
            });
        }

        return Ok(dashboard);
    }

    // GET: api/dashboard/customer/{customerId}

    [HttpGet("customer/{customerId:guid}")]
    public async Task<ActionResult<CustomerDashboardDto>>
        GetCustomerDashboard(
            Guid customerId,
            CancellationToken cancellationToken)
    {
        var dashboard = await _service
            .GetCustomerDashboardAsync(
                customerId, cancellationToken);

        if (dashboard is null)
        {
            return NotFound(new
            {
                message = "Customer not found."
            });
        }

        return Ok(dashboard);
    }
}
