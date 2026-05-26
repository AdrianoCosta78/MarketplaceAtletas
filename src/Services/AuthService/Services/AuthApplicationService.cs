using AuthService.DTOs;
using AuthService.Entities;
using AuthService.Repositories;
using AuthService.Settings;
using BCrypt.Net;
using Microsoft.Extensions.Options;

namespace AuthService.Services;

public sealed class AuthApplicationService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly JwtSettings _jwtSettings;

    public AuthApplicationService(
        IUserRepository userRepository,
        IJwtTokenService jwtTokenService,
        IOptions<JwtSettings> jwtOptions)
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
        _jwtSettings = jwtOptions.Value;
    }

    public async Task<AuthResponse> RegisterAthleteAsync(RegisterAthleteRequest request, CancellationToken cancellationToken)
    {
        if (await _userRepository.EmailExistsAsync(request.Email, cancellationToken))
        {
            throw new InvalidOperationException("E-mail already registered.");
        }

        string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var athlete = new Athlete(
            request.Name,
            request.Email,
            passwordHash,
            request.MainSport,
            request.Phone,
            request.City,
            request.State);

        await _userRepository.AddAsync(athlete, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return BuildAuthResponse(athlete);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        Athlete athlete = await _userRepository.GetAthleteByEmailAsync(request.Email, cancellationToken)
            ?? throw new UnauthorizedAccessException("Invalid e-mail or password.");

        bool passwordIsValid = BCrypt.Net.BCrypt.Verify(request.Password, athlete.PasswordHash);

        if (!passwordIsValid)
        {
            throw new UnauthorizedAccessException("Invalid e-mail or password.");
        }

        return BuildAuthResponse(athlete);
    }

    public async Task<AthleteResponse> GetProfileAsync(Guid userId, CancellationToken cancellationToken)
    {
        Athlete athlete = await _userRepository.GetAthleteByIdAsync(userId, cancellationToken)
            ?? throw new KeyNotFoundException("Athlete not found.");

        return MapAthleteResponse(athlete);
    }

    private AuthResponse BuildAuthResponse(Athlete athlete)
    {
        DateTime expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiresInMinutes);
        string token = _jwtTokenService.GenerateToken(athlete, expiresAt);

        return new AuthResponse(
            athlete.Id,
            athlete.Name,
            athlete.Email,
            athlete.Role,
            token,
            expiresAt);
    }

    private static AthleteResponse MapAthleteResponse(Athlete athlete)
    {
        return new AthleteResponse(
            athlete.Id,
            athlete.Name,
            athlete.Email,
            athlete.Role,
            athlete.MainSport,
            athlete.Phone,
            athlete.City,
            athlete.State,
            athlete.CreatedAt);
    }
}
