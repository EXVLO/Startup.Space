using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.Bookings;
using StartupLab.Repositories.Bookings.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Bookings.Interfaces;

namespace StartupLab.Services.Bookings;

/// <summary>
/// Implementation of <see cref="IBookingService"/>.
/// </summary>
public class BookingService(IBookingReadRepository bookingReadRepository, IBookingWriteRepository bookingWriteRepository, IUserReadRepository userReadRepository) : IBookingService
{
    public async Task<IReadOnlyList<BookingItemViewModel>> GetForUserAsync(int userId, CancellationToken cancellationToken)
    {
        var bookings = await bookingReadRepository.GetForUserAsync(userId, BookingRules.MaxList, cancellationToken);
        return bookings.Select(ToItem).ToList();
    }

    public async Task<IReadOnlyList<BookingItemViewModel>> GetForMentorAsync(int mentorId, CancellationToken cancellationToken)
    {
        var bookings = await bookingReadRepository.GetForMentorAsync(mentorId, BookingRules.MaxList, cancellationToken);
        return bookings.Select(ToItem).ToList();
    }

    public async Task<BookingItemViewModel?> GetAsync(int userId, int bookingId, CancellationToken cancellationToken)
    {
        var booking = await bookingReadRepository.GetByIdAsync(bookingId, cancellationToken);
        if (booking is null || (booking.UserId != userId && booking.MentorId != userId))
        {
            return null;
        }

        return ToItem(booking);
    }

    public async Task<BookingChange> RequestAsync(int userId, int mentorId, string topic, string? description, DateTime startAt, CancellationToken cancellationToken)
    {
        if (!TryText(topic, BookingRules.MaxTopicLength, required: true, out var cleanTopic)
            || !TryText(description, BookingRules.MaxDescriptionLength, required: false, out var cleanDescription)
            || !IsFutureUtc(startAt))
        {
            return BookingChange.Invalid;
        }

        if (userId == mentorId)
        {
            return BookingChange.NotAMentor;
        }

        var booker = await userReadRepository.GetByIdAsync(userId, cancellationToken);
        var mentor = await userReadRepository.GetByIdAsync(mentorId, cancellationToken);
        if (booker is not { IsActive: true })
        {
            return BookingChange.NotAllowed;
        }

        if (mentor is not { IsActive: true, IsMentor: true })
        {
            return BookingChange.NotAMentor;
        }

        await bookingWriteRepository.CreateAsync(userId, mentorId, cleanTopic!, cleanDescription, startAt, cancellationToken);
        return BookingChange.Saved;
    }

    public async Task<BookingChange> AcceptAsync(int mentorId, int bookingId, DateTime startAt, int durationMinutes, string? meetingPlace, CancellationToken cancellationToken)
    {
        var booking = await bookingReadRepository.GetByIdAsync(bookingId, cancellationToken);
        if (booking is null)
        {
            return BookingChange.NotFound;
        }

        if (booking.MentorId != mentorId)
        {
            return BookingChange.NotAllowed;
        }

        if (booking.Status != BookingStatus.Requested)
        {
            return BookingChange.Closed;
        }

        if (!TrySchedule(startAt, durationMinutes, out var end)
            || !TryText(meetingPlace, BookingRules.MaxMeetingPlaceLength, required: false, out var place))
        {
            return BookingChange.Invalid;
        }

        if (await OverlapsAsync(booking.UserId, booking.MentorId, startAt, end, booking.Id, cancellationToken))
        {
            return BookingChange.Overlaps;
        }

        return await bookingWriteRepository.AcceptAsync(bookingId, mentorId, startAt, end, durationMinutes, place, cancellationToken)
            ? BookingChange.Saved
            : BookingChange.Closed;
    }

    public async Task<BookingChange> DeclineAsync(int mentorId, int bookingId, string? reason, CancellationToken cancellationToken)
    {
        var booking = await bookingReadRepository.GetByIdAsync(bookingId, cancellationToken);
        if (booking is null)
        {
            return BookingChange.NotFound;
        }

        if (booking.MentorId != mentorId)
        {
            return BookingChange.NotAllowed;
        }

        if (booking.Status != BookingStatus.Requested)
        {
            return BookingChange.Closed;
        }

        if (!TryText(reason, BookingRules.MaxDeclineReasonLength, required: false, out var cleanReason))
        {
            return BookingChange.Invalid;
        }

        return await bookingWriteRepository.DeclineAsync(bookingId, mentorId, cleanReason, cancellationToken)
            ? BookingChange.Saved
            : BookingChange.Closed;
    }

    public async Task<BookingChange> CancelAsync(int userId, int bookingId, CancellationToken cancellationToken)
    {
        var booking = await bookingReadRepository.GetByIdAsync(bookingId, cancellationToken);
        if (booking is null)
        {
            return BookingChange.NotFound;
        }

        if (booking.Status is BookingStatus.Declined or BookingStatus.Cancelled)
        {
            return BookingChange.Closed;
        }

        if (booking.MentorId == userId)
        {
            if (booking.Status != BookingStatus.Confirmed)
            {
                return BookingChange.Closed;
            }

            return await bookingWriteRepository.CancelAsMentorAsync(bookingId, userId, cancellationToken)
                ? BookingChange.Saved
                : BookingChange.Closed;
        }

        if (booking.UserId == userId)
        {
            return await bookingWriteRepository.CancelAsUserAsync(bookingId, userId, cancellationToken)
                ? BookingChange.Saved
                : BookingChange.Closed;
        }

        return BookingChange.NotAllowed;
    }

    public async Task<BookingChange> ChangeScheduleAsync(int mentorId, int bookingId, DateTime startAt, int durationMinutes, CancellationToken cancellationToken)
    {
        var booking = await bookingReadRepository.GetByIdAsync(bookingId, cancellationToken);
        if (booking is null)
        {
            return BookingChange.NotFound;
        }

        if (booking.MentorId != mentorId)
        {
            return BookingChange.NotAllowed;
        }

        if (booking.Status is not (BookingStatus.Requested or BookingStatus.Confirmed))
        {
            return BookingChange.Closed;
        }

        if (!TrySchedule(startAt, durationMinutes, out var end))
        {
            return BookingChange.Invalid;
        }

        if (booking.Status == BookingStatus.Confirmed
            && await OverlapsAsync(booking.UserId, booking.MentorId, startAt, end, booking.Id, cancellationToken))
        {
            return BookingChange.Overlaps;
        }

        return await bookingWriteRepository.ChangeScheduleAsync(bookingId, mentorId, startAt, end, durationMinutes, cancellationToken)
            ? BookingChange.Saved
            : BookingChange.Closed;
    }

    private async Task<bool> OverlapsAsync(int userId, int mentorId, DateTime start, DateTime end, int bookingId, CancellationToken cancellationToken) =>
        await bookingReadRepository.OverlapsConfirmedAsync(mentorId, start, end, bookingId, cancellationToken)
        || await bookingReadRepository.OverlapsConfirmedAsync(userId, start, end, bookingId, cancellationToken);

    private static bool TrySchedule(DateTime startAt, int durationMinutes, out DateTime end)
    {
        end = default;
        if (!IsFutureUtc(startAt) || durationMinutes < BookingRules.MinDurationMinutes || durationMinutes > BookingRules.MaxDurationMinutes)
        {
            return false;
        }

        end = startAt.AddMinutes(durationMinutes);
        return true;
    }

    private static bool IsFutureUtc(DateTime startAt) =>
        startAt.Kind == DateTimeKind.Utc && startAt > DateTime.UtcNow;

    /// <summary>
    /// Trims text. A required value can't be blank. An optional blank value becomes null.
    /// </summary>
    private static bool TryText(string? value, int maxLength, bool required, out string? clean)
    {
        clean = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        if (required && clean is null)
        {
            return false;
        }

        return clean is null || clean.Length <= maxLength;
    }

    private static BookingItemViewModel ToItem(Booking booking) =>
        new()
        {
            Id = booking.Id,
            UserId = booking.UserId,
            UserName = PersonName(booking.User),
            MentorId = booking.MentorId,
            MentorName = PersonName(booking.Mentor),
            Topic = booking.Topic,
            Description = booking.Description,
            StartAt = booking.StartAt,
            EndAt = booking.EndAt,
            DurationMinutes = booking.DurationMinutes,
            Status = booking.Status,
            MeetingPlace = booking.MeetingPlace,
            DeclineReason = booking.DeclineReason
        };

    private static string PersonName(User? user)
    {
        if (user is null)
        {
            return string.Empty;
        }

        return string.IsNullOrWhiteSpace(user.Surname) ? user.Name : $"{user.Name} {user.Surname}";
    }
}
