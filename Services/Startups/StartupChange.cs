namespace StartupLab.Services.Startups;

/// <summary>
/// Result of a change to a startup or one of its parts.
/// </summary>
public enum StartupChange
{
    /// <summary>
    /// The change was saved.
    /// </summary>
    Saved,

    /// <summary>
    /// The startup, or the part being changed, doesn't exist.
    /// </summary>
    NotFound,

    /// <summary>
    /// The user may not make this change: they are not an active founder of the startup or an admin.
    /// </summary>
    NotAllowed
}
