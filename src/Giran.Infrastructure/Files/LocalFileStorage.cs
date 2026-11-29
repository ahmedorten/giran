using Giran.Application.Common.Interfaces;
using Microsoft.Extensions.Hosting;

namespace Giran.Infrastructure.Files;

/// <summary>Stores uploads under wwwroot/uploads. Swap this for Azure Blob Storage in production.</summary>
public class LocalFileStorage : IFileStorage
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".pdf" };
    private const long MaxBytes = 5 * 1024 * 1024;

    private readonly string _root;

    public LocalFileStorage(IHostEnvironment environment)
    {
        _root = Path.Combine(environment.ContentRootPath, "wwwroot", "uploads");
    }

    public async Task<string> SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException("Only jpg, png, webp and pdf files are allowed.");
        }

        var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);
        if (buffer.Length > MaxBytes)
        {
            throw new InvalidOperationException("File is larger than 5 MB.");
        }

        var month = DateTime.UtcNow.ToString("yyyy-MM");
        var folder = Path.Combine(_root, month);
        Directory.CreateDirectory(folder);

        var safeName = Guid.NewGuid().ToString("N") + extension;
        var path = Path.Combine(folder, safeName);

        await File.WriteAllBytesAsync(path, buffer.ToArray(), cancellationToken);

        return $"/uploads/{month}/{safeName}";
    }

    public Task DeleteAsync(string url, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(url) || !url.StartsWith("/uploads/"))
        {
            return Task.CompletedTask;
        }

        var relative = url.Replace("/uploads/", string.Empty).Replace('/', Path.DirectorySeparatorChar);
        var path = Path.Combine(_root, relative);
        if (File.Exists(path))
        {
            File.Delete(path);
        }

        return Task.CompletedTask;
    }
}
