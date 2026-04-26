using System.ComponentModel.DataAnnotations;

namespace CleaningRotationReminder.Models;

public sealed class ResidentOptions
{
    [Required]
    public string Name { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;
}
