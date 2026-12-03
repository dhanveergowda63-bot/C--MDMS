using MDMS.Domain.Common;

namespace MDMS.Domain.Entities;

public class MeterReading : BaseEntity
{
    public Guid MeterId { get; set; }

    public Meter Meter { get; set; } = null!;

    public decimal ReadingValue { get; set; }

    public decimal Consumption { get; set; }

    public DateTime ReadingTimestamp { get; set; }

    public string Source { get; set; } = "Smart Meter";

    public string Notes { get; set; } = string.Empty;
}