using Microsoft.AspNetCore.Mvc;
using StartupLab.Services.Toolkit.Interfaces;

namespace StartupLab.Controllers.Toolkit;

/// <summary>
/// Founders Toolkit pages: <c>/Toolkit</c>, <c>/Toolkit/Videos</c>, <c>/Toolkit/Documents</c> and <c>/Toolkit/Glossary</c>.
/// Pathway (Q-TK-1) and Checklist (<c>ToolkitChecklistService</c>) are added by their own features.
/// </summary>
public class ToolkitController(IToolkitService toolkitService) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Videos(CancellationToken cancellationToken)
    {
        var model = await toolkitService.GetVideosAsync(cancellationToken);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Documents(CancellationToken cancellationToken)
    {
        var model = await toolkitService.GetDocumentsAsync(cancellationToken);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Glossary(CancellationToken cancellationToken)
    {
        var model = await toolkitService.GetGlossaryAsync(cancellationToken);
        return View(model);
    }
}
