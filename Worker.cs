namespace CleaningRotationReminder;

using CleaningRotationReminder.Models;
using CleaningRotationReminder.Services;
using Microsoft.Extensions.Options;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly CleaningRotationOptions _options;
    private readonly IRotationService _rotationService;
    private readonly IEmailService _emailService;

    public Worker(
        ILogger<Worker> logger,
        IOptions<CleaningRotationOptions> options,
        IRotationService rotationService,
        IEmailService emailService)
    {
        _logger = logger;
        _options = options.Value;
        _rotationService = rotationService;
        _emailService = emailService;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Cleaning reminder worker started. Weekly reminders are scheduled for {SendDay} at {SendTime}.",
            _options.WeeklySchedule.SendDay,
            _options.WeeklySchedule.SendTime);

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTimeOffset.Now;
            var nextRun = GetNextRun(now);
            var delay = nextRun - now;

            _logger.LogInformation("Next cleaning reminder email scheduled for {NextRun}.", nextRun);

            try
            {
                await Task.Delay(delay, stoppingToken);
                await SendReminderAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Cleaning reminder worker is stopping.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while sending the cleaning reminder email.");
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }

    private async Task SendReminderAsync(CancellationToken cancellationToken)
    {
        var assignments = _rotationService.GetAssignments(DateOnly.FromDateTime(DateTime.Now));

        try
        {
            await _emailService.SendWeeklyReminderAsync(assignments, cancellationToken);
            _logger.LogInformation("Weekly cleaning reminder email sent successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send weekly cleaning reminder email.");
        }
    }

    private DateTimeOffset GetNextRun(DateTimeOffset now)
    {
        var daysUntilSendDay = ((int)_options.WeeklySchedule.SendDay - (int)now.DayOfWeek + 7) % 7;
        var nextRunDate = now.Date.AddDays(daysUntilSendDay);
        var nextRun = new DateTimeOffset(nextRunDate + _options.WeeklySchedule.SendTime, now.Offset);

        if (nextRun <= now)
        {
            nextRun = nextRun.AddDays(7);
        }

        return nextRun;
    }
}
