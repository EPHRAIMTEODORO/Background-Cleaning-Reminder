using System.ComponentModel.DataAnnotations;

namespace CleaningRotationReminder.Models;

public sealed class RoomOptions
{
    [Required]
    public string Name { get; init; } = string.Empty;

    [MinLength(1)]
    public List<ResidentOptions> Residents { get; init; } = [];
}
