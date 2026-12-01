using StartupLab.Models.ViewModels.Startups;

namespace StartupLab.Models.ViewModels.Founders;

/// <summary>
/// Data for the founder details page (<c>/Founders/{id}</c>).
/// </summary>
public class FounderDetailsViewModel
{
    public int UserId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Surname { get; init; } = string.Empty;

    public string? Description { get; init; }

    /// <summary>
    /// Key of the founder's photo file, or null if they have none.
    /// </summary>
    public string? PhotoAddressKey { get; init; }

    /// <summary>
    /// True if an admin gave this user the mentor role.
    /// </summary>
    public bool IsMentor { get; init; }

    /// <summary>
    /// The founder's first active startups, sorted by name. Empty when they have none.
    /// </summary>
    public IReadOnlyList<StartupCardViewModel> Startups { get; init; } = [];

    /// <summary>
    /// True when the founder has more active startups than <see cref="Startups"/> shows.
    /// </summary>
    public bool HasMoreStartups { get; init; }

    /// <summary>
    /// The founder's experience entries, oldest first. Empty when they have none.
    /// </summary>
    public IReadOnlyList<FounderExperienceViewModel> Experiences { get; init; } = [];

    /// <summary>
    /// True when contacts may be shown, which is only to signed-in users (Q-FD-6).
    /// </summary>
    public bool CanSeeContacts { get; init; }

    /// <summary>
    /// The founder's contacts. Always empty when <see cref="CanSeeContacts"/> is false.
    /// </summary>
    public IReadOnlyList<string> Contacts { get; init; } = [];
}
