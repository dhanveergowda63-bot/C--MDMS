namespace MDMS.Application.DTOs.Reports;

public class MeterReportDto
{
    public Guid MeterId { get; set; }

    public string MeterNumber { get; set; }
        = string.Empty;

    public string CustomerName { get; set; }
        = string.Empty;

    public string ZoneName { get; set; }
        = string.Empty;

    public string TariffCategory { get; set; }
        = string.Empty;

    public string Status { get; set; }
        = string.Empty;

    public decimal LastReading { get; set; }

    public decimal TotalConsumption { get; set; }

    public int TotalReadings { get; set; }

    public DateTime? LastSyncedAt { get; set; }
}