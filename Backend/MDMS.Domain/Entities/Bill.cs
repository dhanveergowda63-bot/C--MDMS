using MDMS.Domain.Common;
using MDMS.Domain.Enums;

namespace MDMS.Domain.Entities;

public class Bill : BaseEntity
{
    public Guid CustomerId { get; set; }

    public User Customer { get; set; } = null!;

    public Guid MeterId { get; set; }

    public Meter Meter { get; set; } = null!;

    public DateTime BillingMonth { get; set; }

    public decimal TotalConsumption { get; set; }

    public decimal Amount { get; set; }

    public DateTime DueDate { get; set; }

    public BillStatus Status { get; set; }

    public decimal PaidAmount { get; set; }

    public DateTime? PaidOn { get; set; }

    public ICollection<BillDay> BillDays { get; set; }
        = new List<BillDay>();
}