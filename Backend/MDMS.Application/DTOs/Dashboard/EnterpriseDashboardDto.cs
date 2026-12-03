
using MDMS.Application.DTOs.Alerts;
using MDMS.Application.DTOs.AuditLogs;
using MDMS.Application.DTOs.Bills;
using MDMS.Application.DTOs.Readings;
using MDMS.Application.DTOs.Zones;

namespace MDMS.Application.DTOs.Dashboard;

public class EnterpriseDashboardDto
{
    public int TotalMeters { get; set; }

    public int ActiveMeters { get; set; }

    public int DeactivatedMeters { get; set; }

    public int TotalZones { get; set; }

    public int ActiveZones { get; set; }

    public int TotalUsers { get; set; }

    public int TotalCustomers { get; set; }

    public int TotalZoneAdmins { get; set; }

    public int CriticalAlerts { get; set; }

    public int PendingAlerts { get; set; }

    public int ActiveAlerts { get; set; }

    public decimal TotalConsumption { get; set; }

    public decimal TotalRevenue { get; set; }

    public decimal TotalBilledAmount { get; set; }

    public decimal OutstandingAmount { get; set; }

    public decimal CollectionEfficiency { get; set; }

    public BillSummaryDto BillingSummary { get; set; }
        = new();

    public IReadOnlyList<ConsumptionTrendDto>
        MonthlyConsumption { get; set; }
        = Array.Empty<ConsumptionTrendDto>();

    public IReadOnlyList<ZoneDto>
        ZonePerformance { get; set; }
        = Array.Empty<ZoneDto>();

    public IReadOnlyList<AlertDto>
        RecentAlerts { get; set; }
        = Array.Empty<AlertDto>();

    public IReadOnlyList<AuditLogDto>
        RecentActivities { get; set; }
        = Array.Empty<AuditLogDto>();

    public DateTime GeneratedAt { get; set; }
}
