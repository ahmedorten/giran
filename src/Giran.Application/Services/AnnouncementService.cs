using Giran.Application.Common.Interfaces;
using Giran.Application.Dtos;
using Giran.Domain.Entities;
using Giran.Domain.Exceptions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Giran.Application.Services;

public interface IAnnouncementService
{
    Task<IReadOnlyList<AnnouncementDto>> GetAsync(Guid buildingId, CancellationToken cancellationToken = default);
    Task<AnnouncementDto> CreateAsync(CreateAnnouncementRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid buildingId, Guid announcementId, CancellationToken cancellationToken = default);
}

public class AnnouncementService : IAnnouncementService
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IBuildingAccessService _access;
    private readonly IDateTimeProvider _clock;
    private readonly IValidator<CreateAnnouncementRequest> _validator;

    public AnnouncementService(
        IApplicationDbContext db,
        ICurrentUserService currentUser,
        IBuildingAccessService access,
        IDateTimeProvider clock,
        IValidator<CreateAnnouncementRequest> validator)
    {
        _db = db;
        _currentUser = currentUser;
        _access = access;
        _clock = clock;
        _validator = validator;
    }

    public async Task<IReadOnlyList<AnnouncementDto>> GetAsync(Guid buildingId, CancellationToken cancellationToken = default)
    {
        await _access.GetForMemberAsync(buildingId, cancellationToken);

        var announcements = await _db.Announcements.AsNoTracking()
            .Where(a => a.BuildingId == buildingId)
            .OrderByDescending(a => a.IsPinned)
            .ThenByDescending(a => a.PublishedAt)
            .ToListAsync(cancellationToken);

        var userIds = announcements.Select(a => a.AuthorUserId).Distinct().ToList();
        var authors = await _db.Users.AsNoTracking().Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        return announcements.Select(a => new AnnouncementDto(
            a.Id,
            a.Title,
            a.Body,
            a.IsPinned,
            authors.TryGetValue(a.AuthorUserId, out var name) ? name : string.Empty,
            a.PublishedAt)).ToList();
    }

    public async Task<AnnouncementDto> CreateAsync(CreateAnnouncementRequest request, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        await _access.GetForManagerAsync(request.BuildingId, cancellationToken);

        var userId = _currentUser.UserId ?? throw new ForbiddenException("Sign in first.");
        var announcement = new Announcement
        {
            BuildingId = request.BuildingId,
            AuthorUserId = userId,
            Title = request.Title.Trim(),
            Body = request.Body.Trim(),
            IsPinned = request.IsPinned,
            PublishedAt = _clock.UtcNow
        };

        _db.Announcements.Add(announcement);
        await _db.SaveChangesAsync(cancellationToken);

        var name = await _db.Users.Where(u => u.Id == userId).Select(u => u.FullName).FirstOrDefaultAsync(cancellationToken);
        return new AnnouncementDto(announcement.Id, announcement.Title, announcement.Body, announcement.IsPinned,
            name ?? string.Empty, announcement.PublishedAt);
    }

    public async Task DeleteAsync(Guid buildingId, Guid announcementId, CancellationToken cancellationToken = default)
    {
        await _access.GetForManagerAsync(buildingId, cancellationToken);
        var announcement = await _db.Announcements.FirstOrDefaultAsync(a => a.Id == announcementId && a.BuildingId == buildingId, cancellationToken)
                           ?? throw NotFoundException.For("Announcement", announcementId);

        _db.Announcements.Remove(announcement);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
