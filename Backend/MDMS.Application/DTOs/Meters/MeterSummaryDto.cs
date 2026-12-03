namespace MDMS.Application.DTOs.Meters;

public class MeterSummaryDto
{
    public int TotalMeters { get; set; }

    public int ActiveMeters { get; set; }

    public int DeactivatedMeters { get; set; }

    public int ResidentialMeters { get; set; }

    public int CommercialMeters { get; set; }

    public int IndustrialMeters { get; set; }
}