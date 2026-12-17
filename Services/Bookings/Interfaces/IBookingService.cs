using StartupLab.Models.ViewModels.Bookings;

namespace StartupLab.Services.Bookings.Interfaces;

/// <summary>
/// Sessions between a user and a mentor. Each booking has one of each.
/// The user asks. The mentor accepts or declines, sets the duration, and can move or cancel a confirmed session.
/// </summary>
public interface IBookingService
{
    /// <summary>
    /// Gets the bookings this user asked for, soonest first. The list is empty when there are none.
    /// </summary>
    Task<IReadOnlyList<BookingItemViewModel>> GetForUserAsync(int userId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the bookings where this user is the mentor, soonest first. The list is empty when there are none.
    /// </summary>
    Task<IReadOnlyList<BookingItemViewModel>> GetForMentorAsync(int mentorId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets one booking, or null if it doesn't exist or the user is neither the person who asked nor the mentor.
    /// </summary>
    Task<BookingItemViewModel?> GetAsync(int userId, int bookingId, CancellationToken cancellationToken);

    /// <summary>
    /// Asks an active mentor for a session. The status is requested, and the duration is empty until the mentor sets it.
    /// </summary>
    Task<BookingChange> RequestAsync(int userId, int mentorId, string topic, string? description, DateTime startAt, CancellationToken cancellationToken);

    /// <summary>
    /// The mentor accepts a request, chooses the duration, and can move the start. A meeting place is a link or a room.
    /// </summary>
    Task<BookingChange> AcceptAsync(int mentorId, int bookingId, DateTime startAt, int durationMinutes, string? meetingPlace, CancellationToken cancellationToken);

    /// <summary>
    /// The mentor declines a request. The reason can be blank.
    /// </summary>
    Task<BookingChange> DeclineAsync(int mentorId, int bookingId, string? reason, CancellationToken cancellationToken);

    /// <summary>
    /// The mentor cancels a confirmed session, or the user who asked cancels a request or a confirmed session.
    /// </summary>
    Task<BookingChange> CancelAsync(int userId, int bookingId, CancellationToken cancellationToken);

    /// <summary>
    /// The mentor changes the start and the duration of a request or a confirmed session. The end is the start plus the duration.
    /// </summary>
    Task<BookingChange> ChangeScheduleAsync(int mentorId, int bookingId, DateTime startAt, int durationMinutes, CancellationToken cancellationToken);
}
