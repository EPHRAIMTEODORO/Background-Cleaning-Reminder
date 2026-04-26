using System.ComponentModel.DataAnnotations;

namespace CleaningRotationReminder.Models;

public sealed class SmtpOptions
{
    public string Host { get; init; } = string.Empty;

    [Range(1, 65535)]
    public int Port { get; init; } = 587;

    public bool EnableSsl { get; init; } = true;

    public string UserName { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;

}
