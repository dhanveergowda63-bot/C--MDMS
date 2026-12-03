using MDMS.Domain.Common;
using MDMS.Domain.Enums;

namespace MDMS.Domain.Entities;

public class Meter : BaseEntity
{
    public string MeterNumber { get; set; }
        = string.Empty;

    public Guid OwnerId { get; set; }

    public User Owner { get; set; } = null!;

    public Guid ZoneId { get; set; }

    public Zone Zone { get; set; } = null!;

    public string Address { get; set; }
        = string.Empty;

    public string TariffCategory { get; set; }
        = string.Empty;

    public EntityStatus Status { get; set; }
        = EntityStatus.Active;

    public decimal LastReading { get; set; }

    public DateTime InstalledDate { get; set; }

    public DateTime? LastSyncedAt { get; set; }

    public ICollection<MeterReading> Readings { get; set; }
        = new List<MeterReading>();

    public ICollection<Bill> Bills { get; set; }
        = new List<Bill>();
}