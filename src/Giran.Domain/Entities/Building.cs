using Giran.Domain.Common;

namespace Giran.Domain.Entities;

/// <summary>A residential building managed by one manager and shared with its residents.</summary>
public class Building : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = "Cairo";
    /// <summary>Short code residents use to join the building.</summary>
    public string JoinCode { get; set; } = string.Empty;
    public string? Notes { get; set; }
    /// <summary>Default monthly subscription per unit, in EGP.</summary>
    public decimal MonthlyFee { get; set; }

    public Guid ManagerId { get; set; }
    public AppUser? Manager { get; set; }

    public ICollection<Unit> Units { get; set; } = new List<Unit>();
    public ICollection<Resident> Residents { get; set; } = new List<Resident>();
    public ICollection<Due> Dues { get; set; } = new List<Due>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    public ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
    public ICollection<Announcement> Announcements { get; set; } = new List<Announcement>();
}
