namespace MDMS.Application.DTOs.Zones;

public class ZoneSummaryDto
{
    public int TotalZones { get; set; }

    public int ActiveZones { get; set; }

    public int DeactivatedZones { get; set; }

    public int AssignedZones { get; set; }

    public int UnassignedZones { get; set; }

    public int TotalCustomers { get; set; }

    public int TotalMeters { get; set; }
}