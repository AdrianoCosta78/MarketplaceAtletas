using AuthService.Constants;

namespace AuthService.Entities;

public class User
{
    protected User()
    {
    }

    protected User(string name, string email, string passwordHash, string role)
    {
        Id = Guid.NewGuid();
        Name = name.Trim();
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        Role = role;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public string Role { get; private set; } = UserRoles.Athlete;

    public DateTime CreatedAt { get; private set; }

    public void ChangePasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
    }
}
