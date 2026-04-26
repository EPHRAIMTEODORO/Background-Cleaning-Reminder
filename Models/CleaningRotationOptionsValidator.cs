using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace CleaningRotationReminder.Models;

public sealed class CleaningRotationOptionsValidator : IValidateOptions<CleaningRotationOptions>
{
    public ValidateOptionsResult Validate(string? name, CleaningRotationOptions options)
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(options);

        Validator.TryValidateObject(options, validationContext, validationResults, validateAllProperties: true);

        ValidateNestedObject(options.WeeklySchedule, nameof(options.WeeklySchedule), validationResults);
        ValidateNestedObject(options.Email, nameof(options.Email), validationResults);
        ValidateNestedObject(options.Email.Sendmail, $"{nameof(options.Email)}.{nameof(options.Email.Sendmail)}", validationResults);
        ValidateNestedObject(options.Email.Smtp, $"{nameof(options.Email)}.{nameof(options.Email.Smtp)}", validationResults);

        for (var roomIndex = 0; roomIndex < options.Rooms.Count; roomIndex++)
        {
            var room = options.Rooms[roomIndex];
            ValidateNestedObject(room, $"{nameof(options.Rooms)}[{roomIndex}]", validationResults);

            for (var residentIndex = 0; residentIndex < room.Residents.Count; residentIndex++)
            {
                ValidateNestedObject(
                    room.Residents[residentIndex],
                    $"{nameof(options.Rooms)}[{roomIndex}].{nameof(room.Residents)}[{residentIndex}]",
                    validationResults);
            }
        }

        validationResults.AddRange(options.Validate(validationContext));

        if (validationResults.Count == 0)
        {
            return ValidateOptionsResult.Success;
        }

        return ValidateOptionsResult.Fail(validationResults.Select(result => result.ErrorMessage ?? "Invalid configuration."));
    }

    private static void ValidateNestedObject(
        object value,
        string path,
        ICollection<ValidationResult> validationResults)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(value, new ValidationContext(value), results, validateAllProperties: true);

        foreach (var result in results)
        {
            validationResults.Add(new ValidationResult($"{path}: {result.ErrorMessage}"));
        }
    }
}
