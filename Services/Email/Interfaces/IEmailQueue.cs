namespace StartupLab.Services.Email.Interfaces;

/// <summary>
/// Emails waiting to be sent in the background by <see cref="EmailBackgroundService"/>.
/// </summary>
public interface IEmailQueue
{
    /// <summary>
    /// Adds an email to the queue and returns at once. Returns false if the queue is full and the email was dropped.
    /// </summary>
    bool Enqueue(EmailMessage message);

    /// <summary>
    /// Waits for the next email in the queue.
    /// </summary>
    ValueTask<EmailMessage> DequeueAsync(CancellationToken cancellationToken);
}
