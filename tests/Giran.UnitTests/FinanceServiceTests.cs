using Giran.Application.Common;
using Giran.Application.Dtos;
using Giran.Application.Services;
using Giran.Application.Validators;
using Giran.Domain.Exceptions;
using Giran.Infrastructure.Persistence;
using Xunit;

namespace Giran.UnitTests;

public class FinanceServiceTests
{
    private static FinanceService CreateService(AppDbContext db, FakeCurrentUser user, FakeClock clock) =>
        new(db,
            user,
            new BuildingAccessService(db, user),
            clock,
            new GenerateDuesRequestValidator(),
            new RecordPaymentRequestValidator(),
            new CreateExpenseRequestValidator());

    [Fact]
    public async Task GenerateDues_CreatesOneDuePerUnit_AndIsIdempotent()
    {
        await using var db = TestDb.Create(nameof(GenerateDues_CreatesOneDuePerUnit_AndIsIdempotent));
        var (building, units, manager, _) = await TestDb.SeedBuildingAsync(db);
        var user = new FakeCurrentUser { UserId = manager.Id, Email = manager.Email };
        var service = CreateService(db, user, new FakeClock());

        var created = await service.GenerateDuesAsync(building.Id, new GenerateDuesRequest("2026-11", null, null));
        Assert.Equal(units.Count, created);

        var again = await service.GenerateDuesAsync(building.Id, new GenerateDuesRequest("2026-11", null, null));
        Assert.Equal(0, again);

        var dues = await service.GetDuesAsync(building.Id, "2026-11", null);
        Assert.Equal(units.Count, dues.Count);
        Assert.All(dues, d => Assert.Equal(300m, d.Amount));
        Assert.All(dues, d => Assert.Equal("Pending", d.Status));
    }

    [Fact]
    public async Task RecordPayment_MarksDuePartiallyPaidThenPaid()
    {
        await using var db = TestDb.Create(nameof(RecordPayment_MarksDuePartiallyPaidThenPaid));
        var (building, _, manager, _) = await TestDb.SeedBuildingAsync(db);
        var user = new FakeCurrentUser { UserId = manager.Id, Email = manager.Email };
        var service = CreateService(db, user, new FakeClock());

        await service.GenerateDuesAsync(building.Id, new GenerateDuesRequest("2026-11", null, null));
        var due = (await service.GetDuesAsync(building.Id, "2026-11", null)).First();

        await service.RecordPaymentAsync(building.Id, new RecordPaymentRequest(due.Id, 100m, "Cash", "R-1", null, null));
        var partial = (await service.GetDuesAsync(building.Id, "2026-11", null)).First(d => d.Id == due.Id);
        Assert.Equal("PartiallyPaid", partial.Status);
        Assert.Equal(100m, partial.PaidAmount);

        await service.RecordPaymentAsync(building.Id, new RecordPaymentRequest(due.Id, 200m, "InstaPay", "R-2", null, null));
        var paid = (await service.GetDuesAsync(building.Id, "2026-11", null)).First(d => d.Id == due.Id);
        Assert.Equal("Paid", paid.Status);
        Assert.Equal(300m, paid.PaidAmount);
        Assert.NotNull(paid.PaidAt);
    }

    [Fact]
    public async Task Statement_ReportsCollectedSpentAndBalance()
    {
        await using var db = TestDb.Create(nameof(Statement_ReportsCollectedSpentAndBalance));
        var (building, units, manager, _) = await TestDb.SeedBuildingAsync(db);
        var user = new FakeCurrentUser { UserId = manager.Id, Email = manager.Email };
        var service = CreateService(db, user, new FakeClock());

        await service.GenerateDuesAsync(building.Id, new GenerateDuesRequest("2026-11", null, null));
        var dues = await service.GetDuesAsync(building.Id, "2026-11", null);
        await service.RecordPaymentAsync(building.Id, new RecordPaymentRequest(dues[0].Id, 300m, "Cash", null, null, null));

        await service.CreateExpenseAsync(building.Id, new CreateExpenseRequest("Cleaning", "Cleaning service", null, 120m,
            new DateTime(2026, 11, 10, 0, 0, 0, DateTimeKind.Utc), "Cleaner", null));

        var statement = await service.GetStatementAsync(building.Id, "2026-11");

        Assert.Equal(600m, statement.Expected);
        Assert.Equal(300m, statement.Collected);
        Assert.Equal(120m, statement.Spent);
        Assert.Equal(180m, statement.Balance);
        Assert.Equal(1, statement.PaidUnits);
        Assert.Equal(units.Count, statement.TotalUnits);
        Assert.Single(statement.ExpensesByCategory);
        Assert.Single(statement.UnpaidDues);
    }

    [Fact]
    public async Task Resident_CannotGenerateDues()
    {
        await using var db = TestDb.Create(nameof(Resident_CannotGenerateDues));
        var (building, _, _, resident) = await TestDb.SeedBuildingAsync(db);
        var user = new FakeCurrentUser { UserId = resident.Id, Email = resident.Email };
        var service = CreateService(db, user, new FakeClock());

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            service.GenerateDuesAsync(building.Id, new GenerateDuesRequest("2026-11", null, null)));
    }
}
