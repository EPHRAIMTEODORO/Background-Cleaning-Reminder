using System.ComponentModel.DataAnnotations;

namespace CleaningRotationReminder.Models;

public sealed class CleaningRotationOptions : IValidatableObject
{
    public const string SectionName = "CleaningRotation";

    [Required]
    public DateOnly RotationStartMonth { get; init; }

    [Required]
    public WeeklyScheduleOptions WeeklySchedule { get; init; } = new();

    [MinLength(1)]
    public List<RoomOptions> Rooms { get; init; } = [];

    [MinLength(1)]
    public List<string> Tasks { get; init; } = [];

    [Required]
    public EmailOptions Email { get; init; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Rooms.Count != Tasks.Count)
        {
            yield return new ValidationResult(
                "The number of rooms must match the number of cleaning tasks so each room receives exactly one task.",
                [nameof(Rooms), nameof(Tasks)]);
        }

        if (Rooms.Select(room => room.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != Rooms.Count)
        {
            yield return new ValidationResult("Room names must be unique.", [nameof(Rooms)]);
        }

        if (Tasks.Distinct(StringComparer.OrdinalIgnoreCase).Count() != Tasks.Count)
        {
            yield return new ValidationResult("Cleaning tasks must be unique.", [nameof(Tasks)]);
        }
    }
}
