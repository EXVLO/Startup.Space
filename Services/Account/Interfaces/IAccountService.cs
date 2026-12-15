using Microsoft.AspNetCore.Authentication;

namespace StartupLab.Services.Account.Interfaces;

/// <summary>
/// Register, login with an emailed code or Google, logout, email confirmation, and password reset. Passwords stay in ASP.NET Core Identity.
/// </summary>
public interface IAccountService
{
    /// <summary>
    /// Creates an account and emails a link to confirm the address. Does not sign in: login waits until the email is confirmed.
    /// Surname may be blank. Fails when name, email, or password is blank, the email is already used, or the password is too weak.
    /// </summary>
    Task<AccountResult> RegisterAsync(string name, string? surname, string email, string password, CancellationToken cancellationToken);

    /// <summary>
    /// Checks email and password. When they match, emails a login code and returns <see cref="AccountResult.RequiresTwoFactor"/>,
    /// unless this device was remembered, then the user is signed in.
    /// When the password matches an inactive account, <see cref="AccountResult.CanActivate"/> is true.
    /// When the email is not confirmed yet, <see cref="AccountResult.RequiresEmailConfirmation"/> is true.
    /// </summary>
    Task<AccountResult> LoginAsync(string email, string password, CancellationToken cancellationToken);

    /// <summary>
    /// Makes an inactive account active when the password is correct, then logs in like <see cref="LoginAsync"/>.
    /// </summary>
    Task<AccountResult> ActivateAsync(string email, string password, CancellationToken cancellationToken);

    /// <summary>
    /// Returns true if someone entered the right password in this browser and still has to enter the login code.
    /// </summary>
    Task<bool> HasPendingLoginCodeAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Finishes the login with the emailed code. With rememberDevice, this browser skips the code for 30 days.
    /// Fails when the code is wrong or expired, or the login waited too long.
    /// </summary>
    Task<AccountResult> VerifyLoginCodeAsync(string code, bool rememberDevice, CancellationToken cancellationToken);

    /// <summary>
    /// Emails a new login code. Fails when the login waited too long or a code was sent less than a minute ago.
    /// </summary>
    Task<AccountResult> ResendLoginCodeAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Signs the current user out.
    /// </summary>
    Task LogoutAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Marks the email as confirmed. Returns false if the link is wrong or expired.
    /// </summary>
    Task<bool> ConfirmEmailAsync(int userId, string? token, CancellationToken cancellationToken);

    /// <summary>
    /// Emails a new confirmation link. Does nothing, without saying so, when the email is unknown, already confirmed, or inactive.
    /// </summary>
    Task ResendEmailConfirmationAsync(string email, CancellationToken cancellationToken);

    /// <summary>
    /// Emails a password reset link. Does nothing, without saying so, when the email is unknown, not confirmed, or inactive,
    /// so the page never shows who has an account.
    /// </summary>
    Task SendPasswordResetAsync(string email, CancellationToken cancellationToken);

    /// <summary>
    /// Returns true if the reset link is still valid. Used to show the form or an "expired" message.
    /// </summary>
    Task<bool> IsPasswordResetLinkValidAsync(int userId, string? token, CancellationToken cancellationToken);

    /// <summary>
    /// Sets a new password from a reset link. Logs out every device and emails a "password changed" notice.
    /// Fails when the link is wrong, expired, or used, or the password is too weak.
    /// </summary>
    Task<AccountResult> ResetPasswordAsync(int userId, string? token, string password, CancellationToken cancellationToken);

    /// <summary>
    /// Returns true when the Google client ID and secret are set, so the "Continue with Google" button can show.
    /// </summary>
    Task<bool> IsGoogleSignInEnabledAsync(CancellationToken cancellationToken);

    /// <summary>
    /// The settings for sending the browser to Google. Google comes back to returnUrl.
    /// </summary>
    AuthenticationProperties GetGoogleSignInProperties(string returnUrl);

    /// <summary>
    /// Finishes a Google login. The first time, links Google to the account with the same email. An unconfirmed account
    /// with that email goes to the Google user and loses its password. When no account has the email, an account is created
    /// (email already confirmed) only with createAccount; otherwise <see cref="AccountResult.RequiresGoogleRegistration"/> is true
    /// so the page can ask first. Only an email Google checked is used. Normal users are then signed in; admins get an emailed code
    /// (<see cref="AccountResult.RequiresTwoFactor"/>) unless this device was remembered. Deactivated accounts can't log in.
    /// </summary>
    Task<AccountResult> SignInWithGoogleAsync(bool createAccount, CancellationToken cancellationToken);

    /// <summary>
    /// The checked email from a Google login that is waiting for "Create account", or null when there is none
    /// (it times out after 5 minutes).
    /// </summary>
    Task<string?> GetPendingGoogleEmailAsync(CancellationToken cancellationToken);
}
