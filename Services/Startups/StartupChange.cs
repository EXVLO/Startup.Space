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
    /// The user may not make this change: for content, they aren't an active team member or an admin;
    /// for the team, roles and archiving, they aren't the creator or an admin.
    /// </summary>
    NotAllowed,

    /// <summary>
    /// The uploaded file has the wrong type, is too big, or can't be read.
    /// </summary>
    InvalidFile,

    /// <summary>
    /// The link isn't an absolute http or https address.
    /// </summary>
    InvalidLink,

    /// <summary>
    /// The role is longer than <see cref="StartupRoles.MaxLength"/> characters.
    /// </summary>
    InvalidRole,

    /// <summary>
    /// The startup already has the most documents, links or team members allowed.
    /// </summary>
    LimitReached,

    /// <summary>
    /// No active user has that email.
    /// </summary>
    UserNotFound,

    /// <summary>
    /// The user is already on the startup's team.
    /// </summary>
    AlreadyMember,

    /// <summary>
    /// The creator can't leave or be removed; they have to give the creator role to someone else first.
    /// </summary>
    CreatorMustTransferFirst
}
