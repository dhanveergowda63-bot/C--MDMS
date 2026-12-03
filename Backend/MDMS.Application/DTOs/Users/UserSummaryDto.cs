namespace MDMS.Application.DTOs.Users;

public class UserSummaryDto
{
    public int TotalUsers { get; set; }

    public int TotalCustomers { get; set; }

    public int TotalZoneAdmins { get; set; }

    public int TotalEnterpriseAdmins { get; set; }

    public int ActiveUsers { get; set; }

    public int DeactivatedUsers { get; set; }
}