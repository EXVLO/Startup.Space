namespace StartupLab.Models.ViewModels.Account;

/// <summary>
/// The login form.
/// </summary>
public class LoginViewModel
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public IReadOnlyList<string> Errors { get; set; } = [];

    /// <summary>
    /// True when the password matched an inactive account, so the page can offer to activate it.
    /// </summary>
    public bool CanActivate { get; set; }

    /// <summary>
    /// True when the password matched but the email is not confirmed yet, so the page can offer a new link.
    /// </summary>
    public bool RequiresEmailConfirmation { get; set; }

    /// <summary>
    /// True when Google sign-in is set up, so the page shows "Continue with Google".
    /// </summary>
    public bool GoogleSignInEnabled { get; set; }
}
