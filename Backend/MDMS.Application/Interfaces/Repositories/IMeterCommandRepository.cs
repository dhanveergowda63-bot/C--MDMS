
using MDMS.Domain.Entities;

namespace MDMS.Application.Interfaces.Repositories;

public interface IMeterCommandRepository
{
    Task<Meter?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<User?> GetCustomerAsync(
        Guid customerId,
        CancellationToken cancellationToken = default);

    Task<Zone?> GetZoneAsync(
        Guid zoneId,
        CancellationToken cancellationToken = default);

    Task<bool> MeterNumberExistsAsync(
        string meterNumber,
        CancellationToken cancellationToken = default);

    Task<bool> HasHistoricalRecordsAsync(
        Guid meterId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Meter meter,
        CancellationToken cancellationToken = default);

    Task<bool> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
