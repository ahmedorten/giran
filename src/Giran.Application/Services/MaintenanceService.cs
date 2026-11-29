using Giran.Application.Common;
using Giran.Application.Common.Interfaces;
using Giran.Application.Dtos;
using Giran.Domain.Entities;
using Giran.Domain.Enums;
using Giran.Domain.Exceptions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Giran.Application.Services;

public interface IMaintenanceService
{
    Task<IReadOnlyList<MaintenanceRequestDto>> GetAsync(Guid? buildingId, string? status, CancellationToken cancellationToken = default);
    Task<MaintenanceRequestDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<MaintenanceRequestDto> CreateAsync(CreateMaintenanceRequest request, CancellationToken cancellationToken = default);
    Task<MaintenanceRequestDto> UpdateStatusAsync(Guid id, UpdateMaintenanceStatusRequest request, CancellationToken cancellationToken = default);
}

public class MaintenanceService : IMaintenanceService
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IBuildingAccessService _access;
    private readonly IDateTimeProvider _clock;
    private readonly IValidator<CreateMaintenanceRequest> _createValidator;

    public MaintenanceService(
        IApplicationDbContext db,
        ICurrentUserService currentUser,
        IBuildingAccessService access,
        IDateTimeProvider clock,
        IValidator<CreateMaintenanceRequest> createValidator)
    {
        _db = db;
        _currentUser = currentUser;
        _access = access;
        _clock = clock;
        _createValidator = createValidator;
    }

    public async Task<IReadOnlyList<MaintenanceRequestDto>> GetAsync(Guid? buildingId, string? status, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException("Sign in first.");
        var isAdmin = _currentUser.IsInRole(Roles.Admin);

        List<Guid> buildingIds;
        if (buildingId.HasValue)
        {
            await _access.GetForMemberAsync(buildingId.Value, cancellationToken);
            buildingIds = new List<Guid> { buildingId.Value };
        }
        else if (isAdmin)
        {
            buildingIds = await _db.Buildings.AsNoTracking().Select(b => b.Id).ToListAsync(cancellationToken);
        }
        else
        {
            var managed = await _db.Buildings.AsNoTracking().Where(b => b.ManagerId == userId).Select(b => b.Id).ToListAsync(cancellationToken);
            var member = await _db.Residents.AsNoTracking()
                .Where(r => r.UserId == userId && r.IsActive)
                .Select(r => r.BuildingId)
                .ToListAsync(cancellationToken);
            buildingIds = managed.Concat(member).Distinct().ToList();
        }

        if (buildingIds.Count == 0)
        {
            return Array.Empty<MaintenanceRequestDto>();
        }

        var query = _db.MaintenanceRequests.AsNoTracking().Where(m => buildingIds.Contains(m.BuildingId));
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<MaintenanceStatus>(status, true, out var parsed))
        {
            query = query.Where(m => m.Status == parsed);
        }

        var requests = await query.OrderByDescending(m => m.CreatedAt).Take(200).ToListAsync(cancellationToken);
        return await MapAsync(requests, cancellationToken);
    }

    public async Task<MaintenanceRequestDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var request = await _db.MaintenanceRequests.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id, cancellationToken)
                      ?? throw NotFoundException.For("Maintenance request", id);

        await _access.GetForMemberAsync(request.BuildingId, cancellationToken);
        var mapped = await MapAsync(new List<MaintenanceRequest> { request }, cancellationToken);
        return mapped[0];
    }

    public async Task<MaintenanceRequestDto> CreateAsync(CreateMaintenanceRequest request, CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        await _access.GetForMemberAsync(request.BuildingId, cancellationToken);

        var userId = _currentUser.UserId ?? throw new ForbiddenException("Sign in first.");

        if (request.UnitId.HasValue)
        {
            var unitExists = await _db.Units.AnyAsync(u => u.Id == request.UnitId.Value && u.BuildingId == request.BuildingId, cancellationToken);
            if (!unitExists)
            {
                throw NotFoundException.For("Unit", request.UnitId.Value);
            }
        }

        var entity = new MaintenanceRequest
        {
            BuildingId = request.BuildingId,
            UnitId = request.UnitId,
            CreatedByUserId = userId,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Category = Enum.TryParse<MaintenanceCategory>(request.Category, true, out var category) ? category : MaintenanceCategory.Other,
            Priority = Enum.TryParse<MaintenancePriority>(request.Priority, true, out var priority) ? priority : MaintenancePriority.Normal,
            Status = MaintenanceStatus.Open,
            PhotoUrl = request.PhotoUrl
        };

        _db.MaintenanceRequests.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        var mapped = await MapAsync(new List<MaintenanceRequest> { entity }, cancellationToken);
        return mapped[0];
    }

    public async Task<MaintenanceRequestDto> UpdateStatusAsync(Guid id, UpdateMaintenanceStatusRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await _db.MaintenanceRequests.FirstOrDefaultAsync(m => m.Id == id, cancellationToken)
                     ?? throw NotFoundException.For("Maintenance request", id);

        await _access.GetForManagerAsync(entity.BuildingId, cancellationToken);

        if (!Enum.TryParse<MaintenanceStatus>(request.Status, true, out var status))
        {
            throw new BadRequestException("Status must be Open, InProgress, Resolved or Rejected.");
        }

        entity.Status = status;
        entity.ResolutionNote = request.ResolutionNote;
        entity.ResolvedAt = status is MaintenanceStatus.Resolved or MaintenanceStatus.Rejected ? _clock.UtcNow : null;

        await _db.SaveChangesAsync(cancellationToken);

        var mapped = await MapAsync(new List<MaintenanceRequest> { entity }, cancellationToken);
        return mapped[0];
    }

    private async Task<IReadOnlyList<MaintenanceRequestDto>> MapAsync(List<MaintenanceRequest> requests, CancellationToken cancellationToken)
    {
        if (requests.Count == 0)
        {
            return Array.Empty<MaintenanceRequestDto>();
        }

        var buildingIds = requests.Select(r => r.BuildingId).Distinct().ToList();
        var buildings = await _db.Buildings.AsNoTracking().Where(b => buildingIds.Contains(b.Id))
            .ToDictionaryAsync(b => b.Id, b => b.Name, cancellationToken);

        var unitIds = requests.Where(r => r.UnitId != null).Select(r => r.UnitId!.Value).Distinct().ToList();
        var units = await _db.Units.AsNoTracking().Where(u => unitIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.Number, cancellationToken);

        var userIds = requests.Select(r => r.CreatedByUserId).Distinct().ToList();
        var users = await _db.Users.AsNoTracking().Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        return requests.Select(r => new MaintenanceRequestDto(
            r.Id,
            r.BuildingId,
            buildings.TryGetValue(r.BuildingId, out var buildingName) ? buildingName : string.Empty,
            r.UnitId,
            r.UnitId != null && units.TryGetValue(r.UnitId.Value, out var unitNumber) ? unitNumber : null,
            r.Title,
            r.Description,
            r.Category.ToString(),
            r.Priority.ToString(),
            r.Status.ToString(),
            r.PhotoUrl,
            r.ResolutionNote,
            users.TryGetValue(r.CreatedByUserId, out var name) ? name : string.Empty,
            r.CreatedAt,
            r.ResolvedAt)).ToList();
    }
}
