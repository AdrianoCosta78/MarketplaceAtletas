using System.ComponentModel.DataAnnotations;

namespace AuthService.DTOs;

public sealed class RegisterAthleteRequest
{
    [Required]
    [MaxLength(120)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(180)]
    public string Email { get; init; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string Password { get; init; } = string.Empty;

    [Required]
    [MaxLength(60)]
    public string MainSport { get; init; } = string.Empty;

    [MaxLength(30)]
    public string? Phone { get; init; }

    [MaxLength(120)]
    public string? City { get; init; }

    [MaxLength(2)]
    public string? State { get; init; }
}
