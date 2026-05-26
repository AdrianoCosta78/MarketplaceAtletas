using AuthService.DTOs;

namespace AuthService.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAthleteAsync(RegisterAthleteRequest request, CancellationToken cancellationToken);

    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);

    Task<AthleteResponse> GetProfileAsync(Guid userId, CancellationToken cancellationToken);
}
