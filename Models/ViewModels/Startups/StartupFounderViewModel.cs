namespace StartupLab.Models.ViewModels.Startups;

/// <summary>
/// One active founder on the startup details page ("Who did it").
/// </summary>
public class StartupFounderViewModel
{
    public int UserId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Surname { get; init; } = string.Empty;

    /// <summary>
    /// Key of the founder's photo file, or null if they have none.
    /// </summary>
    public string? PhotoAddressKey { get; init; }
}
