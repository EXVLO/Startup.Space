namespace StartupLab.Models.ViewModels.AboutUs;

/// <summary>
/// Data for the About Us page (<c>/AboutUs</c>): the intro text and the first mentor cards.
/// </summary>
public class AboutUsViewModel
{
    public string Title { get; init; } = "About Us";

    /// <summary>
    /// The intro text as HTML that is safe to show. Empty when the page has no text yet.
    /// </summary>
    public string ContentHtml { get; init; } = string.Empty;

    /// <summary>
    /// The first mentors, sorted by name and surname. Empty when there are none.
    /// </summary>
    public IReadOnlyList<MentorCardViewModel> Mentors { get; init; } = [];

    /// <summary>
    /// True when there are more mentors than <see cref="Mentors"/> shows.
    /// </summary>
    public bool HasMoreMentors { get; init; }
}
