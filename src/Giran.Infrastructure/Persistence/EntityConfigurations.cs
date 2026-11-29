using Giran.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Giran.Infrastructure.Persistence;

public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.Property(u => u.FullName).IsRequired().HasMaxLength(120);
        builder.Property(u => u.AvatarUrl).HasMaxLength(500);
    }
}

public class BuildingConfiguration : IEntityTypeConfiguration<Building>
{
    public void Configure(EntityTypeBuilder<Building> builder)
    {
        builder.Property(b => b.Name).IsRequired().HasMaxLength(120);
        builder.Property(b => b.Address).IsRequired().HasMaxLength(250);
        builder.Property(b => b.City).IsRequired().HasMaxLength(80);
        builder.Property(b => b.JoinCode).IsRequired().HasMaxLength(12);
        builder.Property(b => b.Notes).HasMaxLength(1000);
        builder.Property(b => b.MonthlyFee).HasPrecision(18, 2);
        builder.HasIndex(b => b.JoinCode).IsUnique();

        builder.HasOne(b => b.Manager)
            .WithMany(u => u.ManagedBuildings)
            .HasForeignKey(b => b.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.Property(u => u.Number).IsRequired().HasMaxLength(20);
        builder.Property(u => u.Notes).HasMaxLength(500);
        builder.Property(u => u.MonthlyFeeOverride).HasPrecision(18, 2);
        builder.HasIndex(u => new { u.BuildingId, u.Number }).IsUnique();

        builder.HasOne(u => u.Building)
            .WithMany(b => b.Units)
            .HasForeignKey(u => u.BuildingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class ResidentConfiguration : IEntityTypeConfiguration<Resident>
{
    public void Configure(EntityTypeBuilder<Resident> builder)
    {
        builder.Property(r => r.FullName).IsRequired().HasMaxLength(120);
        builder.Property(r => r.Email).IsRequired().HasMaxLength(200);
        builder.Property(r => r.Phone).HasMaxLength(30);
        builder.HasIndex(r => new { r.BuildingId, r.Email }).IsUnique();
        builder.HasIndex(r => r.UserId);

        builder.HasOne(r => r.Building)
            .WithMany(b => b.Residents)
            .HasForeignKey(r => r.BuildingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.Unit)
            .WithMany(u => u.Residents)
            .HasForeignKey(r => r.UnitId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.User)
            .WithMany(u => u.Memberships)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class DueConfiguration : IEntityTypeConfiguration<Due>
{
    public void Configure(EntityTypeBuilder<Due> builder)
    {
        builder.Property(d => d.Period).IsRequired().HasMaxLength(7);
        builder.Property(d => d.Amount).HasPrecision(18, 2);
        builder.Property(d => d.Note).HasMaxLength(500);
        builder.HasIndex(d => new { d.UnitId, d.Period }).IsUnique();
        builder.HasIndex(d => new { d.BuildingId, d.Period });

        builder.HasOne(d => d.Building)
            .WithMany(b => b.Dues)
            .HasForeignKey(d => d.BuildingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(d => d.Unit)
            .WithMany(u => u.Dues)
            .HasForeignKey(d => d.UnitId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.Property(p => p.Amount).HasPrecision(18, 2);
        builder.Property(p => p.Reference).HasMaxLength(120);
        builder.Property(p => p.ReceiptUrl).HasMaxLength(500);
        builder.Property(p => p.Note).HasMaxLength(500);
        builder.HasIndex(p => new { p.BuildingId, p.PaidAt });

        builder.HasOne(p => p.Building)
            .WithMany(b => b.Payments)
            .HasForeignKey(p => p.BuildingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Unit)
            .WithMany()
            .HasForeignKey(p => p.UnitId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Due)
            .WithMany(d => d.Payments)
            .HasForeignKey(p => p.DueId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.Property(e => e.Title).IsRequired().HasMaxLength(150);
        builder.Property(e => e.Description).HasMaxLength(1000);
        builder.Property(e => e.Amount).HasPrecision(18, 2);
        builder.Property(e => e.Vendor).HasMaxLength(150);
        builder.Property(e => e.ReceiptUrl).HasMaxLength(500);
        builder.HasIndex(e => new { e.BuildingId, e.SpentAt });

        builder.HasOne(e => e.Building)
            .WithMany(b => b.Expenses)
            .HasForeignKey(e => e.BuildingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class MaintenanceRequestConfiguration : IEntityTypeConfiguration<MaintenanceRequest>
{
    public void Configure(EntityTypeBuilder<MaintenanceRequest> builder)
    {
        builder.Property(m => m.Title).IsRequired().HasMaxLength(150);
        builder.Property(m => m.Description).IsRequired().HasMaxLength(2000);
        builder.Property(m => m.PhotoUrl).HasMaxLength(500);
        builder.Property(m => m.ResolutionNote).HasMaxLength(2000);
        builder.HasIndex(m => new { m.BuildingId, m.Status });

        builder.HasOne(m => m.Building)
            .WithMany(b => b.MaintenanceRequests)
            .HasForeignKey(m => m.BuildingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(m => m.Unit)
            .WithMany()
            .HasForeignKey(m => m.UnitId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class AnnouncementConfiguration : IEntityTypeConfiguration<Announcement>
{
    public void Configure(EntityTypeBuilder<Announcement> builder)
    {
        builder.Property(a => a.Title).IsRequired().HasMaxLength(150);
        builder.Property(a => a.Body).IsRequired().HasMaxLength(4000);
        builder.HasIndex(a => new { a.BuildingId, a.PublishedAt });

        builder.HasOne(a => a.Building)
            .WithMany(b => b.Announcements)
            .HasForeignKey(a => a.BuildingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.Property(t => t.Token).IsRequired().HasMaxLength(200);
        builder.HasIndex(t => t.Token).IsUnique();

        builder.HasOne(t => t.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
