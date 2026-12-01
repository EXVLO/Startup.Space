namespace StartupLab.Models.ViewModels.Founders;

/// <summary>
/// One founder in the Founders grid.
/// </summary>
public class FounderCardViewModel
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
}
