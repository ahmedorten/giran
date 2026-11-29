using Giran.Application.Common.Interfaces;
using Giran.Domain.Entities;
using Giran.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Giran.Application.Common;

public class BuildingAccessService : IBuildingAccessService
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public BuildingAccessService(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<Building> GetForManagerAsync(Guid buildingId, CancellationToken cancellationToken = default)
    {
        var building = await _db.Buildings.FirstOrDefaultAsync(b => b.Id == buildingId, cancellationToken)
                       ?? throw NotFoundException.For("Building", buildingId);

        var userId = _currentUser.UserId ?? throw new ForbiddenException("Sign in first.");
        if (!_currentUser.IsInRole(Roles.Admin) && building.ManagerId != userId)
        {
            throw new ForbiddenException("Only the building manager can do this.");
        }

        return building;
    }

    public async Task<Building> GetForMemberAsync(Guid buildingId, CancellationToken cancellationToken = default)
    {
        var building = await _db.Buildings.FirstOrDefaultAsync(b => b.Id == buildingId, cancellationToken)
                       ?? throw NotFoundException.For("Building", buildingId);

        var userId = _currentUser.UserId ?? throw new ForbiddenException("Sign in first.");
        if (_currentUser.IsInRole(Roles.Admin) || building.ManagerId == userId)
        {
            return building;
        }

        var isResident = await _db.Residents
            .AnyAsync(r => r.BuildingId == buildingId && r.UserId == userId && r.IsActive, cancellationToken);
        if (!isResident)
        {
            throw new ForbiddenException("You are not a member of this building.");
        }

        return building;
    }

    public async Task<bool> IsManagerAsync(Guid buildingId, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return false;
        }

        if (_currentUser.IsInRole(Roles.Admin))
        {
            return true;
        }

        return await _db.Buildings.AnyAsync(b => b.Id == buildingId && b.ManagerId == userId, cancellationToken);
    }
}
