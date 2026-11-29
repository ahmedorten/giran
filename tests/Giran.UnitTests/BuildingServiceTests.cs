using Giran.Application.Common;
using Giran.Application.Dtos;
using Giran.Application.Services;
using Giran.Application.Validators;
using Giran.Domain.Exceptions;
using Giran.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Giran.UnitTests;

public class BuildingServiceTests
{
    private static BuildingService CreateService(AppDbContext db, FakeCurrentUser user) =>
        new(db,
            user,
            new BuildingAccessService(db, user),
            new FakeClock(),
            new CreateBuildingRequestValidator(),
            new UpdateBuildingRequestValidator(),
            new CreateUnitRequestValidator(),
            new AddResidentRequestValidator(),
            new JoinBuildingRequestValidator());

    [Fact]
    public async Task Join_WithCodeAndUnit_LinksResidentToBuilding()
    {
        await using var db = TestDb.Create(nameof(Join_WithCodeAndUnit_LinksResidentToBuilding));
        var (building, units, _, _) = await TestDb.SeedBuildingAsync(db);
        var newcomerId = Guid.NewGuid();
        var user = new FakeCurrentUser { UserId = newcomerId, Email = "new@test.app" };
        var service = CreateService(db, user);

        var detail = await service.JoinAsync(new JoinBuildingRequest("TEST01", "2", "New Neighbour", "0100", true));

        Assert.Equal(building.Id, detail.Id);
        Assert.False(detail.IsManager);
        Assert.Equal(2, await db.Residents.CountAsync(r => r.BuildingId == building.Id));
        Assert.Equal(units[1].Id, (await db.Residents.FirstAsync(r => r.UserId == newcomerId)).UnitId);
    }

    [Fact]
    public async Task CreateUnit_RejectsDuplicateNumber()
    {
        await using var db = TestDb.Create(nameof(CreateUnit_RejectsDuplicateNumber));
        var (building, _, manager, _) = await TestDb.SeedBuildingAsync(db);
        var user = new FakeCurrentUser { UserId = manager.Id, Email = manager.Email };
        var service = CreateService(db, user);

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateUnitAsync(building.Id, new CreateUnitRequest("1", 0, 2, null, null)));
    }

    [Fact]
    public async Task Resident_CannotAddUnits()
    {
        await using var db = TestDb.Create(nameof(Resident_CannotAddUnits));
        var (building, _, _, resident) = await TestDb.SeedBuildingAsync(db);
        var user = new FakeCurrentUser { UserId = resident.Id, Email = resident.Email };
        var service = CreateService(db, user);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            service.CreateUnitAsync(building.Id, new CreateUnitRequest("9", 3, 2, null, null)));
    }
}
