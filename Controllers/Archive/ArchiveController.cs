using Microsoft.AspNetCore.Mvc;
using StartupLab.Models.ViewModels.Archive;
using StartupLab.Services.Archive.Interfaces;

namespace StartupLab.Controllers.Archive;

/// <summary>
/// The public Archive (<c>/Archive</c>): inactive startups, and inactive founders with <c>?tab=founders</c>.
/// </summary>
[Route("Archive")]
public class ArchiveController(IArchiveService archiveService) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? tab, string? search, int page, CancellationToken cancellationToken)
    {
        var archiveTab = string.Equals(tab, "founders", StringComparison.OrdinalIgnoreCase) ? ArchiveTab.Founders : ArchiveTab.Startups;
        var model = await archiveService.GetArchiveAsync(archiveTab, search, page, cancellationToken);
        return View(model);
    }
}
