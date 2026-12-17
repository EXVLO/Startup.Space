using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Repositories.Bookings.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Bookings;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="BookingService"/>.
/// </summary>
public class BookingServiceTest
{
    private readonly IBookingReadRepository bookings = Substitute.For<IBookingReadRepository>();
    private readonly IBookingWriteRepository bookingWrite = Substitute.For<IBookingWriteRepository>();
    private readonly IUserReadRepository users = Substitute.For<IUserReadRepository>();
    private readonly BookingService service;
    private readonly DateTime start = new(2027, 3, 1, 10, 0, 0, DateTimeKind.Utc);

    public BookingServiceTest()
    {
        service = new BookingService(bookings, bookingWrite, users);
    }

    [Fact]
    public async Task Request_SavesARequestWithoutADuration()
    {
        users.GetByIdAsync(4, Arg.Any<CancellationToken>()).Returns(new User { Id = 4, Name = "Ada", IsActive = true });
        users.GetByIdAsync(9, Arg.Any<CancellationToken>()).Returns(new User { Id = 9, Name = "Grace", IsActive = true, IsMentor = true });

        var result = await service.RequestAsync(4, 9, " Pitch ", "  ", start, CancellationToken.None);

        Assert.Equal(BookingChange.Saved, result);
        await bookingWrite.Received(1).CreateAsync(4, 9, "Pitch", null, start, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Request_RejectsABlankTopicAPastTimeAndBookingYourself()
    {
        Assert.Equal(BookingChange.Invalid, await service.RequestAsync(4, 9, "  ", null, start, CancellationToken.None));
        Assert.Equal(BookingChange.Invalid, await service.RequestAsync(4, 9, "Pitch", null, DateTime.UtcNow.AddMinutes(-5), CancellationToken.None));
        Assert.Equal(BookingChange.NotAMentor, await service.RequestAsync(4, 4, "Pitch", null, start, CancellationToken.None));
        await bookingWrite.DidNotReceiveWithAnyArgs().CreateAsync(0, 0, null!, null, default, CancellationToken.None);
    }

    [Fact]
    public async Task Request_RejectsSomeoneWhoIsNotAnActiveMentor()
    {
        users.GetByIdAsync(4, Arg.Any<CancellationToken>()).Returns(new User { Id = 4, IsActive = true });
        users.GetByIdAsync(9, Arg.Any<CancellationToken>()).Returns(new User { Id = 9, IsActive = true, IsMentor = false });

        Assert.Equal(BookingChange.NotAMentor, await service.RequestAsync(4, 9, "Pitch", null, start, CancellationToken.None));
    }

    [Fact]
    public async Task Accept_ConfirmsTheTimeAndDuration()
    {
        bookings.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(Requested());
        bookingWrite.AcceptAsync(3, 9, start, start.AddMinutes(30), 30, "Room 2", Arg.Any<CancellationToken>()).Returns(true);

        var result = await service.AcceptAsync(9, 3, start, 30, " Room 2 ", CancellationToken.None);

        Assert.Equal(BookingChange.Saved, result);
    }

    [Fact]
    public async Task Accept_IsOnlyForTheMentorAndOnlyWhileRequested()
    {
        bookings.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(Requested());

        Assert.Equal(BookingChange.NotAllowed, await service.AcceptAsync(4, 3, start, 30, null, CancellationToken.None));

        var declined = Requested();
        declined.Status = BookingStatus.Declined;
        bookings.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(declined);
        Assert.Equal(BookingChange.Closed, await service.AcceptAsync(9, 3, start, 30, null, CancellationToken.None));
    }

    [Fact]
    public async Task Accept_RejectsADurationOutsideTheLimitsAndAnOverlap()
    {
        bookings.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(Requested());

        Assert.Equal(BookingChange.Invalid, await service.AcceptAsync(9, 3, start, 10, null, CancellationToken.None));

        bookings.OverlapsConfirmedAsync(9, start, start.AddMinutes(30), 3, Arg.Any<CancellationToken>()).Returns(true);
        Assert.Equal(BookingChange.Overlaps, await service.AcceptAsync(9, 3, start, 30, null, CancellationToken.None));
        await bookingWrite.DidNotReceiveWithAnyArgs().AcceptAsync(0, 0, default, default, 0, null, CancellationToken.None);
    }

    [Fact]
    public async Task Decline_StoresTheReasonAndRejectsAConfirmedBooking()
    {
        bookings.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(Requested());
        bookingWrite.DeclineAsync(3, 9, "Away", Arg.Any<CancellationToken>()).Returns(true);

        Assert.Equal(BookingChange.Saved, await service.DeclineAsync(9, 3, " Away ", CancellationToken.None));

        bookings.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(Confirmed());
        Assert.Equal(BookingChange.Closed, await service.DeclineAsync(9, 3, null, CancellationToken.None));
    }

    [Fact]
    public async Task Cancel_LetsTheMentorCancelAConfirmedSessionAndTheUserCancelTheirOwn()
    {
        bookings.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(Confirmed());
        bookingWrite.CancelAsMentorAsync(3, 9, Arg.Any<CancellationToken>()).Returns(true);
        bookingWrite.CancelAsUserAsync(3, 4, Arg.Any<CancellationToken>()).Returns(true);

        Assert.Equal(BookingChange.Saved, await service.CancelAsync(9, 3, CancellationToken.None));
        Assert.Equal(BookingChange.Saved, await service.CancelAsync(4, 3, CancellationToken.None));
        Assert.Equal(BookingChange.NotAllowed, await service.CancelAsync(1, 3, CancellationToken.None));
    }

    [Fact]
    public async Task ChangeSchedule_MovesAConfirmedSessionAndChecksOverlap()
    {
        bookings.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(Confirmed());
        var moved = start.AddHours(2);
        bookingWrite.ChangeScheduleAsync(3, 9, moved, moved.AddMinutes(45), 45, Arg.Any<CancellationToken>()).Returns(true);

        Assert.Equal(BookingChange.Saved, await service.ChangeScheduleAsync(9, 3, moved, 45, CancellationToken.None));

        bookings.OverlapsConfirmedAsync(4, moved, moved.AddMinutes(45), 3, Arg.Any<CancellationToken>()).Returns(true);
        Assert.Equal(BookingChange.Overlaps, await service.ChangeScheduleAsync(9, 3, moved, 45, CancellationToken.None));
    }

    [Fact]
    public async Task ChangeSchedule_IsNotForTheUserWhoAsked()
    {
        bookings.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(Requested());

        Assert.Equal(BookingChange.NotAllowed, await service.ChangeScheduleAsync(4, 3, start, 30, CancellationToken.None));
    }

    [Fact]
    public async Task Get_HidesABookingFromAnyoneElse()
    {
        bookings.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(Requested());

        Assert.Null(await service.GetAsync(1, 3, CancellationToken.None));
        Assert.Equal("Pitch", (await service.GetAsync(4, 3, CancellationToken.None))!.Topic);
    }

    private Booking Requested() => new()
    {
        Id = 3,
        UserId = 4,
        MentorId = 9,
        Topic = "Pitch",
        StartAt = start,
        Status = BookingStatus.Requested,
        User = new User { Id = 4, Name = "Ada" },
        Mentor = new User { Id = 9, Name = "Grace" }
    };

    private Booking Confirmed()
    {
        var booking = Requested();
        booking.Status = BookingStatus.Confirmed;
        booking.DurationMinutes = 30;
        booking.EndAt = start.AddMinutes(30);
        return booking;
    }
}
