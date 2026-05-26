using AuthService.Data;
using AuthService.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AuthDbContext _context;

    public UserRepository(AuthDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        await _context.Users.AddAsync(user, cancellationToken);
    }

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken)
    {
        string normalizedEmail = NormalizeEmail(email);

        return _context.Users.AnyAsync(user => user.Email == normalizedEmail, cancellationToken);
    }

    public Task<Athlete?> GetAthleteByEmailAsync(string email, CancellationToken cancellationToken)
    {
        string normalizedEmail = NormalizeEmail(email);

        return _context.Athletes
            .AsNoTracking()
            .FirstOrDefaultAsync(athlete => athlete.Email == normalizedEmail, cancellationToken);
    }

    public Task<Athlete?> GetAthleteByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _context.Athletes
            .AsNoTracking()
            .FirstOrDefaultAsync(athlete => athlete.Id == id, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}
