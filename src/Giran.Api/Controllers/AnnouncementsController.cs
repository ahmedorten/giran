using Giran.Application.Dtos;
using Giran.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Giran.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/buildings/{buildingId:guid}/announcements")]
public class AnnouncementsController : ControllerBase
{
    private readonly IAnnouncementService _announcements;

    public AnnouncementsController(IAnnouncementService announcements)
    {
        _announcements = announcements;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AnnouncementDto>>> Get(Guid buildingId, CancellationToken cancellationToken) =>
        Ok(await _announcements.GetAsync(buildingId, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<AnnouncementDto>> Create(Guid buildingId, CreateAnnouncementRequest request, CancellationToken cancellationToken) =>
        Ok(await _announcements.CreateAsync(request with { BuildingId = buildingId }, cancellationToken));

    [HttpDelete("{announcementId:guid}")]
    public async Task<IActionResult> Delete(Guid buildingId, Guid announcementId, CancellationToken cancellationToken)
    {
        await _announcements.DeleteAsync(buildingId, announcementId, cancellationToken);
        return NoContent();
    }
}
