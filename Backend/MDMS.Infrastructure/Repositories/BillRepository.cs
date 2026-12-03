
using MDMS.Application.DTOs.Bills;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Domain.Entities;
using MDMS.Domain.Enums;
using MDMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MDMS.Infrastructure.Repositories;

public class BillRepository : IBillRepository
{
    private readonly ApplicationDbContext _context;

    public BillRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    private static readonly Expression<Func<Bill, BillDto>>
        BillProjection = bill => new BillDto
        {
            Id = bill.Id,
            CustomerId = bill.CustomerId,
            CustomerName = bill.Customer.Name,

            MeterId = bill.MeterId,
            MeterNumber = bill.Meter.MeterNumber,

            ZoneId = bill.Meter.ZoneId,
            ZoneName = bill.Meter.Zone.Name,

            BillingMonth = bill.BillingMonth.ToString(),

            TotalConsumption = bill.TotalConsumption,
            Amount = bill.Amount,

            DueDate = bill.DueDate.ToString(),
            Status = bill.Status.ToString(),

            PaidAmount = bill.PaidAmount,

            PaidOn = bill.PaidOn.HasValue
                ? bill.PaidOn.Value.ToString()
                : null,

            OutstandingAmount =
                bill.Amount - bill.PaidAmount
        };

    private async Task<IReadOnlyList<BillDto>> QueryBillsAsync(
        IQueryable<Bill> query,
        CancellationToken cancellationToken)
    {
        return await query
            .AsNoTracking()
            .OrderByDescending(b => b.BillingMonth)
            .ThenBy(b => b.Id)
            .Select(BillProjection)
            .ToListAsync(cancellationToken);
    }

    public Task<IReadOnlyList<BillDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return QueryBillsAsync(
            _context.Bills, cancellationToken);
    }

    public async Task<BillDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Bills
            .AsNoTracking()
            .Where(b => b.Id == id)
            .Select(BillProjection)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<IReadOnlyList<BillDto>> GetByCustomerIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        return QueryBillsAsync(
            _context.Bills.Where(
                b => b.CustomerId == customerId),
            cancellationToken);
    }

    public Task<IReadOnlyList<BillDto>> GetByMeterIdAsync(
        Guid meterId,
        CancellationToken cancellationToken = default)
    {
        return QueryBillsAsync(
            _context.Bills.Where(
                b => b.MeterId == meterId),
            cancellationToken);
    }

    public Task<IReadOnlyList<BillDto>> GetByZoneIdAsync(
        Guid zoneId,
        CancellationToken cancellationToken = default)
    {
        return QueryBillsAsync(
            _context.Bills.Where(
                b => b.Meter.ZoneId == zoneId),
            cancellationToken);
    }

    public Task<IReadOnlyList<BillDto>> GetByStatusAsync(
        BillStatus status,
        CancellationToken cancellationToken = default)
    {
        return QueryBillsAsync(
            _context.Bills.Where(
                b => b.Status == status),
            cancellationToken);
    }

    public async Task<IReadOnlyList<BillDayDto>>
        GetBillDaysAsync(
            Guid billId,
            CancellationToken cancellationToken = default)
    {
        return await _context.BillDays
            .AsNoTracking()
            .Where(d => d.BillId == billId)
            .OrderBy(d => d.Date)
            .Select(d => new BillDayDto
            {
                Id = d.Id,
                BillId = d.BillId,
                Date = d.Date.ToString(),
                Reading = d.Reading,
                Consumption = d.Consumption,
                Cost = d.Cost
            })
            .ToListAsync(cancellationToken);
    }
}
