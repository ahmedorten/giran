using Giran.Domain.Common;
using Giran.Domain.Enums;

namespace Giran.Domain.Entities;

/// <summary>Monthly subscription charged to one unit.</summary>
public class Due : BaseEntity
{
    public Guid BuildingId { get; set; }
    public Building? Building { get; set; }

    public Guid UnitId { get; set; }
    public Unit? Unit { get; set; }

    /// <summary>Billing period in yyyy-MM format, e.g. "2026-11".</summary>
    public string Period { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DueStatus Status { get; set; } = DueStatus.Pending;
    public DateTime DueDate { get; set; }
    public DateTime? PaidAt { get; set; }
    public string? Note { get; set; }

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
