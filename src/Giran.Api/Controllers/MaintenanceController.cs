using Giran.Application.Dtos;
using Giran.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Giran.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/maintenance")]
public class MaintenanceController : ControllerBase
{
    private readonly IMaintenanceService _maintenance;

    public MaintenanceController(IMaintenanceService maintenance)
    {
        _maintenance = maintenance;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MaintenanceRequestDto>>> Get([FromQuery] Guid? buildingId, [FromQuery] string? status, CancellationToken cancellationToken) =>
        Ok(await _maintenance.GetAsync(buildingId, status, cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MaintenanceRequestDto>> GetById(Guid id, CancellationToken cancellationToken) =>
        Ok(await _maintenance.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<MaintenanceRequestDto>> Create(CreateMaintenanceRequest request, CancellationToken cancellationToken) =>
        Ok(await _maintenance.CreateAsync(request, cancellationToken));

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<MaintenanceRequestDto>> UpdateStatus(Guid id, UpdateMaintenanceStatusRequest request, CancellationToken cancellationToken) =>
        Ok(await _maintenance.UpdateStatusAsync(id, request, cancellationToken));
}
