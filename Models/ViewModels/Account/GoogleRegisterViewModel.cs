namespace StartupLab.Models.ViewModels.Account;

/// <summary>
/// Asks before a Google login from the Login page creates a new account.
/// </summary>
public class GoogleRegisterViewModel
{
    /// <summary>
    /// The email Google sent. Shown only; the account always uses the email from Google.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    public bool AgreeToPrivacyPolicy { get; set; }

    public IReadOnlyList<string> Errors { get; set; } = [];
}
