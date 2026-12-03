using MDMS.Domain.Common;
using MDMS.Domain.Enums;

namespace MDMS.Domain.Entities;

public class User : BaseEntity
{
    public string? PasswordHash { get; set; }

    public bool MustChangePassword { get; set; } = true;

    public DateTime? LastLoginAt { get; set; }
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    public EntityStatus Status { get; set; }
        = EntityStatus.Active;

    public Guid? ZoneId { get; set; }

    public Zone? Zone { get; set; }

    public ICollection<Meter> Meters { get; set; }
        = new List<Meter>();

    public ICollection<Bill> Bills { get; set; }
        = new List<Bill>();

    public ICollection<Notification> Notifications { get; set; }
        = new List<Notification>();
}