using System.Net;
using System.Net.Mail;
using System.Diagnostics;
using System.Text;
using CleaningRotationReminder.Models;
using Microsoft.Extensions.Options;

namespace CleaningRotationReminder.Services;

public interface IEmailService
{
    Task SendWeeklyReminderAsync(IReadOnlyCollection<CleaningAssignment> assignments, CancellationToken cancellationToken);
}

public sealed class EmailService : IEmailService
{
    private const string Subject = "Weekly Cleaning Assignment Reminder";

    private readonly CleaningRotationOptions _options;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<CleaningRotationOptions> options, ILogger<EmailService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task SendWeeklyReminderAsync(
        IReadOnlyCollection<CleaningAssignment> assignments,
        CancellationToken cancellationToken)
    {
        if (_options.Email.DeliveryMethod == EmailDeliveryMethod.Sendmail)
        {
            await SendWithSendmailAsync(assignments, cancellationToken);
            return;
        }

        using var message = BuildSmtpMessage(assignments);
        using var smtpClient = BuildSmtpClient();

        _logger.LogInformation("Sending weekly cleaning reminder by SMTP to {RecipientCount} residents.", message.To.Count);
        try
        {
            await smtpClient.SendMailAsync(message, cancellationToken);
        }
        catch (SmtpException ex)
        {
            _logger.LogError(ex, "SMTP error while sending weekly cleaning reminder. Status code: {StatusCode}", ex.StatusCode);
            throw;
        }
    }

    private MailMessage BuildSmtpMessage(IReadOnlyCollection<CleaningAssignment> assignments)
    {
        var email = _options.Email;
        var message = new MailMessage
        {
            From = new MailAddress(email.FromEmail, email.FromName),
            Subject = Subject,
            Body = BuildBody(assignments),
            IsBodyHtml = false
        };

        foreach (var resident in _options.Rooms.SelectMany(room => room.Residents))
        {
            message.To.Add(new MailAddress(resident.Email, resident.Name));
        }

        return message;
    }

    private SmtpClient BuildSmtpClient()
    {
        var smtp = _options.Email.Smtp;
        var smtpClient = new SmtpClient(smtp.Host, smtp.Port)
        {
            EnableSsl = smtp.EnableSsl
        };

        if (!string.IsNullOrWhiteSpace(smtp.UserName))
        {
            smtpClient.Credentials = new NetworkCredential(smtp.UserName, smtp.Password);
        }

        return smtpClient;
    }

    private async Task SendWithSendmailAsync(
        IReadOnlyCollection<CleaningAssignment> assignments,
        CancellationToken cancellationToken)
    {
        var recipients = _options.Rooms.SelectMany(room => room.Residents).ToList();
        var rawMessage = BuildRawMessage(assignments, recipients);
        var startInfo = new ProcessStartInfo
        {
            FileName = _options.Email.Sendmail.Path,
            RedirectStandardInput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };

        startInfo.ArgumentList.Add("-t");
        startInfo.ArgumentList.Add("-oi");

        _logger.LogInformation(
            "Sending weekly cleaning reminder with sendmail at {SendmailPath} to {RecipientCount} residents.",
            _options.Email.Sendmail.Path,
            recipients.Count);

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException($"Could not start sendmail at '{_options.Email.Sendmail.Path}'.");

        await process.StandardInput.WriteAsync(rawMessage.AsMemory(), cancellationToken);
        process.StandardInput.Close();

        var errorOutput = await process.StandardError.ReadToEndAsync(cancellationToken);
        await process.WaitForExitAsync(cancellationToken);

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(
                $"Sendmail failed with exit code {process.ExitCode}. Error output: {errorOutput}");
        }
    }

    private string BuildRawMessage(
        IReadOnlyCollection<CleaningAssignment> assignments,
        IReadOnlyCollection<ResidentOptions> recipients)
    {
        var email = _options.Email;
        var message = new StringBuilder();

        message.AppendLine($"From: {FormatAddress(email.FromEmail, email.FromName)}");
        message.AppendLine($"To: {string.Join(", ", recipients.Select(resident => FormatAddress(resident.Email, resident.Name)))}");
        message.AppendLine($"Subject: {Subject}");
        message.AppendLine("MIME-Version: 1.0");
        message.AppendLine("Content-Type: text/plain; charset=UTF-8");
        message.AppendLine();
        message.Append(BuildBody(assignments));

        return message.ToString();
    }

    private static string FormatAddress(string email, string displayName)
    {
        return $"\"{SanitizeHeader(displayName).Replace("\"", "\\\"")}\" <{SanitizeHeader(email)}>";
    }

    private static string SanitizeHeader(string value)
    {
        return value.Replace("\r", string.Empty).Replace("\n", string.Empty);
    }

    private static string BuildBody(IReadOnlyCollection<CleaningAssignment> assignments)
    {
        var body = new StringBuilder();
        body.AppendLine("Hi, this is a reminder that your cleaning assignment is as follows:");
        body.AppendLine();

        foreach (var assignment in assignments)
        {
            body.AppendLine($"{assignment.RoomName}: {assignment.TaskName}");
        }

        body.AppendLine();
        body.AppendLine("Please kindly clean each week so we don't have a lot to clean on the monthly clean check.");

        return body.ToString();
    }
}
