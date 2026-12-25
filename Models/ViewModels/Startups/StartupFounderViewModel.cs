namespace StartupLab.Models.ViewModels.Startups;

/// <summary>
/// One active team member of a startup, shown as "User - Role".
/// </summary>
public class StartupFounderViewModel
{
    public int UserId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Surname { get; init; }

    /// <summary>
    /// This person's role in the startup, for example CEO, or null when it has not been set.
    /// </summary>
    public string? Role { get; init; }

    /// <summary>
    /// True for the startup's creator, who manages the team, roles and archiving.
    /// </summary>
    public bool IsCreator { get; init; }

    /// <summary>
    /// True when the person's founder profile is public, so their name links to it.
    /// </summary>
    public bool IsPublic { get; init; }

    /// <summary>
    /// Key of the person's photo file, or null if they have none.
    /// </summary>
    public string? PhotoAddressKey { get; init; }
}
