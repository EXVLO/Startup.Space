namespace StartupLab.Models.ViewModels.Account;

/// <summary>
/// The form for the emailed login code.
/// </summary>
public class LoginCodeViewModel
{
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// True when the user ticked "Remember this device", so this browser skips the code for 30 days.
    /// </summary>
    public bool RememberDevice { get; set; }

    public IReadOnlyList<string> Errors { get; set; } = [];

    /// <summary>
    /// A note that is not an error, such as "We sent a new code".
    /// </summary>
    public string? Message { get; set; }
}
