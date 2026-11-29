using Microsoft.AspNetCore.Identity;

namespace Giran.Domain.Entities;

/// <summary>Application user. Roles (Admin, Manager, Resident) live in ASP.NET Core Identity.</summary>
public class AppUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Building> ManagedBuildings { get; set; } = new List<Building>();
    public ICollection<Resident> Memberships { get; set; } = new List<Resident>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
