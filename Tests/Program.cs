using CleaningRotationReminder.Models;
using CleaningRotationReminder.Services;
using Microsoft.Extensions.Options;

var tests = new (string Name, Action Run)[]
{
    ("Rotation starts with room/task order", RotationStartsWithRoomTaskOrder),
    ("Rotation moves tasks monthly", RotationMovesTasksMonthly),
    ("Valid configuration passes validation", ValidConfigurationPassesValidation),
    ("Room/task count mismatch fails validation", RoomTaskCountMismatchFailsValidation),
    ("Duplicate tasks fail validation", DuplicateTasksFailValidation)
};

var failures = new List<string>();

foreach (var test in tests)
{
    try
    {
        test.Run();
        Console.WriteLine($"PASS {test.Name}");
    }
    catch (Exception ex)
    {
        failures.Add($"{test.Name}: {ex.Message}");
        Console.WriteLine($"FAIL {test.Name}");
    }
}

if (failures.Count > 0)
{
    Console.WriteLine();
    Console.WriteLine("Failures:");
    foreach (var failure in failures)
    {
        Console.WriteLine($"- {failure}");
    }

    Environment.Exit(1);
}

Console.WriteLine();
Console.WriteLine($"{tests.Length} tests passed.");

static void RotationStartsWithRoomTaskOrder()
{
    var service = new RotationService(Options.Create(CreateValidOptions()));
    var assignments = service.GetAssignments(new DateOnly(2026, 1, 1));

    AssertEqual("Room A", assignments[0].RoomName);
    AssertEqual("Kitchen", assignments[0].TaskName);
    AssertEqual("Room B", assignments[1].RoomName);
    AssertEqual("Bathroom", assignments[1].TaskName);
    AssertEqual("Room C", assignments[2].RoomName);
    AssertEqual("Floor/Window", assignments[2].TaskName);
}

static void RotationMovesTasksMonthly()
{
    var service = new RotationService(Options.Create(CreateValidOptions()));
    var assignments = service.GetAssignments(new DateOnly(2026, 2, 1));

    AssertEqual("Floor/Window", assignments[0].TaskName);
    AssertEqual("Kitchen", assignments[1].TaskName);
    AssertEqual("Bathroom", assignments[2].TaskName);
}

static void ValidConfigurationPassesValidation()
{
    var result = new CleaningRotationOptionsValidator().Validate(null, CreateValidOptions());

    if (result.Failed)
    {
        throw new InvalidOperationException(string.Join("; ", result.Failures));
    }
}

static void RoomTaskCountMismatchFailsValidation()
{
    var options = CreateValidOptions();
    options.Tasks.RemoveAt(options.Tasks.Count - 1);

    var result = new CleaningRotationOptionsValidator().Validate(null, options);

    if (!result.Failed)
    {
        throw new InvalidOperationException("Expected validation to fail.");
    }
}

static void DuplicateTasksFailValidation()
{
    var options = CreateValidOptions();
    options.Tasks[2] = options.Tasks[1];

    var result = new CleaningRotationOptionsValidator().Validate(null, options);

    if (!result.Failed)
    {
        throw new InvalidOperationException("Expected validation to fail.");
    }
}

static CleaningRotationOptions CreateValidOptions()
{
    return new CleaningRotationOptions
    {
        RotationStartMonth = new DateOnly(2026, 1, 1),
        WeeklySchedule = new WeeklyScheduleOptions
        {
            SendDay = DayOfWeek.Monday,
            SendTime = new TimeSpan(9, 0, 0)
        },
        Rooms =
        [
            new RoomOptions
            {
                Name = "Room A",
                Residents =
                [
                    new ResidentOptions
                    {
                        Name = "Resident One",
                        Email = "resident1@example.com"
                    }
                ]
            },
            new RoomOptions
            {
                Name = "Room B",
                Residents =
                [
                    new ResidentOptions
                    {
                        Name = "Resident Two",
                        Email = "resident2@example.com"
                    }
                ]
            },
            new RoomOptions
            {
                Name = "Room C",
                Residents =
                [
                    new ResidentOptions
                    {
                        Name = "Resident Three",
                        Email = "resident3@example.com"
                    }
                ]
            }
        ],
        Tasks = ["Kitchen", "Bathroom", "Floor/Window"],
        Email = new EmailOptions
        {
            DeliveryMethod = EmailDeliveryMethod.Smtp,
            FromEmail = "cleaning-reminders@example.com",
            FromName = "Cleaning Reminders",
            Smtp = new SmtpOptions
            {
                Host = "smtp.example.com",
                Port = 587,
                EnableSsl = true,
                UserName = "cleaning-reminders@example.com",
                Password = "password"
            }
        }
    };
}

static void AssertEqual<T>(T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException($"Expected '{expected}', got '{actual}'.");
    }
}
