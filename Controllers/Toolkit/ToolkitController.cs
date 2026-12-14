using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StartupLab.Controllers.Users;
using StartupLab.Services.Toolkit.Interfaces;
using StartupLab.Services.ToolkitChecklists.Interfaces;

namespace StartupLab.Controllers.Toolkit;

/// <summary>
/// Founders Toolkit pages: <c>/Toolkit</c>, <c>/Toolkit/Videos</c>, <c>/Toolkit/Documents</c>, <c>/Toolkit/Glossary</c>
/// and <c>/Toolkit/Pathway</c>. The pathway is the general checklist. <c>/Toolkit/Checklist</c> redirects there.
/// Every page needs a signed-in user (team decision for Q-ROLE-6).
/// </summary>
public class ToolkitController(IToolkitService toolkitService, IToolkitChecklistService checklistService) : Controller
{
    /// <summary>
    /// Sends visitors who aren't signed in to the login page before any Toolkit action runs.
    /// </summary>
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (CurrentUser.Id(User) is null)
        {
            context.Result = Redirect("/Login");
        }
    }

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

    [HttpGet]
    public IActionResult Checklist() => Redirect("/Toolkit/Pathway");

    [HttpGet]
    public async Task<IActionResult> Pathway(CancellationToken cancellationToken)
    {
        var model = await checklistService.GetChecklistAsync(CurrentUser.Id(User), cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ActionName("Pathway")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPathwayProgress(int toolkitChecklistId, bool isCompleted, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (!await checklistService.SetProgressAsync(userId, toolkitChecklistId, isCompleted, cancellationToken))
        {
            return NotFound();
        }

        return Redirect("/Toolkit/Pathway");
    }
}
