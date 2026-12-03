using Mdms.Web.Models.Portal;
namespace Mdms.Web.Services.Pages;
public static partial class PortalPageCatalog
{
    private static void RegisterZone(Register Add)
    {
        Add("zone", "dashboard", "Dashboard", "Operational summary for your assigned zone.", "api/dashboard/zone", "dashboard", "Zone consumption", null,
            Stats(("Active meters", "Meters currently reporting", "◉"), ("Average usage", "Compared with monthly average", "↗"), ("Pending alerts", "Need review", "♧")),
            quickLinks: [("Add Meter", "/zone/meters?form=add"), ("View Customers", "/zone/users"), ("Generate Report", "/zone/reports")]);
        Add("zone", "meters", "Meter Management", "Meters assigned to your service area.", "api/meters?scope=zone", columns: Columns(("Meter ID", "id"), ("Owner", "ownerName"), ("Status", "status"), ("Last reading", "lastReadingKwh"), ("Actions", "id")), filters: ["Search meters", "Status"], action: "Add Meter");
        Add("zone", "meters-details", "Meter Details", "Readings and installation details for this meter.", "api/meters", "details", "Meter usage", columns: Columns(("Date", "date"), ("Reading", "readingKwh"), ("Consumption", "consumptionKwh"), ("Notes", "notes")));
        Add("zone", "users", "User Management", "Customers and their linked meters in this zone.", "api/customers?scope=zone", columns: Columns(("Customer ID", "id"), ("Name", "name"), ("Email", "email"), ("Phone", "phone"), ("Meters", "meterCount"), ("Status", "status")), filters: ["Search customers", "Status"]);
        Add("zone", "reports", "Reports & Analytics", "Energy consumption trends for your zone.", "api/dashboard/zone", "chart-table", "Energy usage trend", columns: Columns(("Date", "date"), ("Meter", "meterId"), ("Consumption", "consumptionKwh"), ("Notes", "notes")), filters: ["From date", "To date", "Meter"], action: "Generate Report");
        Add("zone", "alerts", "Alerts", "Alerts raised for meters in your assigned zone.", "api/alerts?scope=zone", columns: Columns(("Severity", "severity"), ("Alert", "message"), ("Meter", "meterId"), ("Created", "createdAt"), ("Status", "status")), filters: ["Severity", "Status"]);
        Add("zone", "settings", "Settings", "Alert thresholds and notification channels.", "api/settings/zone", "settings", tabs: ["Thresholds", "Notifications"]);

        Add("zone", "users-details", "Customer Details", "Customer information and associated meters.", "api/customers", "details", columns: Columns(("Meter ID", "id"), ("Status", "status"), ("Last reading", "lastReadingKwh")));
    }
}
