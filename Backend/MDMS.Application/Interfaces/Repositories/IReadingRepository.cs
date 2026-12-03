
using MDMS.Application.DTOs.Readings;

namespace MDMS.Application.Interfaces.Repositories;

public interface IReadingRepository
{
    Task<IReadOnlyList<MeterReadingDto>> GetReadingsAsync(
        Guid? meterId = null,
        Guid? customerId = null,
        Guid? zoneId = null,
        DateTime? from = null,
        DateTime? to = null,
        int limit = 500,
        CancellationToken cancellationToken = default);

    Task<MeterReadingDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<MeterReadingDto?> GetLatestAsync(
        Guid meterId,
        CancellationToken cancellationToken = default);

    Task<ConsumptionSummaryDto> GetSummaryAsync(
        Guid? meterId = null,
        Guid? customerId = null,
        Guid? zoneId = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ConsumptionTrendDto>> GetDailyAsync(
        Guid? meterId = null,
        Guid? customerId = null,
        Guid? zoneId = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ConsumptionTrendDto>> GetMonthlyAsync(
        Guid? meterId = null,
        Guid? customerId = null,
        Guid? zoneId = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default);
}
