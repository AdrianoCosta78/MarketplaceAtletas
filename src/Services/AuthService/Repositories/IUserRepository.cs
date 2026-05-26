using AuthService.Entities;

namespace AuthService.Repositories;

public interface IUserRepository
{
    Task AddAsync(User user, CancellationToken cancellationToken);

    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken);

    Task<Athlete?> GetAthleteByEmailAsync(string email, CancellationToken cancellationToken);

    Task<Athlete?> GetAthleteByIdAsync(Guid id, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
