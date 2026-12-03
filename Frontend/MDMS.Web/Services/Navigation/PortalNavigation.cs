using Mdms.Web.Models.Portal;

namespace Mdms.Web.Services.Navigation;

public static class PortalNavigation
{
    private static readonly IReadOnlyDictionary<string, NavigationItem[]> Menus = new Dictionary<string, NavigationItem[]>
    {
        ["user"] = [new("Dashboard", "/user/dashboard", "⌂"), new("Bills & Payments", "/user/bills", "▤"), new("Meter Data", "/user/meter-data", "◉"), new("Alerts", "/user/alerts", "♧")],
        ["zone"] = [new("Dashboard", "/zone/dashboard", "⌂"), new("Meter Management", "/zone/meters", "◉"), new("User Management", "/zone/users", "♙"), new("Reports & Analytics", "/zone/reports", "▥"), new("Alerts", "/zone/alerts", "♧"), new("Settings", "/zone/settings", "⚙")],
        ["enterprise"] = [new("Dashboard", "/enterprise/dashboard", "⌂"), new("Zone Management", "/enterprise/zones", "⌖"), new("Meter Management", "/enterprise/meters", "◉"), new("User & Role Management", "/enterprise/users", "♙"), new("Reports & Analytics", "/enterprise/reports", "▥"), new("Alerts", "/enterprise/alerts", "♧"), new("Audit Logs", "/enterprise/audit-logs", "▤"), new("Settings", "/enterprise/settings", "⚙")]
    };

    public static bool IsValidRole(string role) => Menus.ContainsKey(role);

    public static IReadOnlyList<NavigationItem> For(string role) => Menus[role];
}
