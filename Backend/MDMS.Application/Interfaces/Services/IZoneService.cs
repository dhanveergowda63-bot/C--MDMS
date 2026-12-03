using MDMS.Application.DTOs.Zones;
using MDMS.Application.DTOs.Users;
using MDMS.Application.DTOs.Meters;

namespace MDMS.Application.Interfaces.Services;

public interface IZoneService
{
    Task<IReadOnlyList<ZoneDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<ZoneDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ZoneSummaryDto> GetSummaryAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MeterDto>?> GetMetersAsync(
        Guid zoneId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserDto>?> GetCustomersAsync(
        Guid zoneId,
        CancellationToken cancellationToken = default);
}