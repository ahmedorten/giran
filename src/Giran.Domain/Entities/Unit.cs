using Giran.Domain.Common;

namespace Giran.Domain.Entities;

public class Unit : BaseEntity
{
    public Guid BuildingId { get; set; }
    public Building? Building { get; set; }

    /// <summary>Apartment number or label, e.g. "3" or "12A".</summary>
    public string Number { get; set; } = string.Empty;
    public int Floor { get; set; }
    public int? Rooms { get; set; }
    /// <summary>Optional per-unit override of the building subscription.</summary>
    public decimal? MonthlyFeeOverride { get; set; }
    public string? Notes { get; set; }

    public ICollection<Resident> Residents { get; set; } = new List<Resident>();
    public ICollection<Due> Dues { get; set; } = new List<Due>();
}
