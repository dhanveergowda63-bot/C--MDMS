namespace MDMS.Application.DTOs.Readings;

public class ConsumptionTrendDto
{
    public string Period { get; set; } = string.Empty;

    public decimal TotalConsumption { get; set; }

    public decimal AverageConsumption { get; set; }

    public int ReadingCount { get; set; }
}