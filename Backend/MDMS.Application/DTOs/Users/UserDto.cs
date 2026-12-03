namespace MDMS.Application.DTOs.Users;

public class UserDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public Guid? ZoneId { get; set; }

    public string? ZoneName { get; set; }

    public int MeterCount { get; set; }

    public DateTime CreatedAt { get; set; }
}