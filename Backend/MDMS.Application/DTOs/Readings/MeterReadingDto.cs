namespace MDMS.Application.DTOs.Readings;

public class MeterReadingDto
{
    public Guid Id { get; set; }

    public Guid MeterId { get; set; }

    public string MeterNumber { get; set; } = string.Empty;

    public Guid CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public Guid ZoneId { get; set; }

    public string ZoneName { get; set; } = string.Empty;

    public decimal ReadingValue { get; set; }

    public decimal Consumption { get; set; }

    public DateTime ReadingTimestamp { get; set; }

    public string Source { get; set; } = string.Empty;

    public string? Notes { get; set; }
}