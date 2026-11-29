namespace Giran.Application.Common.Interfaces;

public interface IFileStorage
{
    /// <summary>Stores the stream and returns a web-relative URL.</summary>
    Task<string> SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default);
    Task DeleteAsync(string url, CancellationToken cancellationToken = default);
}
