using StartupLab.Models.Entities;

namespace StartupLab.Repositories.Bookings.Interfaces;

/// <summary>
/// Reads bookings. Results are not tracked, so changing them saves nothing.
/// </summary>
public interface IBookingReadRepository
{
    /// <summary>
    /// Gets a booking with the user and the mentor, or null if not found.
    /// </summary>
    Task<Booking?> GetByIdAsync(int bookingId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets up to <paramref name="max"/> bookings the user asked for, soonest first.
    /// </summary>
    Task<IReadOnlyList<Booking>> GetForUserAsync(int userId, int max, CancellationToken cancellationToken);

    /// <summary>
    /// Gets up to <paramref name="max"/> bookings where the user is the mentor, soonest first.
    /// </summary>
    Task<IReadOnlyList<Booking>> GetForMentorAsync(int mentorId, int max, CancellationToken cancellationToken);

    /// <summary>
    /// True when the person already has a confirmed session that overlaps <paramref name="start"/> and <paramref name="end"/>.
    /// The person can be either the user or the mentor on that session.
    /// </summary>
    Task<bool> OverlapsConfirmedAsync(int personId, DateTime start, DateTime end, int? excludeBookingId, CancellationToken cancellationToken);
}
