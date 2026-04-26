using CleaningRotationReminder.Models;
using Microsoft.Extensions.Options;

namespace CleaningRotationReminder.Services;

public interface IRotationService
{
    IReadOnlyList<CleaningAssignment> GetAssignments(DateOnly month);
}

public sealed class RotationService : IRotationService
{
    private readonly CleaningRotationOptions _options;

    public RotationService(IOptions<CleaningRotationOptions> options)
    {
        _options = options.Value;
    }

    public IReadOnlyList<CleaningAssignment> GetAssignments(DateOnly month)
    {
        var monthOffset = GetMonthOffset(_options.RotationStartMonth, month);
        var taskCount = _options.Tasks.Count;
        var assignments = new List<CleaningAssignment>(_options.Rooms.Count);

        for (var roomIndex = 0; roomIndex < _options.Rooms.Count; roomIndex++)
        {
            var taskIndex = PositiveModulo(roomIndex - monthOffset, taskCount);
            assignments.Add(new CleaningAssignment
            {
                RoomName = _options.Rooms[roomIndex].Name,
                TaskName = _options.Tasks[taskIndex]
            });
        }

        return assignments;
    }

    private static int GetMonthOffset(DateOnly startMonth, DateOnly targetMonth)
    {
        return ((targetMonth.Year - startMonth.Year) * 12) + targetMonth.Month - startMonth.Month;
    }

    private static int PositiveModulo(int value, int divisor)
    {
        return ((value % divisor) + divisor) % divisor;
    }
}
