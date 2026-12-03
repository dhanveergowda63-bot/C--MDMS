
using MDMS.Application.DTOs.Zones;
using MDMS.Application.DTOs.Users;
using MDMS.Application.DTOs.Meters;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Application.Interfaces.Services;
using MDMS.Domain.Enums;

namespace MDMS.Application.Services;

public class ZoneService : IZoneService
{
    private readonly IZoneRepository _zoneRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMeterRepository _meterRepository;

    public ZoneService(
        IZoneRepository zoneRepository,
        IUserRepository userRepository,
        IMeterRepository meterRepository)
    {
        _zoneRepository = zoneRepository;
        _userRepository = userRepository;
        _meterRepository = meterRepository;
    }

    public Task<IReadOnlyList<ZoneDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _zoneRepository.GetAllAsync(
            cancellationToken);
    }

    public Task<ZoneDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _zoneRepository.GetByIdAsync(
            id, cancellationToken);
    }

    public async Task<ZoneSummaryDto> GetSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        var zones = await _zoneRepository.GetAllAsync(
            cancellationToken);

        return new ZoneSummaryDto
        {
            TotalZones = zones.Count,

            ActiveZones = zones.Count(z =>
                z.Status == nameof(EntityStatus.Active)),

            DeactivatedZones = zones.Count(z =>
                z.Status == nameof(EntityStatus.Deactivated)),

            AssignedZones = zones.Count(z =>
                z.AssignedAdminId.HasValue),

            UnassignedZones = zones.Count(z =>
                !z.AssignedAdminId.HasValue),

            TotalCustomers = zones.Sum(z =>
                z.TotalCustomers),

            TotalMeters = zones.Sum(z =>
                z.TotalMeters)
        };
    }

    public async Task<IReadOnlyList<MeterDto>?> GetMetersAsync(
        Guid zoneId,
        CancellationToken cancellationToken = default)
    {
        var zone = await _zoneRepository.GetByIdAsync(
            zoneId, cancellationToken);

        if (zone is null)
            return null;

        return await _meterRepository.GetByZoneIdAsync(
            zoneId, cancellationToken);
    }

    public async Task<IReadOnlyList<UserDto>?>
        GetCustomersAsync(
            Guid zoneId,
            CancellationToken cancellationToken = default)
    {
        var zone = await _zoneRepository.GetByIdAsync(
            zoneId, cancellationToken);

        if (zone is null)
            return null;

        return await _userRepository.GetCustomersByZoneAsync(
            zoneId, cancellationToken);
    }
}
