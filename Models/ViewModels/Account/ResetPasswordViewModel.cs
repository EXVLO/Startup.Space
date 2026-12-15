namespace StartupLab.Models.ViewModels.Account;

/// <summary>
/// The form that sets a new password from a reset link.
/// </summary>
public class ResetPasswordViewModel
{
    public int UserId { get; set; }

    /// <summary>
    /// The token from the reset link, sent back with the form.
    /// </summary>
    public string Token { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string RepeatPassword { get; set; } = string.Empty;

    public IReadOnlyList<string> Errors { get; set; } = [];
}
