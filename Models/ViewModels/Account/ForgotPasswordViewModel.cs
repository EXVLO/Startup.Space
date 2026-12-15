namespace StartupLab.Models.ViewModels.Account;

/// <summary>
/// The form that asks for a password reset link.
/// </summary>
public class ForgotPasswordViewModel
{
    public string Email { get; set; } = string.Empty;
}
