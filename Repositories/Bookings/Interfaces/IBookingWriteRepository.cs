using StartupLab.Models.Entities;

namespace StartupLab.Repositories.Bookings.Interfaces;

/// <summary>
/// Adds and changes bookings. It does not decide who is allowed to.
/// </summary>
public interface IBookingWriteRepository
{
    /// <summary>
    /// Adds a requested booking and returns it with its new id. The end and duration are empty.
    /// </summary>
    Task<Booking> CreateAsync(int userId, int mentorId, string topic, string? description, DateTime startAt, CancellationToken cancellationToken);

    /// <summary>
    /// Accepts a requested booking: sets the time, duration, end, meeting place, and status confirmed.
    /// Returns false if it doesn't exist, isn't requested, or the mentor id doesn't match.
    /// </summary>
    Task<bool> AcceptAsync(int bookingId, int mentorId, DateTime startAt, DateTime endAt, int durationMinutes, string? meetingPlace, CancellationToken cancellationToken);

    /// <summary>
    /// Declines a requested booking. Returns false if it doesn't exist, isn't requested, or the mentor id doesn't match.
    /// </summary>
    Task<bool> DeclineAsync(int bookingId, int mentorId, string? reason, CancellationToken cancellationToken);

    /// <summary>
    /// Cancels a confirmed booking as the mentor. Returns false if it isn't that mentor's confirmed booking.
    /// </summary>
    Task<bool> CancelAsMentorAsync(int bookingId, int mentorId, CancellationToken cancellationToken);

    /// <summary>
    /// Cancels a requested or confirmed booking as the user who asked. Returns false if it isn't theirs or it's already closed.
    /// </summary>
    Task<bool> CancelAsUserAsync(int bookingId, int userId, CancellationToken cancellationToken);

    /// <summary>
    /// Changes the start, duration, and end of a requested or confirmed booking.
    /// Returns false if it doesn't exist, the mentor id doesn't match, or the booking is closed.
    /// </summary>
    Task<bool> ChangeScheduleAsync(int bookingId, int mentorId, DateTime startAt, DateTime endAt, int durationMinutes, CancellationToken cancellationToken);
}
