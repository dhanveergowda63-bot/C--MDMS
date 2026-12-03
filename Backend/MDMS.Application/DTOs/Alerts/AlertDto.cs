namespace MDMS.Application.DTOs.Alerts;

public class AlertDto
{
    public Guid Id { get; set; }

    public Guid ZoneId { get; set; }

    public string ZoneName { get; set; } = string.Empty;

    public Guid? MeterId { get; set; }

    public string? MeterNumber { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}