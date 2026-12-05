using Microsoft.AspNetCore.Mvc;
using StartupLab.Controllers.Users;
using StartupLab.Services.StartupChecklists.Interfaces;
using StartupLab.Services.Startups;
using StartupLab.Services.Startups.Interfaces;

namespace StartupLab.Controllers.Startups;

/// <summary>
/// The public startup pages: the list (<c>/Startups</c>), one startup (<c>/Startups/{id}</c>), its cover photo
/// and its document downloads. The startup checklist is on the startup page too, but only for its team and admins.
/// Creating and editing are on My Startups.
/// </summary>
[Route("Startups")]
public class StartupsController(IStartupService startupService, IStartupChecklistService checklistService) : Controller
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
        var userId = CurrentUser.Id(User);
        var model = await startupService.GetDetailsAsync(startupId, userId, cancellationToken);
        if (model is null)
        {
            return NotFound();
        }

        // The checklist is private: GetChecklistAsync returns null for anyone outside the team who isn't an admin.
        if (userId is int id)
        {
            model.Checklist = await checklistService.GetChecklistAsync(id, startupId, cancellationToken);
        }

        return View(model);
    }

    [HttpPost("{startupId:int}/Checklist")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetChecklistProgress(int startupId, int startupChecklistId, bool isCompleted, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        return await checklistService.SetProgressAsync(userId, startupId, startupChecklistId, isCompleted, cancellationToken) switch
        {
            StartupChange.Saved => Redirect($"/Startups/{startupId}#checklist"),
            StartupChange.NotAllowed => StatusCode(StatusCodes.Status403Forbidden),
            _ => NotFound()
        };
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
