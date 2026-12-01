namespace StartupLab.Models.ViewModels.AboutUs;

/// <summary>
/// Data for the About Us page (<c>/AboutUs</c>): the first mentor cards.
/// </summary>
public class AboutUsViewModel
{
    /// <summary>
    /// The first mentors, sorted by name and surname. Empty when there are none.
    /// </summary>
    public IReadOnlyList<MentorCardViewModel> Mentors { get; init; } = [];

    /// <summary>
    /// True when there are more mentors than <see cref="Mentors"/> shows.
    /// </summary>
    public bool HasMoreMentors { get; init; }
}
