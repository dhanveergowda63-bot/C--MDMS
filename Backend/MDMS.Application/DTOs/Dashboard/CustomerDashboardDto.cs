
using MDMS.Application.DTOs.Bills;
using MDMS.Application.DTOs.Meters;
using MDMS.Application.DTOs.Notifications;
using MDMS.Application.DTOs.Readings;

namespace MDMS.Application.DTOs.Dashboard;

public class CustomerDashboardDto
{
    public Guid CustomerId { get; set; }

    public string CustomerName { get; set; }
        = string.Empty;

    public string? ZoneName { get; set; }

    public int TotalMeters { get; set; }

    public int ActiveMeters { get; set; }

    public decimal CurrentConsumption { get; set; }

    public decimal CurrentBill { get; set; }

    public decimal OutstandingBalance { get; set; }

    public decimal LastPayment { get; set; }

    public int PendingBills { get; set; }

    public int OverdueBills { get; set; }

    public int UnreadNotifications { get; set; }

    public string? BillingMonth { get; set; }

    public IReadOnlyList<MeterDto>
        Meters { get; set; }
        = Array.Empty<MeterDto>();

    public IReadOnlyList<BillDto>
        RecentBills { get; set; }
        = Array.Empty<BillDto>();

    public IReadOnlyList<ConsumptionTrendDto>
        MonthlyConsumption { get; set; }
        = Array.Empty<ConsumptionTrendDto>();

    public IReadOnlyList<ConsumptionTrendDto>
        DailyConsumption { get; set; }
        = Array.Empty<ConsumptionTrendDto>();

    public IReadOnlyList<NotificationDto>
        RecentNotifications { get; set; }
        = Array.Empty<NotificationDto>();

    public DateTime GeneratedAt { get; set; }
}
