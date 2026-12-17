using StartupLab.Models.Entities;

namespace StartupLab.Models.ViewModels.Bookings;

/// <summary>
/// One booking, for the user who asked and for the mentor.
/// </summary>
public class BookingItemViewModel
{
    public int Id { get; init; }

    public int UserId { get; init; }

    public string UserName { get; init; } = string.Empty;

    public int MentorId { get; init; }

    public string MentorName { get; init; } = string.Empty;

    public string Topic { get; init; } = string.Empty;

    public string? Description { get; init; }

    /// <summary>
    /// When the session starts, in UTC.
    /// </summary>
    public DateTime StartAt { get; init; }

    /// <summary>
    /// When the session ends, in UTC. Empty until the mentor sets the duration.
    /// </summary>
    public DateTime? EndAt { get; init; }

    /// <summary>
    /// Length of the session in minutes. Empty until the mentor sets it.
    /// </summary>
    public int? DurationMinutes { get; init; }

    public BookingStatus Status { get; init; }

    /// <summary>
    /// A meeting link or a room. Empty until the mentor sets it.
    /// </summary>
    public string? MeetingPlace { get; init; }

    public string? DeclineReason { get; init; }
}
