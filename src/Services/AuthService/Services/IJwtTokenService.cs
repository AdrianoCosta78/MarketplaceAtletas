using AuthService.Entities;

namespace AuthService.Services;

public interface IJwtTokenService
{
    string GenerateToken(User user, DateTime expiresAt);
}
