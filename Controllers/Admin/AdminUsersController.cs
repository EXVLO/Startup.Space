using Microsoft.AspNetCore.Mvc;
using StartupLab.Controllers.Users;
using StartupLab.Services.Admin.Interfaces;

namespace StartupLab.Controllers.Admin;

/// <summary>
/// User accounts: roles, active or inactive, and delete. Route: <c>/Admin/Users</c>.
/// </summary>
[Route("Admin/Users")]
public class AdminUsersController(IAdminService adminService) : AdminController
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? search, int page, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int actorUserId)
        {
            return Redirect("/Login");
        }

        var model = await adminService.GetUsersAsync(actorUserId, search, page, cancellationToken);
        return View("~/Views/Admin/Users.cshtml", model);
    }

    [HttpPost("{userId:int}/Mentor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetMentor(int userId, bool isMentor, string? search, int page, CancellationToken cancellationToken)
    {
        SetResult(await adminService.SetMentorAsync(userId, isMentor, cancellationToken), isMentor ? "Mentor role added." : "Mentor role removed.");
        return Back(search, page);
    }

    [HttpPost("{userId:int}/Investor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetInvestor(int userId, bool isInvestor, string? search, int page, CancellationToken cancellationToken)
    {
        SetResult(await adminService.SetInvestorAsync(userId, isInvestor, cancellationToken), isInvestor ? "Investor role added." : "Investor role removed.");
        return Back(search, page);
    }

    [HttpPost("{userId:int}/User")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetUser(int userId, bool isUser, string? search, int page, CancellationToken cancellationToken)
    {
        SetResult(await adminService.SetUserAsync(userId, isUser, cancellationToken), isUser ? "Marked as a user. They are shown as a founder." : "No longer a user. They are hidden from the founders.");
        return Back(search, page);
    }

    [HttpPost("{userId:int}/Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetAdmin(int userId, bool isAdmin, string? search, int page, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int actorUserId)
        {
            return Redirect("/Login");
        }

        SetResult(await adminService.SetAdminAsync(actorUserId, userId, isAdmin, cancellationToken), isAdmin ? "Admin role added." : "Admin role removed.");
        return Back(search, page);
    }

    [HttpPost("{userId:int}/Activate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int userId, string? search, int page, CancellationToken cancellationToken)
    {
        SetResult(await adminService.ActivateAsync(userId, cancellationToken), "Account activated.");
        return Back(search, page);
    }

    [HttpPost("{userId:int}/Deactivate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int userId, string? search, int page, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int actorUserId)
        {
            return Redirect("/Login");
        }

        SetResult(await adminService.DeactivateAsync(actorUserId, userId, cancellationToken), "Account deactivated.");
        return Back(search, page);
    }

    [HttpPost("{userId:int}/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int userId, string? search, int page, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int actorUserId)
        {
            return Redirect("/Login");
        }

        SetResult(await adminService.DeleteAsync(actorUserId, userId, cancellationToken), "Account deleted.");
        return Back(search, page);
    }

    private IActionResult Back(string? search, int page) =>
        RedirectToAction(nameof(Index), new { search, page });
}
