using Giran.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Giran.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/files")]
public class FilesController : ControllerBase
{
    private readonly IFileStorage _storage;

    public FilesController(IFileStorage storage)
    {
        _storage = storage;
    }

    /// <summary>Uploads a receipt or maintenance photo (jpg, png, webp or pdf, up to 5 MB).</summary>
    [HttpPost]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<ActionResult<object>> Upload(IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new { message = "Choose a file first." });
        }

        await using var stream = file.OpenReadStream();
        var url = await _storage.SaveAsync(stream, file.FileName, cancellationToken);
        return Ok(new { url });
    }
}
