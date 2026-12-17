namespace StartupLab.Models.Entities;

/// <summary>
/// Where a booking stands. The words are stored in the database.
/// </summary>
public enum BookingStatus
{
    /// <summary>
    /// The user asked for the session. The mentor has not answered yet.
    /// </summary>
    Requested,

    /// <summary>
    /// The mentor accepted the session.
    /// </summary>
    Confirmed,

    /// <summary>
    /// The mentor turned the request down.
    /// </summary>
    Declined,

    /// <summary>
    /// The user or the mentor called the session off.
    /// </summary>
    Cancelled
}
