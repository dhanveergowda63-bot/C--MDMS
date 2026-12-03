using MDMS.Application.DTOs.Zones;

namespace MDMS.Application.Interfaces.Repositories;

public interface IZoneRepository
{
    Task<IReadOnlyList<ZoneDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<ZoneDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}