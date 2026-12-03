using MDMS.Domain.Common;

namespace MDMS.Domain.Entities;

public class AuditLog : BaseEntity
{
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    public string Action { get; set; } = string.Empty;

    public string Resource { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}