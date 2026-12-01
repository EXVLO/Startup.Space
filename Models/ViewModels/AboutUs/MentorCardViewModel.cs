namespace StartupLab.Models.ViewModels.AboutUs;

/// <summary>
/// One mentor card on About Us and the Team page. The Landing page's "Meet the Crew" can use it too.
/// </summary>
public class MentorCardViewModel
{
    public int UserId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Surname { get; init; } = string.Empty;

    public string? Description { get; init; }

    /// <summary>
    /// Key of the mentor's photo file, or null if they have none.
    /// </summary>
    public string? PhotoAddressKey { get; init; }
}
