namespace MDMS.Application.DTOs.Reports;

public class RevenueReportDto
{
    public Guid? ZoneId { get; set; }

    public DateTime? From { get; set; }

    public DateTime? To { get; set; }

    public int TotalBills { get; set; }

    public int PaidBills { get; set; }

    public int PendingBills { get; set; }

    public int OverdueBills { get; set; }

    public decimal TotalBilledAmount { get; set; }

    public decimal TotalCollectedAmount { get; set; }

    public decimal OutstandingAmount { get; set; }

    public decimal CollectionEfficiency { get; set; }

    public decimal AverageBillAmount { get; set; }

    public IReadOnlyList<MonthlyRevenueDto>
        MonthlyRevenue { get; set; }
        = Array.Empty<MonthlyRevenueDto>();

    public DateTime GeneratedAt { get; set; }
}

public class MonthlyRevenueDto
{
    public string Period { get; set; } = string.Empty;

    public int TotalBills { get; set; }

    public decimal BilledAmount { get; set; }

    public decimal CollectedAmount { get; set; }

    public decimal OutstandingAmount { get; set; }
}