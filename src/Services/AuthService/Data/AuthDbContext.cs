using AuthService.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Data;

public sealed class AuthDbContext : DbContext
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Athlete> Athletes => Set<Athlete>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(user => user.Id);

            entity.HasIndex(user => user.Email)
                .IsUnique();

            entity.Property(user => user.Name)
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(user => user.Email)
                .HasMaxLength(180)
                .IsRequired();

            entity.Property(user => user.PasswordHash)
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(user => user.Role)
                .HasMaxLength(40)
                .IsRequired();

            entity.Property(user => user.CreatedAt)
                .IsRequired();

            entity.HasDiscriminator<string>("UserType")
                .HasValue<User>("User")
                .HasValue<Athlete>("Athlete");
        });

        modelBuilder.Entity<Athlete>(entity =>
        {
            entity.Property(athlete => athlete.MainSport)
                .HasMaxLength(60)
                .IsRequired();

            entity.Property(athlete => athlete.Phone)
                .HasMaxLength(30);

            entity.Property(athlete => athlete.City)
                .HasMaxLength(120);

            entity.Property(athlete => athlete.State)
                .HasMaxLength(2);
        });
    }
}
