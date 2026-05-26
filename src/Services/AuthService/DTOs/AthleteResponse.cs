namespace AuthService.DTOs;

public sealed record AthleteResponse(
    Guid Id,
    string Name,
    string Email,
    string Role,
    string MainSport,
    string? Phone,
    string? City,
    string? State,
    DateTime CreatedAt);
