using MDMS.Application.DTOs.Bills;
using MDMS.Domain.Enums;

namespace MDMS.Application.Interfaces.Services;

public interface IBillService
{
    Task<IReadOnlyList<BillDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<BillDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BillDto>> GetByCustomerIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BillDto>> GetByMeterIdAsync(
        Guid meterId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BillDto>> GetByZoneIdAsync(
        Guid zoneId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BillDto>> GetByStatusAsync(
        BillStatus status,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BillDayDto>?> GetBillDaysAsync(
        Guid billId,
        CancellationToken cancellationToken = default);

    Task<BillSummaryDto> GetSummaryAsync(
        CancellationToken cancellationToken = default);

    Task<BillSummaryDto> GetCustomerSummaryAsync(
        Guid customerId,
        CancellationToken cancellationToken = default);
}