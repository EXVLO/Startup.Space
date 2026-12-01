using Microsoft.AspNetCore.Mvc;
using StartupLab.Controllers.Users;
using StartupLab.Services.Startups.Interfaces;

namespace StartupLab.Controllers.Startups;

/// <summary>
/// The public startup pages: the list (<c>/Startups</c>) and one startup (<c>/Startups/{id}</c>).
/// Creating and editing come with My Startups (Q-PR-2).
/// </summary>
[Route("Startups")]
public class StartupsController(IStartupService startupService) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? search, int? categoryId, int? founderId, int page, CancellationToken cancellationToken)
    {
        var model = await startupService.GetStartupsPageAsync(search, categoryId, founderId, page, cancellationToken);
        return View(model);
    }

    [HttpGet("{startupId:int}")]
    public async Task<IActionResult> Details(int startupId, CancellationToken cancellationToken)
    {
        var model = await startupService.GetDetailsAsync(startupId, CurrentUser.Id(User), cancellationToken);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }
}
