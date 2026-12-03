namespace MDMS.Application.DTOs.Zones;

public class ZoneDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string Pincode { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public Guid? AssignedAdminId { get; set; }

    public string? AssignedAdminName { get; set; }

    public int TotalCustomers { get; set; }

    public int TotalMeters { get; set; }

    public int ActiveMeters { get; set; }

    public int DeactivatedMeters { get; set; }

    public DateTime CreatedAt { get; set; }
}