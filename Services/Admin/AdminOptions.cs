namespace StartupLab.Services.Admin;

/// <summary>
/// The "Admin" settings.
/// </summary>
public class AdminOptions
{
    public const string SectionName = "Admin";

    /// <summary>
    /// The account that became the first admin. It is never shown as a founder, and it can't be deactivated or deleted.
    /// </summary>
    public string? BootstrapEmail { get; set; }

    /// <summary>
    /// <see cref="BootstrapEmail"/> in the upper-case form Identity stores, or null when it isn't set.
    /// </summary>
    public string? NormalizedBootstrapEmail =>
        string.IsNullOrWhiteSpace(BootstrapEmail) ? null : BootstrapEmail.Trim().ToUpperInvariant();
}
