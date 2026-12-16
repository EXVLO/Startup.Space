namespace StartupLab.Services.Account;

/// <summary>
/// Whether an account action worked, and the messages to show when it did not.
/// </summary>
public sealed record AccountResult(
    bool Succeeded,
    IReadOnlyList<string> Errors,
    bool CanActivate = false,
    bool RequiresTwoFactor = false,
    bool RequiresEmailConfirmation = false,
    bool RequiresGoogleRegistration = false)
{
    /// <summary>
    /// The action worked.
    /// </summary>
    public static AccountResult Success() => new(true, []);

    /// <summary>
    /// The action failed, with messages safe to show on the page.
    /// </summary>
    public static AccountResult Failure(params string[] errors) => new(false, errors);

    /// <summary>
    /// The password was right and a login code was emailed. The user is not signed in until they enter it.
    /// </summary>
    public static AccountResult TwoFactorRequired() => new(false, [], RequiresTwoFactor: true);

    /// <summary>
    /// Google sign-in worked, but no account has that email yet. The user is asked before one is created.
    /// </summary>
    public static AccountResult GoogleRegistrationRequired() => new(false, [], RequiresGoogleRegistration: true);
}
