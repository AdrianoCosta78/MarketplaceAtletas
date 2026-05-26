using AuthService.Constants;

namespace AuthService.Entities;

public sealed class Athlete : User
{
    private Athlete()
    {
    }

    public Athlete(
        string name,
        string email,
        string passwordHash,
        string mainSport,
        string? phone,
        string? city,
        string? state)
        : base(name, email, passwordHash, UserRoles.Athlete)
    {
        MainSport = mainSport.Trim();
        Phone = phone?.Trim();
        City = city?.Trim();
        State = state?.Trim().ToUpperInvariant();
    }

    public string MainSport { get; private set; } = string.Empty;

    public string? Phone { get; private set; }

    public string? City { get; private set; }

    public string? State { get; private set; }
}
