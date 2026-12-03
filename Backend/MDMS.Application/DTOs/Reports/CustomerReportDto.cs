namespace MDMS.Application.DTOs.Reports;

public class CustomerReportDto
{
    public Guid CustomerId { get; set; }

    public string CustomerName { get; set; }
        = string.Empty;

    public string? ZoneName { get; set; }

    public int TotalMeters { get; set; }

    public decimal TotalConsumption { get; set; }

    public decimal AverageConsumption { get; set; }

    public decimal TotalBilledAmount { get; set; }

    public decimal TotalPaidAmount { get; set; }

    public decimal OutstandingAmount { get; set; }

    public int PendingBills { get; set; }

    public int OverdueBills { get; set; }
}