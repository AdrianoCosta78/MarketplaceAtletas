namespace AuthService.DTOs;

public sealed record ErrorResponse(string Message, int StatusCode);
