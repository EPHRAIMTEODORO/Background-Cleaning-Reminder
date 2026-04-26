using System.ComponentModel.DataAnnotations;

namespace CleaningRotationReminder.Models;

public sealed class SendmailOptions
{
    [Required]
    public string Path { get; init; } = "/usr/sbin/sendmail";
}
