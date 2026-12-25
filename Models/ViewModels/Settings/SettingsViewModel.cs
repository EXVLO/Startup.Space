namespace StartupLab.Models.ViewModels.Settings;

/// <summary>
/// The signed-in user's settings page.
/// </summary>
public class SettingsViewModel
{
    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Surname { get; set; } = string.Empty;

    public string? Email { get; set; }

    public bool IsActive { get; set; }

    /// <summary>
    /// True if an admin gave this user the mentor role.
    /// </summary>
    public bool IsMentor { get; set; }

    /// <summary>
    /// True when the user has a profile photo, shown from <c>/Profile/Photo</c>.
    /// </summary>
    public bool HasPhoto { get; set; }

    /// <summary>
    /// When the account was created (UTC).
    /// </summary>
    public DateTime DateCreated { get; set; }
}
