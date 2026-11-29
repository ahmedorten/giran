namespace Giran.Domain.Common;

/// <summary>
/// Base type for every persisted aggregate. Audit fields are filled by the DbContext.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
