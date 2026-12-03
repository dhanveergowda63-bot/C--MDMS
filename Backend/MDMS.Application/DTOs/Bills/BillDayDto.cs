namespace MDMS.Application.DTOs.Bills;

public class BillDayDto
{
    public Guid Id { get; set; }

    public Guid BillId { get; set; }

    public string Date { get; set; } = string.Empty;

    public decimal Reading { get; set; }

    public decimal Consumption { get; set; }

    public decimal Cost { get; set; }
}