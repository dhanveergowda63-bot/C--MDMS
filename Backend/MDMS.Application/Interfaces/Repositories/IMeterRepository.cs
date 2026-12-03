using MDMS.Application.DTOs.Meters;

namespace MDMS.Application.Interfaces.Repositories;

public interface IMeterRepository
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
}