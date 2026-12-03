using Mdms.Web.Models.Portal;
namespace Mdms.Web.Services.Pages;
public static partial class PortalPageCatalog
{
    private static void RegisterEndUser(Register Add)
    {
        Add("user", "dashboard", "Dashboard", "Your energy use, bills and account at a glance.", "api/dashboard/end-user", "dashboard", "Consumption overview", null,
            Stats(("Current consumption", "This month so far", "◉"), ("This month's bill", "Due date shown on bill", "₹"), ("Outstanding balance", "From unpaid bills", "▤"), ("Last payment", "Paid-on date", "₹")),
            quickLinks: [("Pay Bill", "/user/bills"), ("View Bill History", "/user/bills"), ("Detailed Usage", "/user/meter-data"), ("Notifications", "/user/alerts")]);
        Add("user", "bills", "Bills & Payments", "Review bill history and payment status.", "api/bills", columns: Columns(("Billing month", "month"), ("Amount", "amount"), ("Due date", "dueDate"), ("Status", "status"), ("Action", "id")), filters: ["Search bills", "Payment status"]);
        Add("user", "bills-details", "Bill Details", "Bill summary and daily usage breakdown.", "api/bills", "details", columns: Columns(("Date", "date"), ("Reading", "reading"), ("Consumption", "consumption"), ("Cost", "cost")));
        Add("user", "meter-data", "Meter Data", "Compare recent and historical meter readings.", "api/meters", "chart-table", "Consumption trend", columns: Columns(("Date", "date"), ("Reading", "readingKwh"), ("Difference", "consumptionKwh"), ("Notes", "notes")), filters: ["From date", "To date", "Time range"]);
        Add("user", "alerts", "Alerts & Notifications", "Billing, consumption and service updates.", "api/notifications", columns: Columns(("Notification", "message"), ("Type", "type"), ("Date", "createdAt"), ("Status", "status")), filters: ["All", "Unread"]);
        Add("user", "profile", "Profile & Settings", "Manage your profile, security and notification preferences.", "", "settings", tabs: ["Profile", "Security", "Notifications"]);

    }
}
