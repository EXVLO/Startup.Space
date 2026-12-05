using Microsoft.AspNetCore.Mvc;
using StartupLab.Controllers.Users;
using StartupLab.Services.Startups.Interfaces;

namespace StartupLab.Controllers.Startups;

/// <summary>
/// The public startup pages: the list (<c>/Startups</c>), one startup (<c>/Startups/{id}</c>), its cover photo
/// and its document downloads. Creating and editing are on My Startups.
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

    [HttpGet("{startupId:int}/Cover")]
    public async Task<IActionResult> Cover(int startupId, CancellationToken cancellationToken)
    {
        var file = await startupService.GetCoverAsync(startupId, cancellationToken);
        if (file is null)
        {
            return NotFound();
        }

        return File(file.Content, file.ContentType);
    }

    [HttpGet("{startupId:int}/Documents/{documentId:int}")]
    public async Task<IActionResult> Document(int startupId, int documentId, CancellationToken cancellationToken)
    {
        var file = await startupService.GetDocumentAsync(startupId, documentId, cancellationToken);
        if (file is null)
        {
            return NotFound();
        }

        return File(file.Content, file.ContentType, file.DownloadName);
    }
}
