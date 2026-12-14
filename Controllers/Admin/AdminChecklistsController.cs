using Microsoft.AspNetCore.Mvc;
using StartupLab.Models.ViewModels.Admin;
using StartupLab.Services.StartupChecklists.Interfaces;
using StartupLab.Services.ToolkitChecklists.Interfaces;

namespace StartupLab.Controllers.Admin;

/// <summary>
/// The two checklists: the pathway every user shares, and the checklist every startup shares.
/// Route: <c>/Admin/Checklists</c>.
/// </summary>
[Route("Admin/Checklists")]
public class AdminChecklistsController(IToolkitChecklistService pathwayService, IStartupChecklistService startupChecklistService) : AdminController
{
    [HttpGet("Pathway")]
    public async Task<IActionResult> Pathway(CancellationToken cancellationToken) =>
        View("~/Views/Admin/PathwayChecklist.cshtml", await pathwayService.GetAllItemsAsync(cancellationToken));

    [HttpPost("Pathway")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddPathwayItem(ChecklistItemFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "The label is required.";
            return RedirectToAction(nameof(Pathway));
        }

        try
        {
            await pathwayService.AddItemAsync(form.Label!, form.DisplayOrder, cancellationToken);
        }
        catch (ArgumentException)
        {
            TempData["Error"] = "The label is required.";
            return RedirectToAction(nameof(Pathway));
        }

        TempData["Message"] = "Item added.";
        return RedirectToAction(nameof(Pathway));
    }

    [HttpPost("Pathway/{itemId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdatePathwayItem(int itemId, ChecklistItemFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "The label is required.";
            return RedirectToAction(nameof(Pathway));
        }

        try
        {
            if (!await pathwayService.UpdateItemAsync(itemId, form.Label!, form.DisplayOrder, form.IsActive, cancellationToken))
            {
                return NotFound();
            }
        }
        catch (ArgumentException)
        {
            TempData["Error"] = "The label is required.";
            return RedirectToAction(nameof(Pathway));
        }

        TempData["Message"] = "Item saved.";
        return RedirectToAction(nameof(Pathway));
    }

    [HttpGet("Startup")]
    public async Task<IActionResult> Startup(CancellationToken cancellationToken) =>
        View("~/Views/Admin/StartupChecklist.cshtml", await startupChecklistService.GetAllItemsAsync(cancellationToken));

    [HttpPost("Startup")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddStartupItem(ChecklistItemFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "The label is required.";
            return RedirectToAction(nameof(Startup));
        }

        try
        {
            await startupChecklistService.AddItemAsync(form.Label!, form.DisplayOrder, cancellationToken);
        }
        catch (ArgumentException)
        {
            TempData["Error"] = "The label is required.";
            return RedirectToAction(nameof(Startup));
        }

        TempData["Message"] = "Item added.";
        return RedirectToAction(nameof(Startup));
    }

    [HttpPost("Startup/{itemId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStartupItem(int itemId, ChecklistItemFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "The label is required.";
            return RedirectToAction(nameof(Startup));
        }

        try
        {
            if (!await startupChecklistService.UpdateItemAsync(itemId, form.Label!, form.DisplayOrder, form.IsActive, cancellationToken))
            {
                return NotFound();
            }
        }
        catch (ArgumentException)
        {
            TempData["Error"] = "The label is required.";
            return RedirectToAction(nameof(Startup));
        }

        TempData["Message"] = "Item saved.";
        return RedirectToAction(nameof(Startup));
    }
}
