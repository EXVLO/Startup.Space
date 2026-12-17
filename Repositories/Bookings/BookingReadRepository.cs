using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using StartupLab.Data;
using StartupLab.Models.Entities;
using StartupLab.Repositories.Bookings.Interfaces;

namespace StartupLab.Repositories.Bookings;

/// <summary>
/// EF Core implementation of <see cref="IBookingReadRepository"/>.
/// </summary>
public class BookingReadRepository(ApplicationDbContext context) : IBookingReadRepository
{
    public async Task<Booking?> GetByIdAsync(int bookingId, CancellationToken cancellationToken) =>
        await context.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.Mentor)
            .AsSplitQuery()
            .SingleOrDefaultAsync(b => b.Id == bookingId, cancellationToken);

    public async Task<IReadOnlyList<Booking>> GetForUserAsync(int userId, int max, CancellationToken cancellationToken) =>
        await List(b => b.UserId == userId, max, cancellationToken);

    public async Task<IReadOnlyList<Booking>> GetForMentorAsync(int mentorId, int max, CancellationToken cancellationToken) =>
        await List(b => b.MentorId == mentorId, max, cancellationToken);

    public async Task<bool> OverlapsConfirmedAsync(int personId, DateTime start, DateTime end, int? excludeBookingId, CancellationToken cancellationToken) =>
        await context.Bookings
            .AsNoTracking()
            .AnyAsync(b =>
                b.Status == BookingStatus.Confirmed
                && b.EndAt != null
                && b.StartAt < end
                && b.EndAt > start
                && (b.UserId == personId || b.MentorId == personId)
                && (excludeBookingId == null || b.Id != excludeBookingId),
                cancellationToken);

    private async Task<IReadOnlyList<Booking>> List(Expression<Func<Booking, bool>> which, int max, CancellationToken cancellationToken) =>
        await context.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.Mentor)
            .AsSplitQuery()
            .Where(which)
            .OrderBy(b => b.StartAt)
            .ThenBy(b => b.Id)
            .Take(max)
            .ToListAsync(cancellationToken);
}
