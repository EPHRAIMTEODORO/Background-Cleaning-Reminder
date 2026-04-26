using System.ComponentModel.DataAnnotations;

namespace CleaningRotationReminder.Models;

public sealed class WeeklyScheduleOptions
{
    [Required]
    public DayOfWeek SendDay { get; init; } = DayOfWeek.Monday;

    [Required]
    public TimeSpan SendTime { get; init; } = new(9, 0, 0);
}
