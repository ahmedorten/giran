using Giran.Domain.Entities;

namespace Giran.Application.Common.Interfaces;

/// <summary>Central place for the "who may touch this building" rules.</summary>
public interface IBuildingAccessService
{
    Task<Building> GetForManagerAsync(Guid buildingId, CancellationToken cancellationToken = default);
    Task<Building> GetForMemberAsync(Guid buildingId, CancellationToken cancellationToken = default);
    Task<bool> IsManagerAsync(Guid buildingId, CancellationToken cancellationToken = default);
}
