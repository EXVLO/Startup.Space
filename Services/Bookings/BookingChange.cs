namespace StartupLab.Services.Bookings;

/// <summary>
/// Result of a change to a booking.
/// </summary>
public enum BookingChange
{
    /// <summary>
    /// The change was saved.
    /// </summary>
    Saved,

    /// <summary>
    /// The booking doesn't exist.
    /// </summary>
    NotFound,

    /// <summary>
    /// The signed-in user is not the mentor or the user on this booking.
    /// </summary>
    NotAllowed,

    /// <summary>
    /// The person being booked is not an active mentor, or the user tried to book themselves.
    /// </summary>
    NotAMentor,

    /// <summary>
    /// The topic, time, duration, or meeting place is not usable.
    /// </summary>
    Invalid,

    /// <summary>
    /// The user or the mentor already has a confirmed session in that time.
    /// </summary>
    Overlaps,

    /// <summary>
    /// The booking is already declined, cancelled, or otherwise not open for this change.
    /// </summary>
    Closed
}
