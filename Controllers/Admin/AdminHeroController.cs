using Microsoft.AspNetCore.Mvc;
using StartupLab.Services.Community;
using StartupLab.Services.Community.Interfaces;

namespace StartupLab.Controllers.Admin;

/// <summary>
/// Chooses the startups and founders shown on the community page. Route: <c>/Admin/Hero</c>.
/// </summary>
[Route("Admin/Hero")]
public class AdminHeroController(IHeroService heroService) : AdminController
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = await heroService.GetChoicesAsync(cancellationToken);
        return View("~/Views/Admin/Hero.cshtml", model);
    }

    [HttpPost("Startups")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStartups(List<int>? startupIds, CancellationToken cancellationToken)
    {
        if (!await heroService.SetStartupsAsync(startupIds ?? [], cancellationToken))
        {
            TempData["Error"] = $"Choose at most {HeroService.MaxHeroes} startups.";
        }
        else
        {
            TempData["Message"] = "Hero startups saved.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Founders")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetFounders(List<int>? userIds, CancellationToken cancellationToken)
    {
        if (!await heroService.SetFoundersAsync(userIds ?? [], cancellationToken))
        {
            TempData["Error"] = $"Choose at most {HeroService.MaxHeroes} founders.";
        }
        else
        {
            TempData["Message"] = "Hero founders saved.";
        }

        return RedirectToAction(nameof(Index));
    }
}
