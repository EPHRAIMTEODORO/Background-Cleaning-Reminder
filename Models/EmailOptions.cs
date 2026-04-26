using System.ComponentModel.DataAnnotations;

namespace CleaningRotationReminder.Models;

public sealed class EmailOptions : IValidatableObject
{
    public EmailDeliveryMethod DeliveryMethod { get; init; } = EmailDeliveryMethod.Sendmail;

    [Required]
    [EmailAddress]
    public string FromEmail { get; init; } = string.Empty;

    [Required]
    public string FromName { get; init; } = "Cleaning Reminders";

    public SendmailOptions Sendmail { get; init; } = new();

    public SmtpOptions Smtp { get; init; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DeliveryMethod == EmailDeliveryMethod.Smtp && string.IsNullOrWhiteSpace(Smtp.Host))
        {
            yield return new ValidationResult(
                "Email:Smtp:Host is required when Email:DeliveryMethod is Smtp.",
                [nameof(Smtp)]);
        }

        if (DeliveryMethod == EmailDeliveryMethod.Sendmail && string.IsNullOrWhiteSpace(Sendmail.Path))
        {
            yield return new ValidationResult(
                "Email:Sendmail:Path is required when Email:DeliveryMethod is Sendmail.",
                [nameof(Sendmail)]);
        }
    }
}
