using Microsoft.EntityFrameworkCore;
using StartupLab.Data;
using StartupLab.Models.Entities;
using StartupLab.Repositories.Bookings.Interfaces;

namespace StartupLab.Repositories.Bookings;

/// <summary>
/// EF Core implementation of <see cref="IBookingWriteRepository"/>.
/// </summary>
public class BookingWriteRepository(ApplicationDbContext context) : IBookingWriteRepository
{
    public async Task<Booking> CreateAsync(int userId, int mentorId, string topic, string? description, DateTime startAt, CancellationToken cancellationToken)
    {
        var booking = new Booking
        {
            UserId = userId,
            MentorId = mentorId,
            Topic = topic,
            Description = description,
            StartAt = startAt,
            Status = BookingStatus.Requested,
            DateCreated = DateTime.UtcNow
        };

        context.Bookings.Add(booking);
        await context.SaveChangesAsync(cancellationToken);
        return booking;
    }

    public async Task<bool> AcceptAsync(int bookingId, int mentorId, DateTime startAt, DateTime endAt, int durationMinutes, string? meetingPlace, CancellationToken cancellationToken) =>
        await context.Bookings
            .Where(b => b.Id == bookingId && b.MentorId == mentorId && b.Status == BookingStatus.Requested)
            .ExecuteUpdateAsync(s => s
                .SetProperty(b => b.Status, BookingStatus.Confirmed)
                .SetProperty(b => b.StartAt, startAt)
                .SetProperty(b => b.EndAt, endAt)
                .SetProperty(b => b.DurationMinutes, durationMinutes)
                .SetProperty(b => b.MeetingPlace, meetingPlace)
                .SetProperty(b => b.DateModified, DateTime.UtcNow),
                cancellationToken) > 0;

    public async Task<bool> DeclineAsync(int bookingId, int mentorId, string? reason, CancellationToken cancellationToken) =>
        await context.Bookings
            .Where(b => b.Id == bookingId && b.MentorId == mentorId && b.Status == BookingStatus.Requested)
            .ExecuteUpdateAsync(s => s
                .SetProperty(b => b.Status, BookingStatus.Declined)
                .SetProperty(b => b.DeclineReason, reason)
                .SetProperty(b => b.DateModified, DateTime.UtcNow),
                cancellationToken) > 0;

    public async Task<bool> CancelAsMentorAsync(int bookingId, int mentorId, CancellationToken cancellationToken) =>
        await context.Bookings
            .Where(b => b.Id == bookingId && b.MentorId == mentorId && b.Status == BookingStatus.Confirmed)
            .ExecuteUpdateAsync(s => s
                .SetProperty(b => b.Status, BookingStatus.Cancelled)
                .SetProperty(b => b.DateModified, DateTime.UtcNow),
                cancellationToken) > 0;

    public async Task<bool> CancelAsUserAsync(int bookingId, int userId, CancellationToken cancellationToken) =>
        await context.Bookings
            .Where(b => b.Id == bookingId && b.UserId == userId && (b.Status == BookingStatus.Requested || b.Status == BookingStatus.Confirmed))
            .ExecuteUpdateAsync(s => s
                .SetProperty(b => b.Status, BookingStatus.Cancelled)
                .SetProperty(b => b.DateModified, DateTime.UtcNow),
                cancellationToken) > 0;

    public async Task<bool> ChangeScheduleAsync(int bookingId, int mentorId, DateTime startAt, DateTime endAt, int durationMinutes, CancellationToken cancellationToken) =>
        await context.Bookings
            .Where(b => b.Id == bookingId && b.MentorId == mentorId && (b.Status == BookingStatus.Requested || b.Status == BookingStatus.Confirmed))
            .ExecuteUpdateAsync(s => s
                .SetProperty(b => b.StartAt, startAt)
                .SetProperty(b => b.EndAt, endAt)
                .SetProperty(b => b.DurationMinutes, durationMinutes)
                .SetProperty(b => b.DateModified, DateTime.UtcNow),
                cancellationToken) > 0;
}
