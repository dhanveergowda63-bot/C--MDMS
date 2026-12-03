
using MDMS.Application.DTOs.Meters;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Application.Interfaces.Services;
using MDMS.Domain.Enums;

namespace MDMS.Application.Services;

public class MeterService : IMeterService
{
    private readonly IMeterRepository _repository;

    public MeterService(IMeterRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<MeterDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(cancellationToken);
    }

    public Task<MeterDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByIdAsync(
            id, cancellationToken);
    }

    public Task<IReadOnlyList<MeterDto>>
        GetByCustomerIdAsync(
            Guid customerId,
            CancellationToken cancellationToken = default)
    {
        return _repository.GetByCustomerIdAsync(
            customerId, cancellationToken);
    }

    public Task<IReadOnlyList<MeterDto>>
        GetByZoneIdAsync(
            Guid zoneId,
            CancellationToken cancellationToken = default)
    {
        return _repository.GetByZoneIdAsync(
            zoneId, cancellationToken);
    }

    public async Task<MeterSummaryDto> GetSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        var meters = await _repository.GetAllAsync(
            cancellationToken);

        return new MeterSummaryDto
        {
            TotalMeters = meters.Count,

            ActiveMeters = meters.Count(m =>
                m.Status == nameof(EntityStatus.Active)),

            DeactivatedMeters = meters.Count(m =>
                m.Status == nameof(EntityStatus.Deactivated)),

            ResidentialMeters = meters.Count(m =>
                m.TariffCategory == "Residential"),

            CommercialMeters = meters.Count(m =>
                m.TariffCategory == "Commercial"),

            IndustrialMeters = meters.Count(m =>
                m.TariffCategory == "Industrial")
        };
    }
}
