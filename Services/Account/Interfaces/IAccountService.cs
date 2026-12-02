namespace StartupLab.Services.Account.Interfaces;

/// <summary>
/// Registers a user, signs them in, and signs them out. Passwords stay in ASP.NET Core Identity.
/// </summary>
public interface IAccountService
{
    /// <summary>
    /// Creates an account and signs it in. Surname may be blank. Fails when name, email, or password is blank, the email is already used, or the password is too weak.
    /// </summary>
    Task<AccountResult> RegisterAsync(string name, string? surname, string email, string password, CancellationToken cancellationToken);

    /// <summary>
    /// Signs in with email and password. Fails when they do not match.
    /// When the password matches an inactive account, <see cref="AccountResult.CanActivate"/> is true and the user is not signed in.
    /// </summary>
    Task<AccountResult> LoginAsync(string email, string password, CancellationToken cancellationToken);

    /// <summary>
    /// Makes an inactive account active when the password is correct, then signs it in.
    /// An account that is already active is signed in.
    /// </summary>
    Task<AccountResult> ActivateAsync(string email, string password, CancellationToken cancellationToken);

    /// <summary>
    /// Signs the current user out.
    /// </summary>
    Task LogoutAsync(CancellationToken cancellationToken);
}
