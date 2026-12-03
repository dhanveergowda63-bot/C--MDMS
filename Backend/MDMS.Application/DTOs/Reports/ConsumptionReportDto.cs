using MDMS.Application.DTOs.Readings;

namespace MDMS.Application.DTOs.Reports;

public class ConsumptionReportDto
{
    public Guid? ZoneId { get; set; }

    public DateTime? From { get; set; }

    public DateTime? To { get; set; }

    public int TotalMeters { get; set; }

    public int TotalReadings { get; set; }

    public decimal TotalConsumption { get; set; }

    public decimal AverageConsumption { get; set; }

    public decimal PeakConsumption { get; set; }

    public decimal MinimumConsumption { get; set; }

    public IReadOnlyList<ConsumptionTrendDto>
        DailyConsumption { get; set; }
        = Array.Empty<ConsumptionTrendDto>();

    public IReadOnlyList<ConsumptionTrendDto>
        MonthlyConsumption { get; set; }
        = Array.Empty<ConsumptionTrendDto>();

    public DateTime GeneratedAt { get; set; }
}