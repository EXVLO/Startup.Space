using System.Globalization;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using StartupLab.Models.Entities;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Account.Interfaces;
using StartupLab.Services.Email;
using StartupLab.Services.Email.Interfaces;

namespace StartupLab.Services.Account;

/// <summary>
/// Implementation of <see cref="IAccountService"/>.
/// </summary>
public class AccountService(
    UserManager<User> userManager,
    SignInManager<User> signInManager,
    IUserWriteRepository userWriteRepository,
    IEmailQueue emailQueue,
    IOptions<EmailOptions> emailOptions,
    IMemoryCache cache) : IAccountService
{
    /// <summary>
    /// How long a user waits before the same kind of email is sent to them again.
    /// </summary>
    public static readonly TimeSpan EmailCooldown = TimeSpan.FromMinutes(1);

    /// <summary>
    /// The claim that says whether Google checked the email. Program.cs maps Google's "email_verified" to it.
    /// </summary>
    public const string GoogleEmailVerifiedClaim = "urn:google:email_verified";

    private const string WrongPassword = "Email or password is wrong.";
    private const string LoginExpired = "Your login timed out. Log in again.";

    public async Task<AccountResult> RegisterAsync(string name, string? surname, string email, string password, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        name = name.Trim();
        surname = surname?.Trim();
        email = email.Trim();
        if (name.Length == 0 || email.Length == 0 || string.IsNullOrEmpty(password))
        {
            return AccountResult.Failure("Name, email, and password are required.");
        }

        var user = new User
        {
            UserName = email,
            Email = email,
            Name = name,
            Surname = string.IsNullOrEmpty(surname) ? null : surname,
            DateCreated = DateTime.UtcNow,
            TwoFactorEnabled = true
        };

        var created = await userManager.CreateAsync(user, password);
        if (!created.Succeeded)
        {
            return new AccountResult(false, created.Errors.Select(error => error.Description).ToList());
        }

        StartCooldown("confirm", user.Id);
        await QueueEmailConfirmationAsync(user);
        return AccountResult.Success();
    }

    public async Task<AccountResult> LoginAsync(string email, string password, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        email = email.Trim();
        if (email.Length == 0 || string.IsNullOrEmpty(password))
        {
            return AccountResult.Failure("Email and password are required.");
        }

        var user = await userManager.FindByEmailAsync(email);
        if (user is null || !await userManager.CheckPasswordAsync(user, password))
        {
            return AccountResult.Failure(WrongPassword);
        }

        if (!user.IsActive)
        {
            return new AccountResult(false, ["This account is deactivated."], CanActivate: true);
        }

        return await SignInWithPasswordAsync(user, password);
    }

    public async Task<AccountResult> ActivateAsync(string email, string password, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        email = email.Trim();
        if (email.Length == 0 || string.IsNullOrEmpty(password))
        {
            return AccountResult.Failure("Email and password are required.");
        }

        var user = await userManager.FindByEmailAsync(email);
        if (user is null || !await userManager.CheckPasswordAsync(user, password))
        {
            return AccountResult.Failure(WrongPassword);
        }

        if (!user.IsActive && !await userWriteRepository.ActivateAsync(user.Id, cancellationToken))
        {
            return AccountResult.Failure("The account could not be activated.");
        }

        return await SignInWithPasswordAsync(user, password);
    }

    public async Task<bool> HasPendingLoginCodeAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return await signInManager.GetTwoFactorAuthenticationUserAsync() is not null;
    }

    public async Task<AccountResult> VerifyLoginCodeAsync(string code, bool rememberDevice, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        code = code.Replace(" ", string.Empty).Trim();
        if (code.Length == 0)
        {
            return AccountResult.Failure("Enter the code from the email.");
        }

        if (await signInManager.GetTwoFactorAuthenticationUserAsync() is null)
        {
            return AccountResult.Failure(LoginExpired);
        }

        var signedIn = await signInManager.TwoFactorSignInAsync(EmailCodeTokenProvider.ProviderName, code, isPersistent: false, rememberClient: rememberDevice);
        if (signedIn.Succeeded)
        {
            return AccountResult.Success();
        }

        return signedIn.IsLockedOut
            ? AccountResult.Failure("Too many wrong codes. Try again in a few minutes.")
            : AccountResult.Failure("The code is wrong or expired.");
    }

    public async Task<AccountResult> ResendLoginCodeAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await signInManager.GetTwoFactorAuthenticationUserAsync();
        if (user is null)
        {
            return AccountResult.Failure(LoginExpired);
        }

        if (!TryStartCooldown("login-code", user.Id))
        {
            return AccountResult.Failure("A code was sent less than a minute ago. Wait a moment and try again.");
        }

        await QueueLoginCodeAsync(user);
        return AccountResult.Success();
    }

    public async Task LogoutAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await signInManager.SignOutAsync();
    }

    public async Task<bool> ConfirmEmailAsync(int userId, string? token, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var decoded = DecodeToken(token);
        var user = await userManager.FindByIdAsync(userId.ToString(CultureInfo.InvariantCulture));
        if (user is null || decoded is null)
        {
            return false;
        }

        if (user.EmailConfirmed)
        {
            return true;
        }

        return (await userManager.ConfirmEmailAsync(user, decoded)).Succeeded;
    }

    public async Task ResendEmailConfirmationAsync(string email, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByEmailAsync(email.Trim());
        if (user is null || user.EmailConfirmed || !user.IsActive || !TryStartCooldown("confirm", user.Id))
        {
            return;
        }

        await QueueEmailConfirmationAsync(user);
    }

    public async Task SendPasswordResetAsync(string email, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByEmailAsync(email.Trim());
        if (user is null || !user.EmailConfirmed || !user.IsActive || !TryStartCooldown("reset", user.Id))
        {
            return;
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        emailQueue.Enqueue(AccountEmails.ResetPassword(user.Email!, user.Name, BuildLink("/ResetPassword", user.Id, token)));
    }

    public async Task<bool> IsPasswordResetLinkValidAsync(int userId, string? token, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var decoded = DecodeToken(token);
        var user = await userManager.FindByIdAsync(userId.ToString(CultureInfo.InvariantCulture));
        return user is { IsActive: true }
            && decoded is not null
            && await userManager.VerifyUserTokenAsync(user, userManager.Options.Tokens.PasswordResetTokenProvider, UserManager<User>.ResetPasswordTokenPurpose, decoded);
    }

    public async Task<AccountResult> ResetPasswordAsync(int userId, string? token, string password, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        const string invalidLink = "This link is wrong, expired, or already used. Ask for a new one.";
        if (string.IsNullOrEmpty(password))
        {
            return AccountResult.Failure("Enter a new password.");
        }

        var decoded = DecodeToken(token);
        var user = await userManager.FindByIdAsync(userId.ToString(CultureInfo.InvariantCulture));
        if (user is not { IsActive: true } || decoded is null)
        {
            return AccountResult.Failure(invalidLink);
        }

        // A successful reset changes the security stamp. That makes this link and every other open link stop working,
        // and the stamp check in Program.cs logs out the user's other devices within a minute.
        var reset = await userManager.ResetPasswordAsync(user, decoded, password);
        if (!reset.Succeeded)
        {
            return reset.Errors.Any(error => error.Code == nameof(IdentityErrorDescriber.InvalidToken))
                ? AccountResult.Failure(invalidLink)
                : new AccountResult(false, reset.Errors.Select(error => error.Description).ToList());
        }

        emailQueue.Enqueue(AccountEmails.PasswordChanged(user.Email!, user.Name));
        return AccountResult.Success();
    }

    public async Task<bool> IsGoogleSignInEnabledAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var schemes = await signInManager.GetExternalAuthenticationSchemesAsync();
        return schemes.Any(scheme => scheme.Name == GoogleDefaults.AuthenticationScheme);
    }

    public AuthenticationProperties GetGoogleSignInProperties(string returnUrl) =>
        signInManager.ConfigureExternalAuthenticationProperties(GoogleDefaults.AuthenticationScheme, returnUrl);

    public async Task<string?> GetPendingGoogleEmailAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var login = await signInManager.GetExternalLoginInfoAsync();
        return login is not null && login.LoginProvider == GoogleDefaults.AuthenticationScheme ? GoogleEmail(login) : null;
    }

    public async Task<AccountResult> SignInWithGoogleAsync(bool createAccount, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var login = await signInManager.GetExternalLoginInfoAsync();
        if (login is null || login.LoginProvider != GoogleDefaults.AuthenticationScheme)
        {
            return AccountResult.Failure("Google sign-in didn't finish. Try again.");
        }

        var user = await userManager.FindByLoginAsync(login.LoginProvider, login.ProviderKey);
        if (user is null)
        {
            var linked = await LinkOrCreateGoogleUserAsync(login, createAccount);
            if (linked.NeedsRegistration)
            {
                return AccountResult.GoogleRegistrationRequired();
            }

            if (linked.User is null)
            {
                return AccountResult.Failure(linked.Error!);
            }

            user = linked.User;
        }

        if (!user.IsActive)
        {
            return AccountResult.Failure("This account is deactivated. Log in with your email and password to activate it again.");
        }

        // Google already checked who this is, so normal users skip the emailed code. Admins still need it (or a remembered device).
        if (!user.TwoFactorEnabled)
        {
            await userManager.SetTwoFactorEnabledAsync(user, true);
        }

        var signedIn = await signInManager.ExternalLoginSignInAsync(login.LoginProvider, login.ProviderKey, isPersistent: false, bypassTwoFactor: !user.IsAdmin);
        if (signedIn.Succeeded)
        {
            return AccountResult.Success();
        }

        if (signedIn.RequiresTwoFactor)
        {
            StartCooldown("login-code", user.Id);
            await QueueLoginCodeAsync(user);
            return AccountResult.TwoFactorRequired();
        }

        return signedIn.IsLockedOut
            ? AccountResult.Failure("Too many wrong codes. Try again in a few minutes.")
            : AccountResult.Failure("Google sign-in didn't work for this account.");
    }

    /// <summary>
    /// The email Google sent, or null when it's missing or Google didn't check it.
    /// </summary>
    private static string? GoogleEmail(ExternalLoginInfo login)
    {
        var email = login.Principal.FindFirstValue(ClaimTypes.Email)?.Trim();
        var verified = string.Equals(login.Principal.FindFirstValue(GoogleEmailVerifiedClaim), "true", StringComparison.OrdinalIgnoreCase);
        return string.IsNullOrEmpty(email) || !verified ? null : email;
    }

    /// <summary>
    /// The first Google login: links Google to the account with the same email, or creates a new account when createAccount is true.
    /// Returns the user, a message to show when neither is possible, or NeedsRegistration when the user should be asked first.
    /// </summary>
    private async Task<(User? User, string? Error, bool NeedsRegistration)> LinkOrCreateGoogleUserAsync(ExternalLoginInfo login, bool createAccount)
    {
        var email = GoogleEmail(login);
        if (email is null)
        {
            return (null, "Your Google account has no checked email address, so it can't be used here. Register with email and password instead.", false);
        }

        var givenName = login.Principal.FindFirstValue(ClaimTypes.GivenName)?.Trim();
        var familyName = login.Principal.FindFirstValue(ClaimTypes.Surname)?.Trim();
        var name = !string.IsNullOrEmpty(givenName) ? givenName
            : login.Principal.FindFirstValue(ClaimTypes.Name)?.Trim() is { Length: > 0 } fullName ? fullName
            : email.Split('@')[0];
        var loginToAdd = new UserLoginInfo(login.LoginProvider, login.ProviderKey, "Google");

        var user = await userManager.FindByEmailAsync(email);
        if (user is null && !createAccount)
        {
            return (null, null, true);
        }

        if (user is null)
        {
            user = new User
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                Name = name,
                Surname = string.IsNullOrEmpty(familyName) ? null : familyName,
                DateCreated = DateTime.UtcNow,
                TwoFactorEnabled = true
            };

            var created = await userManager.CreateAsync(user);
            if (!created.Succeeded)
            {
                return (null, "We couldn't create your account. Try again.", false);
            }

            if (!(await userManager.AddLoginAsync(user, loginToAdd)).Succeeded)
            {
                await userManager.DeleteAsync(user);
                return (null, "We couldn't create your account. Try again.", false);
            }

            return (user, null, false);
        }

        if (!user.IsActive)
        {
            return (null, "This account is deactivated. Log in with your email and password to activate it again.", false);
        }

        var wasConfirmed = user.EmailConfirmed;
        if (!wasConfirmed)
        {
            // Whoever registered this email never proved they own it, and Google just proved this person does.
            // Their password is removed so only the owner can get in, and the account gets the Google name.
            if (await userManager.HasPasswordAsync(user))
            {
                await userManager.RemovePasswordAsync(user);
            }

            user.Name = name;
            user.Surname = string.IsNullOrEmpty(familyName) ? null : familyName;
            var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
            if (!(await userManager.ConfirmEmailAsync(user, token)).Succeeded)
            {
                return (null, "We couldn't link Google to your account. Try again.", false);
            }
        }

        if (!(await userManager.AddLoginAsync(user, loginToAdd)).Succeeded)
        {
            return (null, "We couldn't link Google to your account. Try again.", false);
        }

        if (wasConfirmed)
        {
            emailQueue.Enqueue(AccountEmails.GoogleLinked(user.Email!, user.Name));
        }

        return (user, null, false);
    }

    private async Task<AccountResult> SignInWithPasswordAsync(User user, string password)
    {
        // Every account needs the emailed code. Accounts from before 2FA get it switched on here, in case the migration missed them.
        if (!user.TwoFactorEnabled)
        {
            await userManager.SetTwoFactorEnabledAsync(user, true);
        }

        var signedIn = await signInManager.PasswordSignInAsync(user, password, isPersistent: false, lockoutOnFailure: false);
        if (signedIn.Succeeded)
        {
            return AccountResult.Success();
        }

        if (signedIn.RequiresTwoFactor)
        {
            StartCooldown("login-code", user.Id);
            await QueueLoginCodeAsync(user);
            return AccountResult.TwoFactorRequired();
        }

        if (signedIn.IsLockedOut)
        {
            return AccountResult.Failure("Too many wrong codes. Try again in a few minutes.");
        }

        if (signedIn.IsNotAllowed)
        {
            return new AccountResult(false, ["Confirm your email first. We sent you a link when you registered."], RequiresEmailConfirmation: true);
        }

        return AccountResult.Failure(WrongPassword);
    }

    private async Task QueueLoginCodeAsync(User user)
    {
        var code = await userManager.GenerateTwoFactorTokenAsync(user, EmailCodeTokenProvider.ProviderName);
        emailQueue.Enqueue(AccountEmails.LoginCode(user.Email!, user.Name, code));
    }

    private async Task QueueEmailConfirmationAsync(User user)
    {
        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        emailQueue.Enqueue(AccountEmails.ConfirmEmail(user.Email!, user.Name, BuildLink("/ConfirmEmail", user.Id, token)));
    }

    private string BuildLink(string path, int userId, string token)
    {
        var encoded = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        return $"{emailOptions.Value.LinkBaseUrl.TrimEnd('/')}{path}?userId={userId}&token={encoded}";
    }

    private static string? DecodeToken(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        try
        {
            return Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
        }
        catch (FormatException)
        {
            return null;
        }
    }

    private bool TryStartCooldown(string kind, int userId)
    {
        if (cache.TryGetValue(CooldownKey(kind, userId), out _))
        {
            return false;
        }

        StartCooldown(kind, userId);
        return true;
    }

    private void StartCooldown(string kind, int userId) => cache.Set(CooldownKey(kind, userId), true, EmailCooldown);

    private static string CooldownKey(string kind, int userId) => $"email-cooldown:{kind}:{userId}";
}
