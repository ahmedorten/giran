using Giran.Application.Common.Interfaces;
using Giran.Application.Dtos;
using Giran.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Giran.Application.Services;

public interface IDashboardService
{
    Task<DashboardDto> GetAsync(CancellationToken cancellationToken = default);
}

public class DashboardService : IDashboardService
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IBuildingService _buildings;
    private readonly IFinanceService _finance;
    private readonly IMaintenanceService _maintenance;
    private readonly IDateTimeProvider _clock;

    public DashboardService(
        IApplicationDbContext db,
        ICurrentUserService currentUser,
        IBuildingService buildings,
        IFinanceService finance,
        IMaintenanceService maintenance,
        IDateTimeProvider clock)
    {
        _db = db;
        _currentUser = currentUser;
        _buildings = buildings;
        _finance = finance;
        _maintenance = maintenance;
        _clock = clock;
    }

    public async Task<DashboardDto> GetAsync(CancellationToken cancellationToken = default)
    {
        if (_currentUser.UserId is null)
        {
            throw new ForbiddenException("Sign in first.");
        }

        var buildings = await _buildings.GetMyBuildingsAsync(cancellationToken);
        var requests = await _maintenance.GetAsync(null, null, cancellationToken);
        var myDues = await _finance.GetMyDuesAsync(null, cancellationToken);

        var openRequests = requests.Count(r => r.Status is "Open" or "InProgress");
        var expected = buildings.Sum(b => b.ExpectedThisMonth);
        var collected = buildings.Sum(b => b.CollectedThisMonth);
        var spent = buildings.Sum(b => b.SpentThisMonth);
        var unitsCount = buildings.Sum(b => b.UnitsCount);
        var residentsCount = buildings.Sum(b => b.ResidentsCount);
        var collectionRate = expected <= 0 ? 0 : Math.Round((double)(collected / expected) * 100, 1);

        var outstanding = myDues
            .Where(d => d.Status is "Pending" or "PartiallyPaid" or "Overdue")
            .Sum(d => Math.Max(0m, d.Amount - d.PaidAmount));

        var buildingIds = buildings.Select(b => b.Id).ToList();
        var trend = new List<MonthlyPointDto>();
        for (var i = 5; i >= 0; i--)
        {
            var month = _clock.UtcNow.AddMonths(-i);
            var start = new DateTime(month.Year, month.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var end = start.AddMonths(1);

            var paid = await _db.Payments.AsNoTracking()
                .Where(p => buildingIds.Contains(p.BuildingId) && p.PaidAt >= start && p.PaidAt < end)
                .SumAsync(p => p.Amount, cancellationToken);
            var spentMonth = await _db.Expenses.AsNoTracking()
                .Where(e => buildingIds.Contains(e.BuildingId) && e.SpentAt >= start && e.SpentAt < end)
                .SumAsync(e => e.Amount, cancellationToken);

            trend.Add(new MonthlyPointDto($"{start.Year:D4}-{start.Month:D2}", paid, spentMonth));
        }

        return new DashboardDto(
            buildings.Count,
            unitsCount,
            residentsCount,
            expected,
            collected,
            spent,
            collected - spent,
            outstanding,
            openRequests,
            collectionRate,
            buildings,
            requests.OrderByDescending(r => r.CreatedAt).Take(5).ToList(),
            trend);
    }
}
