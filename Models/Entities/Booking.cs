namespace StartupLab.Models.Entities;

/// <summary>
/// One session between a user and a mentor. Each booking has exactly one of each.
/// </summary>
public class Booking
{
    public int Id { get; set; }

    /// <summary>
    /// The user who asked for the session.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// The mentor being booked. A user with <see cref="User.IsMentor"/>.
    /// </summary>
    public int MentorId { get; set; }

    public string Topic { get; set; } = string.Empty;

    public string? Description { get; set; }

    /// <summary>
    /// When the session starts, in UTC.
    /// </summary>
    public DateTime StartAt { get; set; }

    /// <summary>
    /// When the session ends, in UTC. Empty until the mentor sets the duration.
    /// </summary>
    public DateTime? EndAt { get; set; }

    /// <summary>
    /// Length of the session in minutes. Empty until the mentor sets it.
    /// </summary>
    public int? DurationMinutes { get; set; }

    public BookingStatus Status { get; set; } = BookingStatus.Requested;

    /// <summary>
    /// Where the session happens: a meeting link or a room. The mentor sets it.
    /// </summary>
    public string? MeetingPlace { get; set; }

    /// <summary>
    /// Why the mentor declined, when they gave a reason.
    /// </summary>
    public string? DeclineReason { get; set; }

    public DateTime DateCreated { get; set; }

    public DateTime? DateModified { get; set; }

    public User User { get; set; } = null!;

    public User Mentor { get; set; } = null!;
}
