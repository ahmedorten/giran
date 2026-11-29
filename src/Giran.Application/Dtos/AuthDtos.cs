namespace Giran.Application.Dtos;

public record RegisterRequest(string FullName, string Email, string Password, string? Role);

public record LoginRequest(string Email, string Password);

public record RefreshTokenRequest(string RefreshToken);

public record UpdateProfileRequest(string FullName, string? AvatarUrl);

public record UserProfileDto(
    Guid Id,
    string FullName,
    string Email,
    string? Phone,
    IReadOnlyList<string> Roles,
    string? AvatarUrl,
    DateTime CreatedAt);

public record AuthResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt, UserProfileDto User);
