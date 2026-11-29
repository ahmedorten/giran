namespace Giran.Application.Dtos;

public record MonthlyPointDto(string Period, decimal Collected, decimal Spent);

public record DashboardDto(
    int BuildingsCount,
    int UnitsCount,
    int ResidentsCount,
    decimal ExpectedThisMonth,
    decimal CollectedThisMonth,
    decimal SpentThisMonth,
    decimal BalanceThisMonth,
    decimal MyOutstanding,
    int OpenRequests,
    double CollectionRate,
    IReadOnlyList<BuildingSummaryDto> Buildings,
    IReadOnlyList<MaintenanceRequestDto> RecentRequests,
    IReadOnlyList<MonthlyPointDto> MonthlyTrend);
