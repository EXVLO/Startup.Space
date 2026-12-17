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

    public IReadOnlyList<MentorCardViewModel> Mentors { get; init; } = [];
}
