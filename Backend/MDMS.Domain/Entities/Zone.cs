using MDMS.Domain.Common;
using MDMS.Domain.Enums;

namespace MDMS.Domain.Entities;

public class Zone : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string Pincode { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public EntityStatus Status { get; set; }
        = EntityStatus.Active;

    public Guid? AssignedAdminId { get; set; }

    public User? AssignedAdmin { get; set; }

    public ICollection<User> Users { get; set; }
        = new List<User>();

    public ICollection<Meter> Meters { get; set; }
        = new List<Meter>();
}