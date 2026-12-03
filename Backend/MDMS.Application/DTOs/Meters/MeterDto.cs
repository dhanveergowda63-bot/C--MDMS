namespace MDMS.Application.DTOs.Meters;

public class MeterDto
{
    public Guid Id { get; set; }

    public string MeterNumber { get; set; } = string.Empty;

    public Guid OwnerId { get; set; }

    public string OwnerName { get; set; } = string.Empty;

    public Guid ZoneId { get; set; }

    public string ZoneName { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string TariffCategory { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public decimal LastReading { get; set; }

    public DateTime InstalledDate { get; set; }

    public DateTime? LastSyncedAt { get; set; }
}