using Microsoft.AspNetCore.Mvc;
using StartupLab.Controllers.Users;
using StartupLab.Services.Founders.Interfaces;

namespace StartupLab.Controllers.Founders;

/// <summary>
/// The public founder pages: the list (<c>/Founders</c>) and one founder (<c>/Founders/{id}</c>).
/// </summary>
[Route("Founders")]
public class FoundersController(IFounderService founderService) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? search, int page, CancellationToken cancellationToken)
    {
        var model = await founderService.GetFoundersPageAsync(search, page, cancellationToken);
        return View(model);
    }

    [HttpGet("{userId:int}")]
    public async Task<IActionResult> Details(int userId, CancellationToken cancellationToken)
    {
        var model = await founderService.GetDetailsAsync(userId, CurrentUser.Id(User) is not null, cancellationToken);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }
}
