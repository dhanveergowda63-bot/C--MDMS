
using MDMS.Application.DTOs.Alerts;
using MDMS.Application.DTOs.Bills;
using MDMS.Application.DTOs.Meters;
using MDMS.Application.DTOs.Readings;

namespace MDMS.Application.DTOs.Dashboard;

public class ZoneDashboardDto
{
    public Guid ZoneId { get; set; }

    public string ZoneName { get; set; }
        = string.Empty;

    public string Location { get; set; }
        = string.Empty;

    public int TotalMeters { get; set; }

    public int ActiveMeters { get; set; }

    public int DeactivatedMeters { get; set; }

    public int TotalCustomers { get; set; }

    public int CriticalAlerts { get; set; }

    public int PendingAlerts { get; set; }

    public int ActiveAlerts { get; set; }

    public decimal TotalConsumption { get; set; }

    public decimal AverageUsage { get; set; }

    public decimal TotalRevenue { get; set; }

    public decimal OutstandingAmount { get; set; }

    public decimal CollectionEfficiency { get; set; }

    public BillSummaryDto BillingSummary { get; set; }
        = new();

    public IReadOnlyList<ConsumptionTrendDto>
        MonthlyConsumption { get; set; }
        = Array.Empty<ConsumptionTrendDto>();

    public IReadOnlyList<MeterDto>
        RecentMeters { get; set; }
        = Array.Empty<MeterDto>();

    public IReadOnlyList<AlertDto>
        RecentAlerts { get; set; }
        = Array.Empty<AlertDto>();

    public DateTime GeneratedAt { get; set; }
}
