namespace MDMS.Application.DTOs.Reports;

public class ZoneReportDto
{
    public Guid ZoneId { get; set; }

    public string ZoneName { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public int TotalCustomers { get; set; }

    public int TotalMeters { get; set; }

    public int ActiveMeters { get; set; }

    public int DeactivatedMeters { get; set; }

    public decimal MeterAvailability { get; set; }

    public decimal TotalConsumption { get; set; }

    public decimal TotalBilledAmount { get; set; }

    public decimal TotalCollectedAmount { get; set; }

    public decimal OutstandingAmount { get; set; }

    public decimal CollectionEfficiency { get; set; }

    public int ActiveAlerts { get; set; }

    public int CriticalAlerts { get; set; }
}