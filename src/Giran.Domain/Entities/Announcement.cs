using Giran.Domain.Common;

namespace Giran.Domain.Entities;

public class Announcement : BaseEntity
{
    public Guid BuildingId { get; set; }
    public Building? Building { get; set; }

    public Guid AuthorUserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsPinned { get; set; }
    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
}
