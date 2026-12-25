using Microsoft.AspNetCore.Mvc;
using StartupLab.Controllers.Users;
using StartupLab.Models.ViewModels.Bookings;
using StartupLab.Services.Bookings;
using StartupLab.Services.Bookings.Interfaces;
using StartupLab.Services.Mentors.Interfaces;
using StartupLab.Services.Users.Interfaces;

namespace StartupLab.Controllers.Bookings;

/// <summary>
/// Booking pages: ask a mentor for a session, and, for mentors, answer those requests. Route: <c>/Booking</c>.
/// </summary>
[Route("Booking")]
public class BookingController(IBookingService bookingService, IMentorService mentorService, IUserService userService) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(int? mentorId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        return View("~/Views/Booking/Index.cshtml", await PageAsync(userId, mentorId, cancellationToken));
    }

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestSession(int mentorId, string? topic, string? description, string? startAt, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (!TryUtc(startAt, out var start))
        {
            TempData["Error"] = "Choose a start time.";
            return Redirect($"/Booking?mentorId={mentorId}#ask");
        }

        var result = await bookingService.RequestAsync(userId, mentorId, topic ?? string.Empty, description, start, cancellationToken);
        SetResult(result, "Request sent.");
        return Redirect(result == BookingChange.Saved ? "/Booking#mine" : $"/Booking?mentorId={mentorId}#ask");
    }

    [HttpPost("{bookingId:int}/Accept")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Accept(int bookingId, string? startAt, int durationMinutes, string? meetingPlace, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (!TryUtc(startAt, out var start))
        {
            TempData["Error"] = "Choose a start time.";
            return Redirect("/Booking#mine");
        }

        var result = await bookingService.AcceptAsync(userId, bookingId, start, durationMinutes, meetingPlace, cancellationToken);
        SetResult(result, "Session confirmed.");
        return Redirect("/Booking#mine");
    }

    [HttpPost("{bookingId:int}/Decline")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Decline(int bookingId, string? reason, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var result = await bookingService.DeclineAsync(userId, bookingId, reason, cancellationToken);
        SetResult(result, "Request declined.");
        return Redirect("/Booking#mine");
    }

    [HttpPost("{bookingId:int}/Cancel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int bookingId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var result = await bookingService.CancelAsync(userId, bookingId, cancellationToken);
        SetResult(result, "Session cancelled.");
        return Redirect("/Booking");
    }

    [HttpPost("{bookingId:int}/Schedule")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeSchedule(int bookingId, string? startAt, int durationMinutes, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (!TryUtc(startAt, out var start))
        {
            TempData["Error"] = "Choose a start time.";
            return Redirect("/Booking#mine");
        }

        var result = await bookingService.ChangeScheduleAsync(userId, bookingId, start, durationMinutes, cancellationToken);
        SetResult(result, "Time updated.");
        return Redirect("/Booking#mine");
    }

    private async Task<BookingPageViewModel> PageAsync(int userId, int? mentorId, CancellationToken cancellationToken)
    {
        var profile = await userService.GetProfileAsync(userId, cancellationToken);
        var mentors = (await mentorService.GetMentorsAsync(cancellationToken))
            .Where(m => m.UserId != userId)
            .ToList();
        return new BookingPageViewModel
        {
            IsMentor = profile is { IsActive: true, IsMentor: true },
            Mine = await bookingService.GetForUserAsync(userId, cancellationToken),
            Incoming = await bookingService.GetForMentorAsync(userId, cancellationToken),
            Mentors = mentors,
            SelectedMentor = mentors.FirstOrDefault(m => m.UserId == mentorId)
        };
    }

    /// <summary>
    /// The form sends a time with no time zone. It is read as the server's local time and stored in UTC.
    /// </summary>
    private static bool TryUtc(string? value, out DateTime utc)
    {
        utc = default;
        if (!DateTime.TryParse(value, out var parsed))
        {
            return false;
        }

        utc = DateTime.SpecifyKind(parsed, DateTimeKind.Local).ToUniversalTime();
        return true;
    }

    private void SetResult(BookingChange result, string saved)
    {
        if (result == BookingChange.Saved)
        {
            TempData["Message"] = saved;
            return;
        }

        TempData["Error"] = result switch
        {
            BookingChange.NotAMentor => "Choose an active mentor. You can't book yourself.",
            BookingChange.Invalid => "Check the topic, the time, and the length. A session is 15 to 180 minutes and has to start in the future.",
            BookingChange.Overlaps => "That time overlaps a confirmed session.",
            BookingChange.Closed => "That session can no longer be changed.",
            BookingChange.NotAllowed => "You can't change that session.",
            _ => "That session wasn't found."
        };
    }
}
