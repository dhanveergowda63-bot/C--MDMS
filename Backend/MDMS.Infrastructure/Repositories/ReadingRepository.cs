
using MDMS.Application.DTOs.Readings;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Domain.Entities;
using MDMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MDMS.Infrastructure.Repositories;

public class ReadingRepository : IReadingRepository
{
    private readonly ApplicationDbContext _context;

    public ReadingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    private static readonly
        Expression<Func<MeterReading, MeterReadingDto>>
        ReadingProjection = reading => new MeterReadingDto
        {
            Id = reading.Id,

            MeterId = reading.MeterId,
            MeterNumber = reading.Meter.MeterNumber,

            CustomerId = reading.Meter.OwnerId,
            CustomerName = reading.Meter.Owner.Name,

            ZoneId = reading.Meter.ZoneId,
            ZoneName = reading.Meter.Zone.Name,

            ReadingValue = reading.ReadingValue,
            Consumption = reading.Consumption,

            ReadingTimestamp = reading.ReadingTimestamp,

            Source = reading.Source.ToString(),
            Notes = reading.Notes
        };

    private IQueryable<MeterReading> BuildQuery(
        Guid? meterId,
        Guid? customerId,
        Guid? zoneId,
        DateTime? from,
        DateTime? to)
    {
        var query = _context.MeterReadings
            .AsNoTracking();

        if (meterId.HasValue)
        {
            query = query.Where(r =>
                r.MeterId == meterId.Value);
        }

        if (customerId.HasValue)
        {
            query = query.Where(r =>
                r.Meter.OwnerId == customerId.Value);
        }

        if (zoneId.HasValue)
        {
            query = query.Where(r =>
                r.Meter.ZoneId == zoneId.Value);
        }

        if (from.HasValue)
        {
            var startDate = DateTime.SpecifyKind(
                from.Value.Date, DateTimeKind.Utc);

            query = query.Where(r =>
                r.ReadingTimestamp >= startDate);
        }

        if (to.HasValue)
        {
            var endDate = DateTime.SpecifyKind(
                to.Value.Date.AddDays(1),
                DateTimeKind.Utc);

            query = query.Where(r =>
                r.ReadingTimestamp < endDate);
        }

        return query;
    }

    public async Task<IReadOnlyList<MeterReadingDto>>
        GetReadingsAsync(
            Guid? meterId = null,
            Guid? customerId = null,
            Guid? zoneId = null,
            DateTime? from = null,
            DateTime? to = null,
            int limit = 500,
            CancellationToken cancellationToken = default)
    {
        return await BuildQuery(
                meterId, customerId, zoneId, from, to)
            .OrderByDescending(r => r.ReadingTimestamp)
            .ThenBy(r => r.Id)
            .Take(Math.Clamp(limit, 1, 5000))
            .Select(ReadingProjection)
            .ToListAsync(cancellationToken);
    }

    public async Task<MeterReadingDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.MeterReadings
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Select(ReadingProjection)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<MeterReadingDto?> GetLatestAsync(
        Guid meterId,
        CancellationToken cancellationToken = default)
    {
        return await _context.MeterReadings
            .AsNoTracking()
            .Where(r => r.MeterId == meterId)
            .OrderByDescending(r => r.ReadingTimestamp)
            .ThenBy(r => r.Id)
            .Select(ReadingProjection)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ConsumptionSummaryDto> GetSummaryAsync(
        Guid? meterId = null,
        Guid? customerId = null,
        Guid? zoneId = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default)
    {
        var query = BuildQuery(
            meterId, customerId, zoneId, from, to);

        var summary = await query
            .GroupBy(r => 1)
            .Select(g => new ConsumptionSummaryDto
            {
                TotalReadings = g.Count(),

                TotalMeters = g.Select(r => r.MeterId)
                    .Distinct()
                    .Count(),

                TotalConsumption = g.Sum(
                    r => r.Consumption),

                AverageConsumption = g.Average(
                    r => r.Consumption),

                MaximumConsumption = g.Max(
                    r => r.Consumption),

                MinimumConsumption = g.Min(
                    r => r.Consumption),

                FirstReadingAt = g.Min(
                    r => r.ReadingTimestamp),

                LastReadingAt = g.Max(
                    r => r.ReadingTimestamp)
            })
            .FirstOrDefaultAsync(cancellationToken);

        return summary ?? new ConsumptionSummaryDto();
    }

    public async Task<IReadOnlyList<ConsumptionTrendDto>>
        GetDailyAsync(
            Guid? meterId = null,
            Guid? customerId = null,
            Guid? zoneId = null,
            DateTime? from = null,
            DateTime? to = null,
            CancellationToken cancellationToken = default)
    {
        var rows = await BuildQuery(
                meterId, customerId, zoneId, from, to)
            .GroupBy(r => r.ReadingTimestamp.Date)
            .Select(g => new
            {
                Date = g.Key,

                Total = g.Sum(r => r.Consumption),

                Average = g.Average(r => r.Consumption),

                Count = g.Count()
            })
            .OrderBy(r => r.Date)
            .ToListAsync(cancellationToken);

        return rows.Select(r => new ConsumptionTrendDto
        {
            Period = r.Date.ToString("yyyy-MM-dd"),

            TotalConsumption = r.Total,

            AverageConsumption = Math.Round(r.Average, 2),

            ReadingCount = r.Count
        }).ToList();
    }

    public async Task<IReadOnlyList<ConsumptionTrendDto>>
        GetMonthlyAsync(
            Guid? meterId = null,
            Guid? customerId = null,
            Guid? zoneId = null,
            DateTime? from = null,
            DateTime? to = null,
            CancellationToken cancellationToken = default)
    {
        var rows = await BuildQuery(
                meterId, customerId, zoneId, from, to)
            .GroupBy(r => new
            {
                r.ReadingTimestamp.Year,
                r.ReadingTimestamp.Month
            })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,

                Total = g.Sum(r => r.Consumption),

                Average = g.Average(r => r.Consumption),

                Count = g.Count()
            })
            .OrderBy(r => r.Year)
            .ThenBy(r => r.Month)
            .ToListAsync(cancellationToken);

        return rows.Select(r => new ConsumptionTrendDto
        {
            Period = $"{r.Year:D4}-{r.Month:D2}",

            TotalConsumption = r.Total,

            AverageConsumption = Math.Round(r.Average, 2),

            ReadingCount = r.Count
        }).ToList();
    }
}
