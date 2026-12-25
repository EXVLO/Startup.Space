namespace StartupLab.Services.Admin;

/// <summary>
/// Result of an admin change to a user account.
/// </summary>
public enum AdminResult
{
    /// <summary>
    /// The change was saved.
    /// </summary>
    Saved,

    /// <summary>
    /// The user doesn't exist.
    /// </summary>
    NotFound,

    /// <summary>
    /// The change would remove the acting admin, the last active admin, or the bootstrap admin.
    /// </summary>
    NotAllowed
}
