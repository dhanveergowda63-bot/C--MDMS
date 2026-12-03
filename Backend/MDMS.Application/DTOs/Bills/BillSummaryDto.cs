namespace MDMS.Application.DTOs.Bills;

public class BillSummaryDto
{
    public int TotalBills { get; set; }

    public int PaidBills { get; set; }

    public int PendingBills { get; set; }

    public int OverdueBills { get; set; }

    public decimal TotalBilledAmount { get; set; }

    public decimal TotalCollectedAmount { get; set; }

    public decimal OutstandingAmount { get; set; }

    public decimal TotalConsumption { get; set; }

    public decimal AverageBillAmount { get; set; }

    public decimal CollectionEfficiency { get; set; }
}