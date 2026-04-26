using CleaningRotationReminder;
using CleaningRotationReminder.Models;
using CleaningRotationReminder.Services;
using Microsoft.Extensions.Options;

DotEnv.Load();

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddOptions<CleaningRotationOptions>()
    .Bind(builder.Configuration.GetSection(CleaningRotationOptions.SectionName))
    .ValidateOnStart();

builder.Services.AddSingleton<IValidateOptions<CleaningRotationOptions>, CleaningRotationOptionsValidator>();
builder.Services.AddSingleton<IRotationService, RotationService>();
builder.Services.AddSingleton<IEmailService, EmailService>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();

internal static class DotEnv
{
    public static void Load()
    {
        var envFile = Environment.GetEnvironmentVariable("CLEANING_ROTATION_ENV_FILE") ?? ".env";

        if (!Path.IsPathFullyQualified(envFile))
        {
            envFile = Path.Combine(AppContext.BaseDirectory, envFile);
        }

        if (!File.Exists(envFile))
        {
            var workingDirectoryEnvFile = Path.Combine(Directory.GetCurrentDirectory(), ".env");
            if (!File.Exists(workingDirectoryEnvFile))
            {
                return;
            }

            envFile = workingDirectoryEnvFile;
        }

        foreach (var rawLine in File.ReadAllLines(envFile))
        {
            var line = rawLine.Trim();

            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            var separatorIndex = line.IndexOf('=');
            if (separatorIndex <= 0)
            {
                continue;
            }

            var key = line[..separatorIndex].Trim();
            var value = line[(separatorIndex + 1)..].Trim();

            if (value.Length >= 2 && value[0] == '"' && value[^1] == '"')
            {
                value = value[1..^1];
            }

            Environment.SetEnvironmentVariable(key, value);
        }
    }
}
