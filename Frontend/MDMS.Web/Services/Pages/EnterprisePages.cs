using Mdms.Web.Models.Portal;
namespace Mdms.Web.Services.Pages;
public static partial class PortalPageCatalog
{
    private static void RegisterEnterprise(Register Add)
    {
        Add("enterprise", "dashboard", "Dashboard", "Organisation-wide meter operations and alerts.", "api/dashboard/enterprise", "dashboard", "Average consumption by zone", null,
            Stats(("Total zones", "Service areas", "⌖"), ("Total meters", "Across all zones", "◉"), ("Critical alerts", "Require attention", "♧")),
            quickLinks: [("Manage Zones", "/enterprise/zones"), ("View Alerts", "/enterprise/alerts"), ("Audit Logs", "/enterprise/audit-logs")]);
        Add("enterprise", "zones", "Zone Management", "Review zone ownership and service coverage.", "api/zones", columns: Columns(("Zone ID", "id"), ("Zone name", "name"), ("Assigned admin", "adminName"), ("Meters", "totalMeters"), ("Status", "status"), ("Actions", "id")), filters: ["Search zones", "Status"], action: "Add Zone");
        Add("enterprise", "zones-details", "Zone Details", "Zone summary, meters and customers.", "api/zones", "details", tabs: ["Overview", "Meters", "Users"]);
        Add("enterprise", "meters", "Meter Management", "Monitor meters across all service zones.", "api/meters?scope=enterprise", columns: Columns(("Meter ID", "id"), ("Owner", "ownerName"), ("Zone", "zoneName"), ("Status", "status"), ("Last reading", "lastReadingKwh")), filters: ["Search meters", "Zone", "Status"]);
        Add("enterprise", "users", "User & Role Management", "Review enterprise admins, zone admins and customers.", "api/users", "chart-table", "User status overview", columns: Columns(("User ID", "id"), ("Name", "name"), ("Email", "email"), ("Role", "role"), ("Zone", "zoneId"), ("Status", "status")), filters: ["Search users", "Role", "Zone"], tabs: ["Admins", "Consumers"]);
        Add("enterprise", "reports", "Reports & Analytics", "Compare consumption between zones.", "api/reports/consumption", "chart-table", "Consumption by zone", columns: Columns(("Zone", "zoneName"), ("Period", "period"), ("Average usage", "averageConsumption")), filters: ["Period"]);
        Add("enterprise", "alerts", "Alerts", "Review alerts from across the organisation.", "api/alerts", columns: Columns(("Severity", "severity"), ("Alert", "message"), ("Meter", "meterId"), ("Zone", "zoneName"), ("Created", "createdAt"), ("Status", "status")), filters: ["Severity", "Status", "Zone"]);
        Add("enterprise", "audit-logs", "Audit Logs", "Track administrative activity and outcomes.", "api/audit-logs", columns: Columns(("Log ID", "id"), ("Timestamp", "createdAt"), ("User", "userName"), ("Action", "action"), ("Resource", "resource"), ("Status", "status")), filters: ["User", "Status", "Date range"]);
        Add("enterprise", "settings", "Settings & Configuration", "Organisation-wide policies and preferences.", "api/settings/enterprise", "settings", tabs: ["General", "Security", "Notifications"]);
    }
}
