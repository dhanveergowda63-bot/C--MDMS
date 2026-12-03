
using System.Globalization;
using MDMS.Application.DTOs.Bills;
using MDMS.Application.DTOs.Reports;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Application.Interfaces.Services;
using MDMS.Domain.Enums;

namespace MDMS.Application.Services;

public class ReportService : IReportService
{
    private readonly IMeterRepository _meterRepository;
    private readonly IUserService _userService;
    private readonly IZoneService _zoneService;
    private readonly IBillService _billService;
    private readonly IReadingService _readingService;
    private readonly IAlertService _alertService;

    public ReportService(
        IMeterRepository meterRepository,
        IUserService userService,
        IZoneService zoneService,
        IBillService billService,
        IReadingService readingService,
        IAlertService alertService)
    {
        _meterRepository = meterRepository;
        _userService = userService;
        _zoneService = zoneService;
        _billService = billService;
        _readingService = readingService;
        _alertService = alertService;
    }

    // =========================================
    // CONSUMPTION REPORT
    // =========================================

    public async Task<ConsumptionReportDto>
        GetConsumptionReportAsync(
            Guid? zoneId = null,
            DateTime? from = null,
            DateTime? to = null,
            CancellationToken cancellationToken = default)
    {
        var summary = await _readingService
            .GetSummaryAsync(
                zoneId: zoneId,
                from: from,
                to: to,
                cancellationToken: cancellationToken);

        var daily = await _readingService
            .GetDailyAsync(
                zoneId: zoneId,
                from: from,
                to: to,
                cancellationToken: cancellationToken);

        var monthly = await _readingService
            .GetMonthlyAsync(
                zoneId: zoneId,
                from: from,
                to: to,
                cancellationToken: cancellationToken);

        return new ConsumptionReportDto
        {
            ZoneId = zoneId,

            From = from,

            To = to,

            TotalMeters = summary.TotalMeters,

            TotalReadings = summary.TotalReadings,

            TotalConsumption = summary.TotalConsumption,

            AverageConsumption =
                summary.AverageConsumption,

            PeakConsumption =
                summary.MaximumConsumption,

            MinimumConsumption =
                summary.MinimumConsumption,

            DailyConsumption = daily,

            MonthlyConsumption = monthly,

            GeneratedAt = DateTime.UtcNow
        };
    }

    // =========================================
    // REVENUE REPORT
    // =========================================

    public async Task<RevenueReportDto>
        GetRevenueReportAsync(
            Guid? zoneId = null,
            DateTime? from = null,
            DateTime? to = null,
            CancellationToken cancellationToken = default)
    {
        var bills = zoneId.HasValue
            ? await _billService.GetByZoneIdAsync(
                zoneId.Value, cancellationToken)
            : await _billService.GetAllAsync(
                cancellationToken);

        var filtered = FilterBills(
            bills, from, to);

        var totalBilled = filtered.Sum(b => b.Amount);

        var totalCollected = filtered.Sum(
            b => b.PaidAmount);

        var monthlyRevenue = filtered
            .GroupBy(b => GetBillingPeriod(
                b.BillingMonth))
            .OrderBy(g => g.Key)
            .Select(g => new MonthlyRevenueDto
            {
                Period = g.Key,

                TotalBills = g.Count(),

                BilledAmount = g.Sum(
                    b => b.Amount),

                CollectedAmount = g.Sum(
                    b => b.PaidAmount),

                OutstandingAmount = g.Sum(
                    b => b.OutstandingAmount)
            })
            .ToList();

        return new RevenueReportDto
        {
            ZoneId = zoneId,

            From = from,

            To = to,

            TotalBills = filtered.Count,

            PaidBills = filtered.Count(b =>
                b.Status == nameof(BillStatus.Paid)),

            PendingBills = filtered.Count(b =>
                b.Status == nameof(BillStatus.Pending)),

            OverdueBills = filtered.Count(b =>
                b.Status == nameof(BillStatus.Overdue)),

            TotalBilledAmount = totalBilled,

            TotalCollectedAmount = totalCollected,

            OutstandingAmount = filtered.Sum(
                b => b.OutstandingAmount),

            CollectionEfficiency = Percentage(
                totalCollected, totalBilled),

            AverageBillAmount = filtered.Count == 0
                ? 0
                : Math.Round(
                    filtered.Average(b => b.Amount), 2),

            MonthlyRevenue = monthlyRevenue,

            GeneratedAt = DateTime.UtcNow
        };
    }

    // =========================================
    // ZONE PERFORMANCE REPORT
    // =========================================

    public async Task<IReadOnlyList<ZoneReportDto>>
        GetZoneReportAsync(
            Guid? zoneId = null,
            DateTime? from = null,
            DateTime? to = null,
            CancellationToken cancellationToken = default)
    {
        var zones = await _zoneService
            .GetAllAsync(cancellationToken);

        var selectedZones = zones
            .Where(z =>
                !zoneId.HasValue ||
                z.Id == zoneId.Value);

        var result = new List<ZoneReportDto>();

        foreach (var zone in selectedZones)
        {
            var readings = await _readingService
                .GetSummaryAsync(
                    zoneId: zone.Id,
                    from: from,
                    to: to,
                    cancellationToken: cancellationToken);

            var revenue = await GetRevenueReportAsync(
                zone.Id,
                from,
                to,
                cancellationToken);

            var alerts = await _alertService
                .GetSummaryAsync(
                    zoneId: zone.Id,
                    cancellationToken: cancellationToken);

            result.Add(new ZoneReportDto
            {
                ZoneId = zone.Id,

                ZoneName = zone.Name,

                Location = zone.Location,

                TotalCustomers = zone.TotalCustomers,

                TotalMeters = zone.TotalMeters,

                ActiveMeters = zone.ActiveMeters,

                DeactivatedMeters =
                    zone.DeactivatedMeters,

                MeterAvailability = Percentage(
                    zone.ActiveMeters,
                    zone.TotalMeters),

                TotalConsumption =
                    readings.TotalConsumption,

                TotalBilledAmount =
                    revenue.TotalBilledAmount,

                TotalCollectedAmount =
                    revenue.TotalCollectedAmount,

                OutstandingAmount =
                    revenue.OutstandingAmount,

                CollectionEfficiency =
                    revenue.CollectionEfficiency,

                ActiveAlerts = alerts.ActiveAlerts,

                CriticalAlerts =
                    alerts.ActiveCriticalAlerts
            });
        }

        return result
            .OrderBy(r => r.ZoneName)
            .ToList();
    }

    // =========================================
    // METER PERFORMANCE REPORT
    // =========================================

    public async Task<IReadOnlyList<MeterReportDto>>
        GetMeterReportAsync(
            Guid? zoneId = null,
            DateTime? from = null,
            DateTime? to = null,
            CancellationToken cancellationToken = default)
    {
        var meters = zoneId.HasValue
            ? await _meterRepository.GetByZoneIdAsync(
                zoneId.Value, cancellationToken)
            : await _meterRepository.GetAllAsync(
                cancellationToken);

        var result = new List<MeterReportDto>();

        foreach (var meter in meters)
        {
            var readings = await _readingService
                .GetSummaryAsync(
                    meterId: meter.Id,
                    from: from,
                    to: to,
                    cancellationToken: cancellationToken);

            result.Add(new MeterReportDto
            {
                MeterId = meter.Id,

                MeterNumber = meter.MeterNumber,

                CustomerName = meter.OwnerName,

                ZoneName = meter.ZoneName,

                TariffCategory =
                    meter.TariffCategory,

                Status = meter.Status,

                LastReading = meter.LastReading,

                TotalConsumption =
                    readings.TotalConsumption,

                TotalReadings =
                    readings.TotalReadings,

                LastSyncedAt = meter.LastSyncedAt
            });
        }

        return result
            .OrderBy(r => r.MeterNumber)
            .ToList();
    }

    // =========================================
    // CUSTOMER CONSUMPTION REPORT
    // =========================================

    public async Task<IReadOnlyList<CustomerReportDto>>
        GetCustomerReportAsync(
            Guid? zoneId = null,
            DateTime? from = null,
            DateTime? to = null,
            CancellationToken cancellationToken = default)
    {
        var customers = await _userService
            .GetCustomersAsync(cancellationToken);

        var selectedCustomers = customers
            .Where(c =>
                !zoneId.HasValue ||
                c.ZoneId == zoneId.Value);

        var result = new List<CustomerReportDto>();

        foreach (var customer in selectedCustomers)
        {
            var readings = await _readingService
                .GetSummaryAsync(
                    customerId: customer.Id,
                    zoneId: zoneId,
                    from: from,
                    to: to,
                    cancellationToken: cancellationToken);

            var bills = await _billService
                .GetByCustomerIdAsync(
                    customer.Id, cancellationToken);

            var filtered = FilterBills(
                bills.Where(b =>
                    !zoneId.HasValue ||
                    b.ZoneId == zoneId.Value),
                from,
                to);

            result.Add(new CustomerReportDto
            {
                CustomerId = customer.Id,

                CustomerName = customer.Name,

                ZoneName = customer.ZoneName,

                TotalMeters = customer.MeterCount,

                TotalConsumption =
                    readings.TotalConsumption,

                AverageConsumption =
                    readings.AverageConsumption,

                TotalBilledAmount =
                    filtered.Sum(b => b.Amount),

                TotalPaidAmount =
                    filtered.Sum(b => b.PaidAmount),

                OutstandingAmount =
                    filtered.Sum(b => b.OutstandingAmount),

                PendingBills = filtered.Count(b =>
                    b.Status == nameof(BillStatus.Pending)),

                OverdueBills = filtered.Count(b =>
                    b.Status == nameof(BillStatus.Overdue))
            });
        }

        return result
            .OrderByDescending(r =>
                r.TotalConsumption)
            .ToList();
    }

    // =========================================
    // HELPER METHODS
    // =========================================

    private static decimal Percentage(
        decimal numerator,
        decimal denominator)
    {
        return denominator == 0
            ? 0
            : Math.Round(
                numerator / denominator * 100, 2);
    }

    private static DateTime ParseBillingMonth(
        string value)
    {
        if (DateTime.TryParseExact(
            value,
            "yyyy-MM",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var month))
        {
            return new DateTime(
                month.Year, month.Month, 1);
        }

        if (DateTime.TryParse(
            value,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var date))
        {
            return new DateTime(
                date.Year, date.Month, 1);
        }

        throw new InvalidOperationException(
            "Invalid billing month format.");
    }

    private static string GetBillingPeriod(
        string value)
    {
        return ParseBillingMonth(value)
            .ToString(
                "yyyy-MM",
                CultureInfo.InvariantCulture);
    }

    private static List<BillDto> FilterBills(
        IEnumerable<BillDto> bills,
        DateTime? from,
        DateTime? to)
    {
        DateTime? startMonth = from.HasValue
            ? new DateTime(
                from.Value.Year,
                from.Value.Month,
                1)
            : null;

        DateTime? endMonth = to.HasValue
            ? new DateTime(
                to.Value.Year,
                to.Value.Month,
                1)
            : null;

        return bills.Where(b =>
        {
            var month = ParseBillingMonth(
                b.BillingMonth);

            return
                (!startMonth.HasValue ||
                 month >= startMonth.Value)
                &&
                (!endMonth.HasValue ||
                 month <= endMonth.Value);
        }).ToList();
    }
}
