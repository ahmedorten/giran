namespace Giran.Application.Dtos;

public record BuildingSummaryDto(
    Guid Id,
    string Name,
    string Address,
    string City,
    string JoinCode,
    decimal MonthlyFee,
    int UnitsCount,
    int ResidentsCount,
    decimal ExpectedThisMonth,
    decimal CollectedThisMonth,
    decimal SpentThisMonth,
    int OpenRequests,
    bool IsManager);

public record BuildingDetailDto(
    Guid Id,
    string Name,
    string Address,
    string City,
    string JoinCode,
    string? Notes,
    decimal MonthlyFee,
    string ManagerName,
    DateTime CreatedAt,
    int UnitsCount,
    int ResidentsCount,
    int OpenRequests,
    bool IsManager);

public record CreateBuildingRequest(string Name, string Address, string City, decimal MonthlyFee, string? Notes);

public record UpdateBuildingRequest(string Name, string Address, string City, decimal MonthlyFee, string? Notes);

public record JoinBuildingRequest(string JoinCode, string UnitNumber, string FullName, string? Phone, bool IsOwner);

public record UnitDto(Guid Id, string Number, int Floor, int? Rooms, decimal MonthlyFee, string? Notes, int ResidentsCount);

public record CreateUnitRequest(string Number, int Floor, int? Rooms, decimal? MonthlyFeeOverride, string? Notes);

public record UpdateUnitRequest(string Number, int Floor, int? Rooms, decimal? MonthlyFeeOverride, string? Notes);

public record ResidentDto(
    Guid Id,
    string FullName,
    string Email,
    string? Phone,
    Guid UnitId,
    string UnitNumber,
    bool IsOwner,
    bool IsActive,
    bool HasAccount,
    DateTime JoinedAt);

public record AddResidentRequest(string FullName, string Email, string? Phone, Guid UnitId, bool IsOwner);
