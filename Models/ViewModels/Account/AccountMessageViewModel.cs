namespace StartupLab.Models.ViewModels.Account;

/// <summary>
/// A short page with a title, a message, and an optional link, such as "Check your email".
/// </summary>
public class AccountMessageViewModel
{
    public string Title { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;

    public string? LinkText { get; set; }

    public string? LinkUrl { get; set; }
}
