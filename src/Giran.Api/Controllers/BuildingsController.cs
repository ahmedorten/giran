using Giran.Application.Dtos;
using Giran.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Giran.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/buildings")]
public class BuildingsController : ControllerBase
{
    private readonly IBuildingService _buildings;

    public BuildingsController(IBuildingService buildings)
    {
        _buildings = buildings;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BuildingSummaryDto>>> GetMine(CancellationToken cancellationToken) =>
        Ok(await _buildings.GetMyBuildingsAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BuildingDetailDto>> Get(Guid id, CancellationToken cancellationToken) =>
        Ok(await _buildings.GetBuildingAsync(id, cancellationToken));

    [HttpPost]
    [Authorize(Policy = "ManagerOnly")]
    public async Task<ActionResult<BuildingSummaryDto>> Create(CreateBuildingRequest request, CancellationToken cancellationToken) =>
        Ok(await _buildings.CreateAsync(request, cancellationToken));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<BuildingDetailDto>> Update(Guid id, UpdateBuildingRequest request, CancellationToken cancellationToken) =>
        Ok(await _buildings.UpdateAsync(id, request, cancellationToken));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _buildings.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/join-code")]
    public async Task<ActionResult<object>> RegenerateJoinCode(Guid id, CancellationToken cancellationToken) =>
        Ok(new { joinCode = await _buildings.RegenerateJoinCodeAsync(id, cancellationToken) });

    [HttpPost("join")]
    public async Task<ActionResult<BuildingDetailDto>> Join(JoinBuildingRequest request, CancellationToken cancellationToken) =>
        Ok(await _buildings.JoinAsync(request, cancellationToken));

    [HttpGet("{id:guid}/units")]
    public async Task<ActionResult<IReadOnlyList<UnitDto>>> GetUnits(Guid id, CancellationToken cancellationToken) =>
        Ok(await _buildings.GetUnitsAsync(id, cancellationToken));

    [HttpPost("{id:guid}/units")]
    public async Task<ActionResult<UnitDto>> CreateUnit(Guid id, CreateUnitRequest request, CancellationToken cancellationToken) =>
        Ok(await _buildings.CreateUnitAsync(id, request, cancellationToken));

    [HttpPut("{id:guid}/units/{unitId:guid}")]
    public async Task<ActionResult<UnitDto>> UpdateUnit(Guid id, Guid unitId, UpdateUnitRequest request, CancellationToken cancellationToken) =>
        Ok(await _buildings.UpdateUnitAsync(id, unitId, request, cancellationToken));

    [HttpDelete("{id:guid}/units/{unitId:guid}")]
    public async Task<IActionResult> DeleteUnit(Guid id, Guid unitId, CancellationToken cancellationToken)
    {
        await _buildings.DeleteUnitAsync(id, unitId, cancellationToken);
        return NoContent();
    }

    [HttpGet("{id:guid}/residents")]
    public async Task<ActionResult<IReadOnlyList<ResidentDto>>> GetResidents(Guid id, CancellationToken cancellationToken) =>
        Ok(await _buildings.GetResidentsAsync(id, cancellationToken));

    [HttpPost("{id:guid}/residents")]
    public async Task<ActionResult<ResidentDto>> AddResident(Guid id, AddResidentRequest request, CancellationToken cancellationToken) =>
        Ok(await _buildings.AddResidentAsync(id, request, cancellationToken));

    [HttpDelete("{id:guid}/residents/{residentId:guid}")]
    public async Task<IActionResult> RemoveResident(Guid id, Guid residentId, CancellationToken cancellationToken)
    {
        await _buildings.RemoveResidentAsync(id, residentId, cancellationToken);
        return NoContent();
    }
}
