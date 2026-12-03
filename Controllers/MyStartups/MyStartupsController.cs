using Microsoft.AspNetCore.Mvc;
using StartupLab.Controllers.Users;
using StartupLab.Models.ViewModels.Startups;
using StartupLab.Services.StartupChecklists.Interfaces;
using StartupLab.Services.Startups;
using StartupLab.Services.Startups.Interfaces;

namespace StartupLab.Controllers.MyStartups;

/// <summary>
/// The signed-in user's startups: the list, creating and editing a startup, archiving or reactivating it,
/// and its checklist. Route: /MyStartups. Photos, videos and documents wait for file storage (Q-DATA-2).
/// </summary>
[Route("MyStartups")]
public class MyStartupsController(IStartupService startupService, IStartupChecklistService checklistService) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? search, int? categoryId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var model = await startupService.GetMyStartupsAsync(userId, search, categoryId, cancellationToken);
        return View(model);
    }

    [HttpGet("New")]
    public async Task<IActionResult> New(CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var model = await startupService.GetFormAsync(userId, null, cancellationToken);
        return View("Form", model);
    }

    [HttpPost("New")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> New(StartupFormViewModel model, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (!ModelState.IsValid)
        {
            return await ShowFormAgainAsync(userId, model, cancellationToken);
        }

        var startupId = await startupService.CreateAsync(userId, model.Name!, model.Description, null, cancellationToken);
        if (startupId is not int id)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        await startupService.SetCategoriesAsync(userId, id, model.CategoryIds, cancellationToken);
        return Redirect($"/Startups/{id}");
    }

    [HttpGet("{startupId:int}/Edit")]
    public async Task<IActionResult> Edit(int startupId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var model = await startupService.GetFormAsync(userId, startupId, cancellationToken);
        if (model is null)
        {
            return NotFound();
        }

        return View("Form", model);
    }

    [HttpPost("{startupId:int}/Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int startupId, StartupFormViewModel model, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        model.StartupId = startupId;
        if (!ModelState.IsValid)
        {
            return await ShowFormAgainAsync(userId, model, cancellationToken);
        }

        var result = await startupService.UpdateAsync(userId, startupId, model.Name!, model.Description, cancellationToken);
        if (result == StartupChange.Saved)
        {
            result = await startupService.SetCategoriesAsync(userId, startupId, model.CategoryIds, cancellationToken);
        }

        return ToResponse(result, $"/Startups/{startupId}");
    }

    [HttpPost("{startupId:int}/Archive")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Archive(int startupId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var result = await startupService.DeactivateAsync(userId, startupId, cancellationToken);
        return ToResponse(result, "/MyStartups");
    }

    [HttpPost("{startupId:int}/Reactivate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reactivate(int startupId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var result = await startupService.ActivateAsync(userId, startupId, cancellationToken);
        return ToResponse(result, "/MyStartups");
    }

    [HttpGet("{startupId:int}/Checklist")]
    public async Task<IActionResult> Checklist(int startupId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var model = await checklistService.GetChecklistAsync(userId, startupId, cancellationToken);
        if (model is null)
        {
            return NotFound();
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

        var result = await checklistService.SetProgressAsync(userId, startupId, startupChecklistId, isCompleted, cancellationToken);
        return ToResponse(result, $"/MyStartups/{startupId}/Checklist");
    }

    /// <summary>
    /// Shows the form again with its errors and the categories to choose from.
    /// </summary>
    private async Task<IActionResult> ShowFormAgainAsync(int userId, StartupFormViewModel model, CancellationToken cancellationToken)
    {
        var blank = await startupService.GetFormAsync(userId, model.StartupId, cancellationToken);
        if (blank is null)
        {
            return NotFound();
        }

        model.Categories = blank.Categories;
        model.IsActive = blank.IsActive;
        return View("Form", model);
    }

    private IActionResult ToResponse(StartupChange result, string redirectTo) =>
        result switch
        {
            StartupChange.Saved => Redirect(redirectTo),
            StartupChange.NotAllowed => StatusCode(StatusCodes.Status403Forbidden),
            _ => NotFound()
        };
}
