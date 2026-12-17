using Microsoft.AspNetCore.Mvc;
using StartupLab.Services.Community.Interfaces;

namespace StartupLab.Controllers.Community;

/// <summary>
/// The community page: highlighted startups and founders, with links to the full lists. Route: <c>/Community</c>.
/// </summary>
[Route("Community")]
public class CommunityController(IHeroService heroService) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = await heroService.GetCommunityAsync(cancellationToken);
        return View("~/Views/Community/Index.cshtml", model);
    }
}
