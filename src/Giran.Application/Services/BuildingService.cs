using Giran.Application.Common;
using Giran.Application.Common.Interfaces;
using Giran.Application.Dtos;
using Giran.Domain.Entities;
using Giran.Domain.Enums;
using Giran.Domain.Exceptions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Giran.Application.Services;

public interface IBuildingService
{
    Task<IReadOnlyList<BuildingSummaryDto>> GetMyBuildingsAsync(CancellationToken cancellationToken = default);
    Task<BuildingDetailDto> GetBuildingAsync(Guid id, CancellationToken cancellationToken = default);
    Task<BuildingSummaryDto> CreateAsync(CreateBuildingRequest request, CancellationToken cancellationToken = default);
    Task<BuildingDetailDto> UpdateAsync(Guid id, UpdateBuildingRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<string> RegenerateJoinCodeAsync(Guid id, CancellationToken cancellationToken = default);
    Task<BuildingDetailDto> JoinAsync(JoinBuildingRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UnitDto>> GetUnitsAsync(Guid buildingId, CancellationToken cancellationToken = default);
    Task<UnitDto> CreateUnitAsync(Guid buildingId, CreateUnitRequest request, CancellationToken cancellationToken = default);
    Task<UnitDto> UpdateUnitAsync(Guid buildingId, Guid unitId, UpdateUnitRequest request, CancellationToken cancellationToken = default);
    Task DeleteUnitAsync(Guid buildingId, Guid unitId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ResidentDto>> GetResidentsAsync(Guid buildingId, CancellationToken cancellationToken = default);
    Task<ResidentDto> AddResidentAsync(Guid buildingId, AddResidentRequest request, CancellationToken cancellationToken = default);
    Task RemoveResidentAsync(Guid buildingId, Guid residentId, CancellationToken cancellationToken = default);
}

public class BuildingService : IBuildingService
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IBuildingAccessService _access;
    private readonly IDateTimeProvider _clock;
    private readonly IValidator<CreateBuildingRequest> _createValidator;
    private readonly IValidator<UpdateBuildingRequest> _updateValidator;
    private readonly IValidator<CreateUnitRequest> _unitValidator;
    private readonly IValidator<AddResidentRequest> _residentValidator;
    private readonly IValidator<JoinBuildingRequest> _joinValidator;

    public BuildingService(
        IApplicationDbContext db,
        ICurrentUserService currentUser,
        IBuildingAccessService access,
        IDateTimeProvider clock,
        IValidator<CreateBuildingRequest> createValidator,
        IValidator<UpdateBuildingRequest> updateValidator,
        IValidator<CreateUnitRequest> unitValidator,
        IValidator<AddResidentRequest> residentValidator,
        IValidator<JoinBuildingRequest> joinValidator)
    {
        _db = db;
        _currentUser = currentUser;
        _access = access;
        _clock = clock;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _unitValidator = unitValidator;
        _residentValidator = residentValidator;
        _joinValidator = joinValidator;
    }

    public async Task<IReadOnlyList<BuildingSummaryDto>> GetMyBuildingsAsync(CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException("Sign in first.");
        var isAdmin = _currentUser.IsInRole(Roles.Admin);

        var query = _db.Buildings.AsNoTracking().Include(b => b.Manager).AsQueryable();
        if (!isAdmin)
        {
            query = query.Where(b => b.ManagerId == userId || b.Residents.Any(r => r.UserId == userId && r.IsActive));
        }

        var buildings = await query.OrderBy(b => b.Name).ToListAsync(cancellationToken);
        if (buildings.Count == 0)
        {
            return Array.Empty<BuildingSummaryDto>();
        }

        var ids = buildings.Select(b => b.Id).ToList();
        var period = PeriodOf(_clock.UtcNow);
        var monthStart = new DateTime(_clock.UtcNow.Year, _clock.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var monthEnd = monthStart.AddMonths(1);

        var dues = await _db.Dues.AsNoTracking()
            .Where(d => ids.Contains(d.BuildingId) && d.Period == period)
            .Select(d => new { d.BuildingId, d.Amount })
            .ToListAsync(cancellationToken);

        var payments = await _db.Payments.AsNoTracking()
            .Where(p => ids.Contains(p.BuildingId) && p.PaidAt >= monthStart && p.PaidAt < monthEnd)
            .Select(p => new { p.BuildingId, p.Amount })
            .ToListAsync(cancellationToken);

        var expenses = await _db.Expenses.AsNoTracking()
            .Where(e => ids.Contains(e.BuildingId) && e.SpentAt >= monthStart && e.SpentAt < monthEnd)
            .Select(e => new { e.BuildingId, e.Amount })
            .ToListAsync(cancellationToken);

        var unitCounts = await _db.Units.AsNoTracking()
            .Where(u => ids.Contains(u.BuildingId))
            .GroupBy(u => u.BuildingId)
            .Select(g => new { BuildingId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var residentCounts = await _db.Residents.AsNoTracking()
            .Where(r => ids.Contains(r.BuildingId) && r.IsActive)
            .GroupBy(r => r.BuildingId)
            .Select(g => new { BuildingId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var openRequests = await _db.MaintenanceRequests.AsNoTracking()
            .Where(m => ids.Contains(m.BuildingId) && (m.Status == MaintenanceStatus.Open || m.Status == MaintenanceStatus.InProgress))
            .GroupBy(m => m.BuildingId)
            .Select(g => new { BuildingId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return buildings.Select(b => new BuildingSummaryDto(
            b.Id,
            b.Name,
            b.Address,
            b.City,
            b.JoinCode,
            b.MonthlyFee,
            unitCounts.FirstOrDefault(x => x.BuildingId == b.Id)?.Count ?? 0,
            residentCounts.FirstOrDefault(x => x.BuildingId == b.Id)?.Count ?? 0,
            dues.Where(d => d.BuildingId == b.Id).Sum(d => d.Amount),
            payments.Where(p => p.BuildingId == b.Id).Sum(p => p.Amount),
            expenses.Where(e => e.BuildingId == b.Id).Sum(e => e.Amount),
            openRequests.FirstOrDefault(x => x.BuildingId == b.Id)?.Count ?? 0,
            b.ManagerId == userId)).ToList();
    }

    public async Task<BuildingDetailDto> GetBuildingAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var building = await _access.GetForMemberAsync(id, cancellationToken);
        var isManager = await _access.IsManagerAsync(id, cancellationToken);

        var unitsCount = await _db.Units.CountAsync(u => u.BuildingId == id, cancellationToken);
        var residentsCount = await _db.Residents.CountAsync(r => r.BuildingId == id && r.IsActive, cancellationToken);
        var openRequests = await _db.MaintenanceRequests.CountAsync(
            m => m.BuildingId == id && (m.Status == MaintenanceStatus.Open || m.Status == MaintenanceStatus.InProgress), cancellationToken);
        var managerName = await _db.Users.Where(u => u.Id == building.ManagerId).Select(u => u.FullName).FirstOrDefaultAsync(cancellationToken);

        return new BuildingDetailDto(
            building.Id,
            building.Name,
            building.Address,
            building.City,
            building.JoinCode,
            building.Notes,
            building.MonthlyFee,
            managerName ?? string.Empty,
            building.CreatedAt,
            unitsCount,
            residentsCount,
            openRequests,
            isManager);
    }

    public async Task<BuildingSummaryDto> CreateAsync(CreateBuildingRequest request, CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var userId = _currentUser.UserId ?? throw new ForbiddenException("Sign in first.");

        var building = new Building
        {
            Name = request.Name.Trim(),
            Address = request.Address.Trim(),
            City = string.IsNullOrWhiteSpace(request.City) ? "Cairo" : request.City.Trim(),
            MonthlyFee = request.MonthlyFee,
            Notes = request.Notes,
            ManagerId = userId,
            JoinCode = await UniqueJoinCodeAsync(cancellationToken)
        };

        _db.Buildings.Add(building);

        // A manager is also a member of the building they manage.
        if (!_currentUser.IsInRole(Roles.Manager) && !_currentUser.IsInRole(Roles.Admin))
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
            if (user is not null)
            {
                // role upgrade handled by the identity layer; nothing to do here
            }
        }

        await _db.SaveChangesAsync(cancellationToken);

        return new BuildingSummaryDto(building.Id, building.Name, building.Address, building.City, building.JoinCode,
            building.MonthlyFee, 0, 0, 0m, 0m, 0m, 0, true);
    }

    public async Task<BuildingDetailDto> UpdateAsync(Guid id, UpdateBuildingRequest request, CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var building = await _access.GetForManagerAsync(id, cancellationToken);
        building.Name = request.Name.Trim();
        building.Address = request.Address.Trim();
        building.City = string.IsNullOrWhiteSpace(request.City) ? building.City : request.City.Trim();
        building.MonthlyFee = request.MonthlyFee;
        building.Notes = request.Notes;

        await _db.SaveChangesAsync(cancellationToken);
        return await GetBuildingAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var building = await _access.GetForManagerAsync(id, cancellationToken);
        _db.Buildings.Remove(building);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<string> RegenerateJoinCodeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var building = await _access.GetForManagerAsync(id, cancellationToken);
        building.JoinCode = await UniqueJoinCodeAsync(cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        return building.JoinCode;
    }

    public async Task<BuildingDetailDto> JoinAsync(JoinBuildingRequest request, CancellationToken cancellationToken = default)
    {
        await _joinValidator.ValidateAndThrowAsync(request, cancellationToken);

        var userId = _currentUser.UserId ?? throw new ForbiddenException("Sign in first.");
        var code = request.JoinCode.Trim().ToUpperInvariant();

        var building = await _db.Buildings.FirstOrDefaultAsync(b => b.JoinCode == code, cancellationToken)
                       ?? throw new NotFoundException("No building matches this join code.");

        var unitNumber = request.UnitNumber.Trim().ToLowerInvariant();
        var unit = await _db.Units.FirstOrDefaultAsync(u => u.BuildingId == building.Id && u.Number.ToLower() == unitNumber, cancellationToken)
                   ?? throw new NotFoundException("This unit does not exist in the building.");

        var email = _currentUser.Email?.ToLowerInvariant() ?? string.Empty;

        var existing = await _db.Residents
            .FirstOrDefaultAsync(r => r.BuildingId == building.Id && (r.UserId == userId || r.Email.ToLower() == email), cancellationToken);

        if (existing is not null)
        {
            if (existing.UserId == userId)
            {
                throw new ConflictException("You already joined this building.");
            }

            existing.UserId = userId;
            existing.UnitId = unit.Id;
            existing.IsActive = true;
            existing.JoinedAt = _clock.UtcNow;
        }
        else
        {
            _db.Residents.Add(new Resident
            {
                BuildingId = building.Id,
                UnitId = unit.Id,
                UserId = userId,
                FullName = request.FullName.Trim(),
                Email = email,
                Phone = request.Phone,
                IsOwner = request.IsOwner,
                JoinedAt = _clock.UtcNow
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
        return await GetBuildingAsync(building.Id, cancellationToken);
    }

    public async Task<IReadOnlyList<UnitDto>> GetUnitsAsync(Guid buildingId, CancellationToken cancellationToken = default)
    {
        await _access.GetForMemberAsync(buildingId, cancellationToken);

        var building = await _db.Buildings.AsNoTracking().FirstAsync(b => b.Id == buildingId, cancellationToken);
        var units = await _db.Units.AsNoTracking()
            .Where(u => u.BuildingId == buildingId)
            .OrderBy(u => u.Floor).ThenBy(u => u.Number)
            .Select(u => new { u.Id, u.Number, u.Floor, u.Rooms, u.MonthlyFeeOverride, u.Notes, Residents = u.Residents.Count })
            .ToListAsync(cancellationToken);

        return units.Select(u => new UnitDto(u.Id, u.Number, u.Floor, u.Rooms,
            u.MonthlyFeeOverride ?? building.MonthlyFee, u.Notes, u.Residents)).ToList();
    }

    public async Task<UnitDto> CreateUnitAsync(Guid buildingId, CreateUnitRequest request, CancellationToken cancellationToken = default)
    {
        await _unitValidator.ValidateAndThrowAsync(request, cancellationToken);

        var building = await _access.GetForManagerAsync(buildingId, cancellationToken);
        var exists = await _db.Units.AnyAsync(u => u.BuildingId == buildingId && u.Number.ToLower() == request.Number.Trim().ToLower(), cancellationToken);
        if (exists)
        {
            throw new ConflictException($"Unit '{request.Number}' already exists in this building.");
        }

        var unit = new Unit
        {
            BuildingId = buildingId,
            Number = request.Number.Trim(),
            Floor = request.Floor,
            Rooms = request.Rooms,
            MonthlyFeeOverride = request.MonthlyFeeOverride,
            Notes = request.Notes
        };

        _db.Units.Add(unit);
        await _db.SaveChangesAsync(cancellationToken);

        return new UnitDto(unit.Id, unit.Number, unit.Floor, unit.Rooms,
            unit.MonthlyFeeOverride ?? building.MonthlyFee, unit.Notes, 0);
    }

    public async Task<UnitDto> UpdateUnitAsync(Guid buildingId, Guid unitId, UpdateUnitRequest request, CancellationToken cancellationToken = default)
    {
        await _unitValidator.ValidateAndThrowAsync(new CreateUnitRequest(request.Number, request.Floor, request.Rooms, request.MonthlyFeeOverride, request.Notes), cancellationToken);

        var building = await _access.GetForManagerAsync(buildingId, cancellationToken);
        var unit = await _db.Units.FirstOrDefaultAsync(u => u.Id == unitId && u.BuildingId == buildingId, cancellationToken)
                   ?? throw NotFoundException.For("Unit", unitId);

        unit.Number = request.Number.Trim();
        unit.Floor = request.Floor;
        unit.Rooms = request.Rooms;
        unit.MonthlyFeeOverride = request.MonthlyFeeOverride;
        unit.Notes = request.Notes;

        await _db.SaveChangesAsync(cancellationToken);

        var residentsCount = await _db.Residents.CountAsync(r => r.UnitId == unitId, cancellationToken);
        return new UnitDto(unit.Id, unit.Number, unit.Floor, unit.Rooms,
            unit.MonthlyFeeOverride ?? building.MonthlyFee, unit.Notes, residentsCount);
    }

    public async Task DeleteUnitAsync(Guid buildingId, Guid unitId, CancellationToken cancellationToken = default)
    {
        await _access.GetForManagerAsync(buildingId, cancellationToken);
        var unit = await _db.Units.FirstOrDefaultAsync(u => u.Id == unitId && u.BuildingId == buildingId, cancellationToken)
                   ?? throw NotFoundException.For("Unit", unitId);

        _db.Units.Remove(unit);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ResidentDto>> GetResidentsAsync(Guid buildingId, CancellationToken cancellationToken = default)
    {
        await _access.GetForManagerAsync(buildingId, cancellationToken);

        var residents = await _db.Residents.AsNoTracking()
            .Where(r => r.BuildingId == buildingId)
            .OrderBy(r => r.Unit!.Floor).ThenBy(r => r.Unit!.Number)
            .Select(r => new
            {
                r.Id,
                r.FullName,
                r.Email,
                r.Phone,
                r.UnitId,
                UnitNumber = r.Unit != null ? r.Unit.Number : string.Empty,
                r.IsOwner,
                r.IsActive,
                HasAccount = r.UserId != null,
                r.JoinedAt
            })
            .ToListAsync(cancellationToken);

        return residents.Select(r => new ResidentDto(r.Id, r.FullName, r.Email, r.Phone, r.UnitId, r.UnitNumber,
            r.IsOwner, r.IsActive, r.HasAccount, r.JoinedAt)).ToList();
    }

    public async Task<ResidentDto> AddResidentAsync(Guid buildingId, AddResidentRequest request, CancellationToken cancellationToken = default)
    {
        await _residentValidator.ValidateAndThrowAsync(request, cancellationToken);
        await _access.GetForManagerAsync(buildingId, cancellationToken);

        var unit = await _db.Units.FirstOrDefaultAsync(u => u.Id == request.UnitId && u.BuildingId == buildingId, cancellationToken)
                   ?? throw NotFoundException.For("Unit", request.UnitId);

        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email != null && u.Email.ToLower() == email, cancellationToken);

        var exists = await _db.Residents.AnyAsync(r => r.BuildingId == buildingId && r.Email.ToLower() == email, cancellationToken);
        if (exists)
        {
            throw new ConflictException("A resident with this email already exists in the building.");
        }

        var resident = new Resident
        {
            BuildingId = buildingId,
            UnitId = unit.Id,
            UserId = user?.Id,
            FullName = request.FullName.Trim(),
            Email = email,
            Phone = request.Phone,
            IsOwner = request.IsOwner,
            JoinedAt = _clock.UtcNow
        };

        _db.Residents.Add(resident);
        await _db.SaveChangesAsync(cancellationToken);

        return new ResidentDto(resident.Id, resident.FullName, resident.Email, resident.Phone, unit.Id, unit.Number,
            resident.IsOwner, resident.IsActive, resident.UserId is not null, resident.JoinedAt);
    }

    public async Task RemoveResidentAsync(Guid buildingId, Guid residentId, CancellationToken cancellationToken = default)
    {
        await _access.GetForManagerAsync(buildingId, cancellationToken);
        var resident = await _db.Residents.FirstOrDefaultAsync(r => r.Id == residentId && r.BuildingId == buildingId, cancellationToken)
                       ?? throw NotFoundException.For("Resident", residentId);

        _db.Residents.Remove(resident);
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task<string> UniqueJoinCodeAsync(CancellationToken cancellationToken)
    {
        const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        for (var attempt = 0; attempt < 10; attempt++)
        {
            var code = new string(Enumerable.Range(0, 6).Select(_ => alphabet[Random.Shared.Next(alphabet.Length)]).ToArray());
            if (!await _db.Buildings.AnyAsync(b => b.JoinCode == code, cancellationToken))
            {
                return code;
            }
        }

        return Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
    }

    private static string PeriodOf(DateTime utcNow) => $"{utcNow.Year:D4}-{utcNow.Month:D2}";
}
