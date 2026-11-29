using Giran.Domain.Common;

namespace Giran.Domain.Entities;

/// <summary>Links a person (registered user or invited by email) to a unit in a building.</summary>
public class Resident : BaseEntity
{
    public Guid BuildingId { get; set; }
    public Building? Building { get; set; }

    public Guid UnitId { get; set; }
    public Unit? Unit { get; set; }

    /// <summary>Null until the invited person registers with the same email.</summary>
    public Guid? UserId { get; set; }
    public AppUser? User { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsOwner { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
