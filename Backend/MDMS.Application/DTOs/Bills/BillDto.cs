namespace MDMS.Application.DTOs.Bills;

public class BillDto
{
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public Guid MeterId { get; set; }

    public string MeterNumber { get; set; } = string.Empty;

    public Guid ZoneId { get; set; }

    public string ZoneName { get; set; } = string.Empty;

    public string BillingMonth { get; set; } = string.Empty;

    public decimal TotalConsumption { get; set; }

    public decimal Amount { get; set; }

    public string DueDate { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public decimal PaidAmount { get; set; }

    public string? PaidOn { get; set; }

    public decimal OutstandingAmount { get; set; }
}