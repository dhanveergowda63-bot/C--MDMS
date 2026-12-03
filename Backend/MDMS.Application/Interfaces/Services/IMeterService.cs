using MDMS.Application.DTOs.Meters;

namespace MDMS.Application.Interfaces.Services;

public interface IMeterService
{
    Task<IReadOnlyList<MeterDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<MeterDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MeterDto>> GetByCustomerIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MeterDto>> GetByZoneIdAsync(
        Guid zoneId,
        CancellationToken cancellationToken = default);

    Task<MeterSummaryDto> GetSummaryAsync(
        CancellationToken cancellationToken = default);
}