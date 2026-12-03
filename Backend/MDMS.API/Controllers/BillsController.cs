
using MDMS.Application.DTOs.Bills;
using MDMS.Application.Interfaces.Services;
using MDMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BillsController : ControllerBase
{
    private readonly IBillService _billService;

    public BillsController(IBillService billService)
    {
        _billService = billService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BillDto>>>
        GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _billService.GetAllAsync(
            cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BillDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var bill = await _billService.GetByIdAsync(
            id, cancellationToken);

        if (bill is null)
            return NotFound(new
            {
                message = "Bill not found."
            });

        return Ok(bill);
    }

    [HttpGet("customer/{customerId:guid}")]
    public async Task<ActionResult<IReadOnlyList<BillDto>>>
        GetByCustomer(
            Guid customerId,
            CancellationToken cancellationToken)
    {
        return Ok(await _billService.GetByCustomerIdAsync(
            customerId, cancellationToken));
    }

    [HttpGet("meter/{meterId:guid}")]
    public async Task<ActionResult<IReadOnlyList<BillDto>>>
        GetByMeter(
            Guid meterId,
            CancellationToken cancellationToken)
    {
        return Ok(await _billService.GetByMeterIdAsync(
            meterId, cancellationToken));
    }

    [HttpGet("zone/{zoneId:guid}")]
    public async Task<ActionResult<IReadOnlyList<BillDto>>>
        GetByZone(
            Guid zoneId,
            CancellationToken cancellationToken)
    {
        return Ok(await _billService.GetByZoneIdAsync(
            zoneId, cancellationToken));
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<IReadOnlyList<BillDto>>>
        GetByStatus(
            string status,
            CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<BillStatus>(
                status, true, out var billStatus)
            || !Enum.IsDefined(billStatus))
        {
            return BadRequest(new
            {
                message = "Invalid bill status.",
                allowedValues = Enum.GetNames<BillStatus>()
            });
        }

        return Ok(await _billService.GetByStatusAsync(
            billStatus, cancellationToken));
    }

    [HttpGet("{id:guid}/days")]
    public async Task<ActionResult<IReadOnlyList<BillDayDto>>>
        GetBillDays(
            Guid id,
            CancellationToken cancellationToken)
    {
        var days = await _billService.GetBillDaysAsync(
            id, cancellationToken);

        if (days is null)
            return NotFound(new
            {
                message = "Bill not found."
            });

        return Ok(days);
    }

    [HttpGet("summary")]
    public async Task<ActionResult<BillSummaryDto>>
        GetSummary(CancellationToken cancellationToken)
    {
        return Ok(await _billService.GetSummaryAsync(
            cancellationToken));
    }

    [HttpGet("customer/{customerId:guid}/summary")]
    public async Task<ActionResult<BillSummaryDto>>
        GetCustomerSummary(
            Guid customerId,
            CancellationToken cancellationToken)
    {
        return Ok(
            await _billService.GetCustomerSummaryAsync(
                customerId, cancellationToken));
    }
}
