using Giran.Application.Common;
using Giran.Application.Dtos;
using Giran.Application.Services;
using Giran.Application.Validators;
using Giran.Domain.Entities;
using Giran.Domain.Exceptions;
using Giran.Infrastructure.Persistence;
using Xunit;

namespace Giran.UnitTests;

public class MaintenanceServiceTests
{
    private static MaintenanceService CreateService(AppDbContext db, FakeCurrentUser user) =>
        new(db,
            user,
            new BuildingAccessService(db, user),
            new FakeClock(),
            new CreateMaintenanceRequestValidator());

    [Fact]
    public async Task Resident_CanCreateRequest_ButNotChangeStatus()
    {
        await using var db = TestDb.Create(nameof(Resident_CanCreateRequest_ButNotChangeStatus));
        var (building, units, _, resident) = await TestDb.SeedBuildingAsync(db);
        var user = new FakeCurrentUser { UserId = resident.Id, Email = resident.Email };
        var service = CreateService(db, user);

        var created = await service.CreateAsync(new CreateMaintenanceRequest(
            building.Id, units[0].Id, "Water leak in the bathroom", "Water is dripping from the ceiling above the bathroom.",
            "Plumbing", "High", null));

        Assert.Equal("Open", created.Status);
        Assert.Equal("High", created.Priority);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            service.UpdateStatusAsync(created.Id, new UpdateMaintenanceStatusRequest("Resolved", "done")));
    }

    [Fact]
    public async Task Manager_CanResolveRequest()
    {
        await using var db = TestDb.Create(nameof(Manager_CanResolveRequest));
        var (building, units, manager, _) = await TestDb.SeedBuildingAsync(db);
        var residentUser = new FakeCurrentUser { UserId = Guid.NewGuid(), Email = "r@test.app" };
        db.Residents.Add(new Resident
        {
            BuildingId = building.Id,
            UnitId = units[1].Id,
            UserId = residentUser.UserId,
            FullName = "R",
            Email = "r@test.app"
        });
        await db.SaveChangesAsync();

        var created = await CreateService(db, residentUser).CreateAsync(new CreateMaintenanceRequest(
            building.Id, units[1].Id, "Broken lift button", "The lift button on floor 2 is not working at all.",
            "Elevator", "Urgent", null));

        var managerUser = new FakeCurrentUser { UserId = manager.Id, Email = manager.Email };
        var resolved = await CreateService(db, managerUser)
            .UpdateStatusAsync(created.Id, new UpdateMaintenanceStatusRequest("Resolved", "Button replaced"));

        Assert.Equal("Resolved", resolved.Status);
        Assert.NotNull(resolved.ResolvedAt);
    }
}
