using Giran.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Giran.Application.Common.Interfaces;

/// <summary>
/// Abstraction over the EF Core context so the application layer never depends on SQL Server.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<AppUser> Users { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<Building> Buildings { get; }
    DbSet<Unit> Units { get; }
    DbSet<Resident> Residents { get; }
    DbSet<Due> Dues { get; }
    DbSet<Payment> Payments { get; }
    DbSet<Expense> Expenses { get; }
    DbSet<MaintenanceRequest> MaintenanceRequests { get; }
    DbSet<Announcement> Announcements { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
