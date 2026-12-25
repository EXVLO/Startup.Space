using StartupLab.Models.ViewModels.AboutUs;

namespace StartupLab.Models.ViewModels.Bookings;

/// <summary>
/// The booking page: the user's own requests, the mentor's incoming requests, and the mentors they can ask.
/// </summary>
public class BookingPageViewModel
{
    public bool IsMentor { get; init; }

    /// <summary>
    /// Sessions this user asked for.
    /// </summary>
    public IReadOnlyList<BookingItemViewModel> Mine { get; init; } = [];

    /// <summary>
    /// Sessions where this user is the mentor.
    /// </summary>
    public IReadOnlyList<BookingItemViewModel> Incoming { get; init; } = [];

    /// <summary>
    /// The mentors this user can ask, shown as cards. The user themselves is left out.
    /// </summary>
    public IReadOnlyList<MentorCardViewModel> Mentors { get; init; } = [];

    /// <summary>
    /// The mentor whose card was chosen, so the request form is open for them. Null shows only the cards.
    /// </summary>
    public MentorCardViewModel? SelectedMentor { get; init; }
}
