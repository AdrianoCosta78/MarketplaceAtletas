namespace AuthService.DTOs;

public sealed record AuthResponse(
    Guid UserId,
    string Name,
    string Email,
    string Role,
    string Token,
    DateTime ExpiresAt);
