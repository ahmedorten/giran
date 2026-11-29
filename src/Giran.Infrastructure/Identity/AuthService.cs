using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Giran.Application.Common;
using Giran.Application.Common.Interfaces;
using Giran.Application.Dtos;
using Giran.Application.Services;
using Giran.Domain.Entities;
using Giran.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Giran.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _users;
    private readonly IApplicationDbContext _db;
    private readonly IDateTimeProvider _clock;
    private readonly JwtOptions _jwt;
    private readonly IValidator<RegisterRequest> _registerValidator;
    private readonly IValidator<LoginRequest> _loginValidator;

    public AuthService(
        UserManager<AppUser> users,
        IApplicationDbContext db,
        IDateTimeProvider clock,
        IOptions<JwtOptions> jwt,
        IValidator<RegisterRequest> registerValidator,
        IValidator<LoginRequest> loginValidator)
    {
        _users = users;
        _db = db;
        _clock = clock;
        _jwt = jwt.Value;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        await _registerValidator.ValidateAndThrowAsync(request, cancellationToken);

        var email = request.Email.Trim().ToLowerInvariant();
        if (await _users.FindByEmailAsync(email) is not null)
        {
            throw new ConflictException("An account with this email already exists.");
        }

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            FullName = request.FullName.Trim(),
            CreatedAt = _clock.UtcNow
        };

        var created = await _users.CreateAsync(user, request.Password);
        if (!created.Succeeded)
        {
            throw new BadRequestException(string.Join(" ", created.Errors.Select(e => e.Description)));
        }

        var role = string.IsNullOrWhiteSpace(request.Role) ? Roles.Resident : request.Role.Trim();
        role = role.Equals(Roles.Manager, StringComparison.OrdinalIgnoreCase) ? Roles.Manager : Roles.Resident;
        await _users.AddToRoleAsync(user, role);

        return await IssueTokensAsync(user, cancellationToken);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        await _loginValidator.ValidateAndThrowAsync(request, cancellationToken);

        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _users.FindByEmailAsync(email)
                   ?? throw new BadRequestException("Email or password is incorrect.");

        if (!await _users.CheckPasswordAsync(user, request.Password))
        {
            throw new BadRequestException("Email or password is incorrect.");
        }

        return await IssueTokensAsync(user, cancellationToken);
    }

    public async Task<AuthResponse> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var stored = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken, cancellationToken)
                     ?? throw new ForbiddenException("This session is no longer valid. Sign in again.");

        if (stored.RevokedAt is not null || stored.ExpiresAt <= _clock.UtcNow)
        {
            throw new ForbiddenException("This session has expired. Sign in again.");
        }

        var user = await _users.FindByIdAsync(stored.UserId.ToString())
                   ?? throw new ForbiddenException("This session is no longer valid. Sign in again.");

        stored.RevokedAt = _clock.UtcNow;
        var response = await IssueTokensAsync(user, cancellationToken);
        stored.ReplacedByToken = response.RefreshToken;
        await _db.SaveChangesAsync(cancellationToken);

        return response;
    }

    public async Task<UserProfileDto> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _users.FindByIdAsync(userId.ToString()) ?? throw NotFoundException.For("User", userId);
        var roles = await _users.GetRolesAsync(user);
        return ToProfile(user, roles);
    }

    public async Task<UserProfileDto> UpdateProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) || request.FullName.Trim().Length < 3)
        {
            throw new BadRequestException("Full name must be at least 3 characters.");
        }

        var user = await _users.FindByIdAsync(userId.ToString()) ?? throw NotFoundException.For("User", userId);
        user.FullName = request.FullName.Trim();
        user.AvatarUrl = request.AvatarUrl;
        await _users.UpdateAsync(user);

        var roles = await _users.GetRolesAsync(user);
        return ToProfile(user, roles);
    }

    public async Task LogoutAsync(Guid userId, string refreshToken, CancellationToken cancellationToken = default)
    {
        var stored = await _db.RefreshTokens
            .FirstOrDefaultAsync(t => t.Token == refreshToken && t.UserId == userId, cancellationToken);

        if (stored is null)
        {
            return;
        }

        stored.RevokedAt = _clock.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task<AuthResponse> IssueTokensAsync(AppUser user, CancellationToken cancellationToken)
    {
        var roles = await _users.GetRolesAsync(user);
        var expires = _clock.UtcNow.AddMinutes(_jwt.AccessTokenMinutes);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Name, user.FullName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            notBefore: _clock.UtcNow,
            expires: expires,
            signingCredentials: credentials);

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));

        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = _clock.UtcNow.AddDays(_jwt.RefreshTokenDays),
            CreatedAt = _clock.UtcNow
        });
        await _db.SaveChangesAsync(cancellationToken);

        return new AuthResponse(accessToken, refreshToken, expires, ToProfile(user, roles));
    }

    private static UserProfileDto ToProfile(AppUser user, IList<string> roles) =>
        new(user.Id, user.FullName, user.Email ?? string.Empty, user.PhoneNumber, roles.ToList(), user.AvatarUrl, user.CreatedAt);
}
