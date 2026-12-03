
using MDMS.Application.DTOs.Bills;
using MDMS.Application.DTOs.Dashboard;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Application.Interfaces.Services;
using MDMS.Domain.Enums;

namespace MDMS.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IMeterService _meterService;
    private readonly IMeterRepository _meterRepository;
    private readonly IUserService _userService;
    private readonly IZoneService _zoneService;
    private readonly IBillService _billService;
    private readonly IReadingService _readingService;
    private readonly IAlertService _alertService;
    private readonly INotificationService _notificationService;
    private readonly IAuditLogService _auditLogService;

    public DashboardService(
        IMeterService meterService,
        IMeterRepository meterRepository,
        IUserService userService,
        IZoneService zoneService,
        IBillService billService,
        IReadingService readingService,
        IAlertService alertService,
        INotificationService notificationService,
        IAuditLogService auditLogService)
    {
        _meterService = meterService;
        _meterRepository = meterRepository;
        _userService = userService;
        _zoneService = zoneService;
        _billService = billService;
        _readingService = readingService;
        _alertService = alertService;
        _notificationService = notificationService;
        _auditLogService = auditLogService;
    }

    // =========================================
    // ENTERPRISE ADMIN DASHBOARD
    // =========================================

    public async Task<EnterpriseDashboardDto>
        GetEnterpriseDashboardAsync(
            CancellationToken cancellationToken = default)
    {
        var meters = await _meterService
            .GetSummaryAsync(cancellationToken);

        var users = await _userService
            .GetSummaryAsync(cancellationToken);

        var zones = await _zoneService
            .GetSummaryAsync(cancellationToken);

        var billing = await _billService
            .GetSummaryAsync(cancellationToken);

        var consumption = await _readingService
            .GetSummaryAsync(
                cancellationToken: cancellationToken);

        var alerts = await _alertService
            .GetSummaryAsync(
                cancellationToken: cancellationToken);

        var monthlyConsumption = await _readingService
            .GetMonthlyAsync(
                cancellationToken: cancellationToken);

        var zonePerformance = await _zoneService
            .GetAllAsync(cancellationToken);

        var recentAlerts = await _alertService
            .GetAllAsync(
                cancellationToken: cancellationToken);

        var recentActivities = await _auditLogService
            .GetAllAsync(
                limit: 5,
                cancellationToken: cancellationToken);

        return new EnterpriseDashboardDto
        {
            TotalMeters = meters.TotalMeters,

            ActiveMeters = meters.ActiveMeters,

            DeactivatedMeters = meters.DeactivatedMeters,

            TotalZones = zones.TotalZones,

            ActiveZones = zones.ActiveZones,

            TotalUsers = users.TotalUsers,

            TotalCustomers = users.TotalCustomers,

            TotalZoneAdmins = users.TotalZoneAdmins,

            CriticalAlerts = alerts.ActiveCriticalAlerts,

            PendingAlerts = alerts.PendingAlerts,

            ActiveAlerts = alerts.ActiveAlerts,

            TotalConsumption = consumption.TotalConsumption,

            TotalRevenue = billing.TotalCollectedAmount,

            TotalBilledAmount = billing.TotalBilledAmount,

            OutstandingAmount = billing.OutstandingAmount,

            CollectionEfficiency =
                billing.CollectionEfficiency,

            BillingSummary = billing,

            MonthlyConsumption = monthlyConsumption
                .TakeLast(12)
                .ToList(),

            ZonePerformance = zonePerformance,

            RecentAlerts = recentAlerts
                .Take(5)
                .ToList(),

            RecentActivities = recentActivities,

            GeneratedAt = DateTime.UtcNow
        };
    }

    // =========================================
    // ZONE ADMIN DASHBOARD
    // =========================================

    public async Task<ZoneDashboardDto?>
        GetZoneDashboardAsync(
            Guid zoneId,
            CancellationToken cancellationToken = default)
    {
        var zone = await _zoneService.GetByIdAsync(
            zoneId, cancellationToken);

        if (zone is null)
            return null;

        var meters = await _meterRepository
            .GetByZoneIdAsync(
                zoneId, cancellationToken);

        var bills = await _billService
            .GetByZoneIdAsync(
                zoneId, cancellationToken);

        var billing = CalculateBillingSummary(bills);

        var consumption = await _readingService
            .GetSummaryAsync(
                zoneId: zoneId,
                cancellationToken: cancellationToken);

        var monthlyConsumption = await _readingService
            .GetMonthlyAsync(
                zoneId: zoneId,
                cancellationToken: cancellationToken);

        var alerts = await _alertService
            .GetSummaryAsync(
                zoneId: zoneId,
                cancellationToken: cancellationToken);

        var recentAlerts = await _alertService
            .GetAllAsync(
                zoneId: zoneId,
                cancellationToken: cancellationToken);

        return new ZoneDashboardDto
        {
            ZoneId = zone.Id,

            ZoneName = zone.Name,

            Location = zone.Location,

            TotalMeters = zone.TotalMeters,

            ActiveMeters = zone.ActiveMeters,

            DeactivatedMeters = zone.DeactivatedMeters,

            TotalCustomers = zone.TotalCustomers,

            CriticalAlerts = alerts.ActiveCriticalAlerts,

            PendingAlerts = alerts.PendingAlerts,

            ActiveAlerts = alerts.ActiveAlerts,

            TotalConsumption = consumption.TotalConsumption,

            AverageUsage = consumption.AverageConsumption,

            TotalRevenue = billing.TotalCollectedAmount,

            OutstandingAmount = billing.OutstandingAmount,

            CollectionEfficiency =
                billing.CollectionEfficiency,

            BillingSummary = billing,

            MonthlyConsumption = monthlyConsumption
                .TakeLast(12)
                .ToList(),

            RecentMeters = meters
                .OrderByDescending(m => m.InstalledDate)
                .Take(5)
                .ToList(),

            RecentAlerts = recentAlerts
                .Take(5)
                .ToList(),

            GeneratedAt = DateTime.UtcNow
        };
    }

    // =========================================
    // CUSTOMER DASHBOARD
    // =========================================

    public async Task<CustomerDashboardDto?>
        GetCustomerDashboardAsync(
            Guid customerId,
            CancellationToken cancellationToken = default)
    {
        var customer = await _userService.GetByIdAsync(
            customerId, cancellationToken);

        if (customer is null ||
            customer.Role != nameof(UserRole.EndUser))
        {
            return null;
        }

        var meters = await _meterRepository
            .GetByCustomerIdAsync(
                customerId, cancellationToken);

        var bills = await _billService
            .GetByCustomerIdAsync(
                customerId, cancellationToken);

        var billing = await _billService
            .GetCustomerSummaryAsync(
                customerId, cancellationToken);

        var monthlyConsumption = await _readingService
            .GetMonthlyAsync(
                customerId: customerId,
                cancellationToken: cancellationToken);

        var dailyConsumption = await _readingService
            .GetDailyAsync(
                customerId: customerId,
                cancellationToken: cancellationToken);

        var notifications = await _notificationService
            .GetAllAsync(
                userId: customerId,
                cancellationToken: cancellationToken);

        var notificationSummary = await _notificationService
            .GetSummaryAsync(
                customerId, cancellationToken);

        // Repository already returns bills ordered
        // by billing month, newest first.

        var latestBill = bills.FirstOrDefault();

        var latestMonthBills = latestBill is null
            ? new List<BillDto>()
            : bills.Where(b =>
                b.BillingMonth == latestBill.BillingMonth)
                .ToList();

        var latestConsumption =
            monthlyConsumption.LastOrDefault();

        var lastPaidBill = bills
            .Where(b =>
                b.PaidAmount > 0 &&
                !string.IsNullOrWhiteSpace(b.PaidOn))
            .OrderByDescending(b =>
                DateTime.TryParse(b.PaidOn, out var date)
                    ? date
                    : DateTime.MinValue)
            .FirstOrDefault();

        return new CustomerDashboardDto
        {
            CustomerId = customer.Id,

            CustomerName = customer.Name,

            ZoneName = customer.ZoneName,

            TotalMeters = meters.Count,

            ActiveMeters = meters.Count(m =>
                m.Status == nameof(EntityStatus.Active)),

            CurrentConsumption =
                latestConsumption?.TotalConsumption ?? 0,

            CurrentBill = latestMonthBills
                .Sum(b => b.Amount),

            OutstandingBalance =
                billing.OutstandingAmount,

            LastPayment =
                lastPaidBill?.PaidAmount ?? 0,

            PendingBills = billing.PendingBills,

            OverdueBills = billing.OverdueBills,

            UnreadNotifications =
                notificationSummary.UnreadNotifications,

            BillingMonth = latestBill?.BillingMonth,

            Meters = meters,

            RecentBills = bills
                .Take(5)
                .ToList(),

            MonthlyConsumption = monthlyConsumption
                .TakeLast(12)
                .ToList(),

            DailyConsumption = dailyConsumption
                .TakeLast(30)
                .ToList(),

            RecentNotifications = notifications
                .Take(5)
                .ToList(),

            GeneratedAt = DateTime.UtcNow
        };
    }

    // =========================================
    // BILLING STATISTICS HELPER
    // =========================================

    private static BillSummaryDto CalculateBillingSummary(
        IReadOnlyList<BillDto> bills)
    {
        var totalBilled = bills.Sum(b => b.Amount);

        var totalCollected = bills.Sum(b => b.PaidAmount);

        return new BillSummaryDto
        {
            TotalBills = bills.Count,

            PaidBills = bills.Count(b =>
                b.Status == nameof(BillStatus.Paid)),

            PendingBills = bills.Count(b =>
                b.Status == nameof(BillStatus.Pending)),

            OverdueBills = bills.Count(b =>
                b.Status == nameof(BillStatus.Overdue)),

            TotalBilledAmount = totalBilled,

            TotalCollectedAmount = totalCollected,

            OutstandingAmount = bills.Sum(
                b => b.OutstandingAmount),

            TotalConsumption = bills.Sum(
                b => b.TotalConsumption),

            AverageBillAmount = bills.Count == 0
                ? 0
                : Math.Round(
                    bills.Average(b => b.Amount), 2),

            CollectionEfficiency = totalBilled == 0
                ? 0
                : Math.Round(
                    totalCollected / totalBilled * 100, 2)
        };
    }
}
