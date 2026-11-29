using Giran.Application.Common.Interfaces;
using Giran.Domain.Entities;
using Giran.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Giran.UnitTests;

public class FakeCurrentUser : ICurrentUserService
{
    public Guid? UserId { get; set; }
    public string? Email { get; set; }
    public bool IsAuthenticated => UserId.HasValue;
    public HashSet<string> Roles { get; } = new();

    public bool IsInRole(string role) => Roles.Contains(role);
}

public class FakeClock : IDateTimeProvider
{
    public DateTime UtcNow { get; set; } = new DateTime(2026, 11, 15, 9, 0, 0, DateTimeKind.Utc);
}

public static class TestDb
{
    public static AppDbContext Create(string databaseName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        return new AppDbContext(options);
    }

    public static async Task<(Building Building, List<Unit> Units, AppUser Manager, AppUser Resident)> SeedBuildingAsync(AppDbContext db)
    {
        var manager = new AppUser { Id = Guid.NewGuid(), UserName = "manager@test.app", Email = "manager@test.app", FullName = "Manager" };
        var resident = new AppUser { Id = Guid.NewGuid(), UserName = "resident@test.app", Email = "resident@test.app", FullName = "Resident" };
        db.Users.AddRange(manager, resident);

        var building = new Building
        {
            Name = "Test Building",
            Address = "1 Test Street",
            City = "Cairo",
            JoinCode = "TEST01",
            MonthlyFee = 300m,
            ManagerId = manager.Id
        };
        db.Buildings.Add(building);

        var units = new List<Unit>
        {
            new() { BuildingId = building.Id, Number = "1", Floor = 0, Rooms = 2 },
            new() { BuildingId = building.Id, Number = "2", Floor = 1, Rooms = 3 }
        };
        db.Units.AddRange(units);

        db.Residents.Add(new Resident
        {
            BuildingId = building.Id,
            UnitId = units[0].Id,
            UserId = resident.Id,
            FullName = "Resident",
            Email = "resident@test.app"
        });

        await db.SaveChangesAsync();
        return (building, units, manager, resident);
    }
}
