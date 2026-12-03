namespace MDMS.Application.DTOs.Readings;

public class ConsumptionSummaryDto
{
    public int TotalReadings { get; set; }

    public int TotalMeters { get; set; }

    public decimal TotalConsumption { get; set; }

    public decimal AverageConsumption { get; set; }

    public decimal MaximumConsumption { get; set; }

    public decimal MinimumConsumption { get; set; }

    public DateTime? FirstReadingAt { get; set; }

    public DateTime? LastReadingAt { get; set; }
}