using Giran.Domain.Common;
using Giran.Domain.Enums;

namespace Giran.Domain.Entities;

public class Payment : BaseEntity
{
    public Guid BuildingId { get; set; }
    public Building? Building { get; set; }

    public Guid UnitId { get; set; }
    public Unit? Unit { get; set; }

    public Guid? DueId { get; set; }
    public Due? Due { get; set; }

    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; } = PaymentMethod.Cash;
    public string? Reference { get; set; }
    public DateTime PaidAt { get; set; }
    public Guid RecordedByUserId { get; set; }
    public string? ReceiptUrl { get; set; }
    public string? Note { get; set; }
}
