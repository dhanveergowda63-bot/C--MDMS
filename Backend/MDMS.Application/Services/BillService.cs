
using MDMS.Application.DTOs.Bills;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Application.Interfaces.Services;
using MDMS.Domain.Enums;

namespace MDMS.Application.Services;

public class BillService : IBillService
{
    private readonly IBillRepository _repository;

    public BillService(IBillRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<BillDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(cancellationToken);
    }

    public Task<BillDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByIdAsync(
            id, cancellationToken);
    }

    public Task<IReadOnlyList<BillDto>> GetByCustomerIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByCustomerIdAsync(
            customerId, cancellationToken);
    }

    public Task<IReadOnlyList<BillDto>> GetByMeterIdAsync(
        Guid meterId,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByMeterIdAsync(
            meterId, cancellationToken);
    }

    public Task<IReadOnlyList<BillDto>> GetByZoneIdAsync(
        Guid zoneId,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByZoneIdAsync(
            zoneId, cancellationToken);
    }

    public Task<IReadOnlyList<BillDto>> GetByStatusAsync(
        BillStatus status,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByStatusAsync(
            status, cancellationToken);
    }

    public async Task<IReadOnlyList<BillDayDto>?>
        GetBillDaysAsync(
            Guid billId,
            CancellationToken cancellationToken = default)
    {
        var bill = await _repository.GetByIdAsync(
            billId, cancellationToken);

        if (bill is null)
            return null;

        return await _repository.GetBillDaysAsync(
            billId, cancellationToken);
    }

    public async Task<BillSummaryDto> GetSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        var bills = await _repository.GetAllAsync(
            cancellationToken);

        return CalculateSummary(bills);
    }

    public async Task<BillSummaryDto>
        GetCustomerSummaryAsync(
            Guid customerId,
            CancellationToken cancellationToken = default)
    {
        var bills = await _repository.GetByCustomerIdAsync(
            customerId, cancellationToken);

        return CalculateSummary(bills);
    }

    private static BillSummaryDto CalculateSummary(
        IReadOnlyList<BillDto> bills)
    {
        var totalBilled = bills.Sum(b => b.Amount);

        var totalCollected = bills.Sum(b => b.PaidAmount);

        return new BillSummaryDto
        {
            TotalBills = bills.Count,

            PaidBills = bills.Count(b =>
                b.Status == nameof(BillStatus.Paid)),

            PendingBills = bills.Count(b =>
                b.Status == nameof(BillStatus.Pending)),

            OverdueBills = bills.Count(b =>
                b.Status == nameof(BillStatus.Overdue)),

            TotalBilledAmount = totalBilled,

            TotalCollectedAmount = totalCollected,

            OutstandingAmount = bills.Sum(
                b => b.OutstandingAmount),

            TotalConsumption = bills.Sum(
                b => b.TotalConsumption),

            AverageBillAmount = bills.Count == 0
                ? 0
                : Math.Round(
                    bills.Average(b => b.Amount), 2),

            CollectionEfficiency = totalBilled == 0
                ? 0
                : Math.Round(
                    totalCollected / totalBilled * 100, 2)
        };
    }
}
