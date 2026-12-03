using MDMS.Domain.Common;

namespace MDMS.Domain.Entities;

public class BillDay : BaseEntity
{
    public Guid BillId { get; set; }

    public Bill Bill { get; set; } = null!;

    public DateTime Date { get; set; }

    public decimal Reading { get; set; }

    public decimal Consumption { get; set; }

    public decimal Cost { get; set; }
}