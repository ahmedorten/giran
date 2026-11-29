using Giran.Domain.Common;
using Giran.Domain.Enums;

namespace Giran.Domain.Entities;

public class Expense : BaseEntity
{
    public Guid BuildingId { get; set; }
    public Building? Building { get; set; }

    public ExpenseCategory Category { get; set; } = ExpenseCategory.Other;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Amount { get; set; }
    public DateTime SpentAt { get; set; }
    public string? Vendor { get; set; }
    public string? ReceiptUrl { get; set; }
    public Guid CreatedByUserId { get; set; }
}
