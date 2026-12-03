
using MDMS.Application.DTOs.Readings;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Application.Interfaces.Services;

namespace MDMS.Application.Services;

public class ReadingService : IReadingService
{
    private readonly IReadingRepository _repository;

    public ReadingService(IReadingRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<MeterReadingDto>>
        GetReadingsAsync(
            Guid? meterId = null,
            Guid? customerId = null,
            Guid? zoneId = null,
            DateTime? from = null,
            DateTime? to = null,
            int limit = 500,
            CancellationToken cancellationToken = default)
    {
        return _repository.GetReadingsAsync(
            meterId,
            customerId,
            zoneId,
            from,
            to,
            limit,
            cancellationToken);
    }

    public Task<MeterReadingDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByIdAsync(
            id, cancellationToken);
    }

    public Task<MeterReadingDto?> GetLatestAsync(
        Guid meterId,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetLatestAsync(
            meterId, cancellationToken);
    }

    public async Task<ConsumptionSummaryDto> GetSummaryAsync(
        Guid? meterId = null,
        Guid? customerId = null,
        Guid? zoneId = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default)
    {
        var summary = await _repository.GetSummaryAsync(
            meterId,
            customerId,
            zoneId,
            from,
            to,
            cancellationToken);

        summary.AverageConsumption = Math.Round(
            summary.AverageConsumption, 2);

        return summary;
    }

    public Task<IReadOnlyList<ConsumptionTrendDto>>
        GetDailyAsync(
            Guid? meterId = null,
            Guid? customerId = null,
            Guid? zoneId = null,
            DateTime? from = null,
            DateTime? to = null,
            CancellationToken cancellationToken = default)
    {
        return _repository.GetDailyAsync(
            meterId,
            customerId,
            zoneId,
            from,
            to,
            cancellationToken);
    }

    public Task<IReadOnlyList<ConsumptionTrendDto>>
        GetMonthlyAsync(
            Guid? meterId = null,
            Guid? customerId = null,
            Guid? zoneId = null,
            DateTime? from = null,
            DateTime? to = null,
            CancellationToken cancellationToken = default)
    {
        return _repository.GetMonthlyAsync(
            meterId,
            customerId,
            zoneId,
            from,
            to,
            cancellationToken);
    }
}
