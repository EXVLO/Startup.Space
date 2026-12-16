using System.ComponentModel.DataAnnotations;
using MailKit.Security;
using Microsoft.Extensions.Options;

namespace StartupLab.Services.Email;

/// <summary>
/// The "Email" settings: who emails come from, the site address used in links, and the SMTP server.
/// Passwords go in user secrets or environment variables, never in appsettings.json.
/// </summary>
public class EmailOptions
{
    public const string SectionName = "Email";

    [Required]
    [EmailAddress]
    public string FromAddress { get; set; } = string.Empty;

    public string FromName { get; set; } = "Startup.Space";

    /// <summary>
    /// The site address that links in emails start with, for example https://startup.space. No slash at the end.
    /// </summary>
    [Required]
    [Url]
    public string LinkBaseUrl { get; set; } = string.Empty;

    [ValidateObjectMembers]
    public SmtpOptions Smtp { get; set; } = new();
}

/// <summary>
/// How to reach the SMTP server. Mailpit locally, Gmail or a mail provider when real emails should arrive.
/// </summary>
public class SmtpOptions
{
    [Required]
    public string Host { get; set; } = string.Empty;

    [Range(1, 65535)]
    public int Port { get; set; } = 587;

    /// <summary>
    /// None for Mailpit, StartTls for Gmail and most providers on port 587.
    /// </summary>
    public SecureSocketOptions Security { get; set; } = SecureSocketOptions.StartTls;

    /// <summary>
    /// The login for the SMTP server. Leave empty when the server needs none, like Mailpit.
    /// </summary>
    public string? Username { get; set; }

    public string? Password { get; set; }
}
