using Microsoft.AspNetCore.Mvc;
using StartupLab.Controllers.Users;
using StartupLab.Services.Admin.Interfaces;
using StartupLab.Services.Startups;
using StartupLab.Services.Startups.Interfaces;

namespace StartupLab.Controllers.Admin;

/// <summary>
/// Every startup, active and archived. Editing uses the existing My Startups page. Route: <c>/Admin/Startups</c>.
/// </summary>
[Route("Admin/Startups")]
public class AdminStartupsController(IAdminService adminService, IStartupService startupService) : AdminController
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? search, int page, CancellationToken cancellationToken)
    {
        var model = await adminService.GetStartupsAsync(search, page, cancellationToken);
        return View("~/Views/Admin/Startups.cshtml", model);
    }

    [HttpPost("{startupId:int}/Archive")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Archive(int startupId, string? search, int page, CancellationToken cancellationToken) =>
        await Change(startupId, search, page, (userId, token) => startupService.DeactivateAsync(userId, startupId, token), "Startup archived.", cancellationToken);

    [HttpPost("{startupId:int}/Reactivate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reactivate(int startupId, string? search, int page, CancellationToken cancellationToken) =>
        await Change(startupId, search, page, (userId, token) => startupService.ActivateAsync(userId, startupId, token), "Startup reactivated.", cancellationToken);

    [HttpPost("{startupId:int}/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int startupId, string? search, int page, CancellationToken cancellationToken) =>
        await Change(startupId, search, page, (userId, token) => startupService.DeleteAsync(userId, startupId, token), "Startup deleted.", cancellationToken);

    private async Task<IActionResult> Change(int startupId, string? search, int page, Func<int, CancellationToken, Task<StartupChange>> change, string savedMessage, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var result = await change(userId, cancellationToken);
        if (result == StartupChange.Saved)
        {
            TempData["Message"] = savedMessage;
        }
        else if (result == StartupChange.NotAllowed)
        {
            TempData["Error"] = "You can't change that startup.";
        }
        else
        {
            TempData["Error"] = "That startup wasn't found.";
        }

        return RedirectToAction(nameof(Index), new { search, page });
    }
}
