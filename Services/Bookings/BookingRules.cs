namespace StartupLab.Services.Bookings;

/// <summary>
/// Limits for a booking. Duration is chosen by the mentor.
/// </summary>
public static class BookingRules
{
    /// <summary>
    /// Shortest session, in minutes.
    /// </summary>
    public const int MinDurationMinutes = 15;

    /// <summary>
    /// Longest session, in minutes.
    /// </summary>
    public const int MaxDurationMinutes = 180;

    public const int MaxTopicLength = 200;

    public const int MaxDescriptionLength = 2000;

    public const int MaxMeetingPlaceLength = 500;

    public const int MaxDeclineReasonLength = 500;

    /// <summary>
    /// How many bookings one list returns.
    /// </summary>
    public const int MaxList = 100;
}
