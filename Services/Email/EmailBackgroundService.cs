using StartupLab.Services.Email.Interfaces;

namespace StartupLab.Services.Email;

/// <summary>
/// Sends the emails from <see cref="IEmailQueue"/> one by one while the site runs.
/// </summary>
public class EmailBackgroundService(
    IEmailQueue queue,
    IEmailSender sender,
    ILogger<EmailBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            EmailMessage message;
            try
            {
                message = await queue.DequeueAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            try
            {
                await sender.SendAsync(message, stoppingToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                // The body is not logged: it holds reset links and login codes.
                logger.LogError(exception, "Could not send the email \"{Subject}\".", message.Subject);
            }
        }
    }
}
