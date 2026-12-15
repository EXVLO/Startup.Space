using System.Net;

namespace StartupLab.Services.Email;

/// <summary>
/// The texts of the account emails: confirm your email, reset your password, password changed, the login code, and Google linked.
/// </summary>
public static class AccountEmails
{
    /// <summary>
    /// Asks a new user to confirm their email address.
    /// </summary>
    public static EmailMessage ConfirmEmail(string to, string name, string link) => Build(
        to,
        "Confirm your email for Startup.Space",
        name,
        "Thanks for signing up. Open the link below to confirm your email address. The link works for 24 hours.",
        link,
        "Confirm email",
        "If you didn't create an account, you can ignore this email.");

    /// <summary>
    /// Sends the link that lets a user choose a new password.
    /// </summary>
    public static EmailMessage ResetPassword(string to, string name, string link) => Build(
        to,
        "Reset your Startup.Space password",
        name,
        "Someone asked to reset the password for your account. Open the link below to choose a new one. The link works for 10 minutes and only once.",
        link,
        "Choose a new password",
        "If you didn't ask for this, you can ignore this email. Your password stays the same.");

    /// <summary>
    /// Tells a user their password was just changed.
    /// </summary>
    public static EmailMessage PasswordChanged(string to, string name) => Build(
        to,
        "Your Startup.Space password was changed",
        name,
        "The password for your account was just changed, and every device was logged out.",
        link: null,
        linkText: null,
        "If you didn't do this, reset your password right away from the login page.");

    /// <summary>
    /// Sends the 6-digit code that finishes a login.
    /// </summary>
    public static EmailMessage LoginCode(string to, string name, string code) => Build(
        to,
        $"Your Startup.Space login code: {code}",
        name,
        $"Your login code is {code}. It works for 5 minutes and only once.",
        link: null,
        linkText: null,
        "If you didn't try to log in, someone may know your password. Reset it from the login page.");

    /// <summary>
    /// Tells a user that Google sign-in was added to their account.
    /// </summary>
    public static EmailMessage GoogleLinked(string to, string name) => Build(
        to,
        "Google sign-in was added to your Startup.Space account",
        name,
        "You can now log in with \"Continue with Google\". Your password still works too.",
        link: null,
        linkText: null,
        "If you didn't do this, reset your password from the login page and tell us.");

    private static EmailMessage Build(string to, string subject, string name, string text, string? link, string? linkText, string footer)
    {
        var greeting = $"Hi {name},";
        var textBody = link is null
            ? $"{greeting}\n\n{text}\n\n{footer}\n"
            : $"{greeting}\n\n{text}\n\n{link}\n\n{footer}\n";

        var linkHtml = link is null
            ? string.Empty
            : $"<p><a href=\"{WebUtility.HtmlEncode(link)}\">{WebUtility.HtmlEncode(linkText)}</a></p>";
        var htmlBody =
            $"<p>{WebUtility.HtmlEncode(greeting)}</p>" +
            $"<p>{WebUtility.HtmlEncode(text)}</p>" +
            linkHtml +
            $"<p style=\"color:#666\">{WebUtility.HtmlEncode(footer)}</p>";

        return new EmailMessage(to, subject, textBody, htmlBody);
    }
}
