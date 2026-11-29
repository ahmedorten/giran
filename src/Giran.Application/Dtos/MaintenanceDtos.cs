namespace Giran.Application.Dtos;

public record MaintenanceRequestDto(
    Guid Id,
    Guid BuildingId,
    string BuildingName,
    Guid? UnitId,
    string? UnitNumber,
    string Title,
    string Description,
    string Category,
    string Priority,
    string Status,
    string? PhotoUrl,
    string? ResolutionNote,
    string CreatedByName,
    DateTime CreatedAt,
    DateTime? ResolvedAt);

public record CreateMaintenanceRequest(
    Guid BuildingId,
    Guid? UnitId,
    string Title,
    string Description,
    string Category,
    string Priority,
    string? PhotoUrl);

public record UpdateMaintenanceStatusRequest(string Status, string? ResolutionNote);

public record AnnouncementDto(Guid Id, string Title, string Body, bool IsPinned, string Author, DateTime PublishedAt);

public record CreateAnnouncementRequest(Guid BuildingId, string Title, string Body, bool IsPinned);
