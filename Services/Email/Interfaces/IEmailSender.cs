namespace StartupLab.Services.Email.Interfaces;

/// <summary>
/// Sends one email right away. Pages should use <see cref="IEmailQueue"/> instead, so they don't wait for the mail server.
/// </summary>
public interface IEmailSender
{
    /// <summary>
    /// Sends the email. Throws when the mail server can't be reached or refuses it.
    /// </summary>
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
