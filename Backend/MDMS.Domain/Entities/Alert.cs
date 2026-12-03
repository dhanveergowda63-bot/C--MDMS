using MDMS.Domain.Common;
using MDMS.Domain.Enums;

namespace MDMS.Domain.Entities;

public class Alert : BaseEntity
{
    public Guid ZoneId { get; set; }

    public Zone Zone { get; set; } = null!;

    public Guid? MeterId { get; set; }

    public Meter? Meter { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public AlertSeverity Severity { get; set; }

    public AlertStatus Status { get; set; }
        = AlertStatus.Pending;
}