using Microsoft.AspNetCore.Mvc;
using StartupLab.Models.ViewModels.Admin;
using StartupLab.Services.Categories.Interfaces;

namespace StartupLab.Controllers.Admin;

/// <summary>
/// Startup categories and news tags. Route: <c>/Admin/Categories</c> and <c>/Admin/Tags</c>.
/// </summary>
public class AdminTaxonomyController(ICategoryService categoryService) : AdminController
{
    [HttpGet("/Admin/Categories")]
    public async Task<IActionResult> Categories(CancellationToken cancellationToken)
    {
        var active = await categoryService.GetCategoriesAsync(true, cancellationToken);
        var inactive = await categoryService.GetCategoriesAsync(false, cancellationToken);
        return View("~/Views/Admin/Taxonomy.cshtml", new TaxonomyListViewModel
        {
            IsCategory = true,
            Categories = active.Concat(inactive).OrderBy(c => c.Title).ThenBy(c => c.Id).ToList()
        });
    }

    [HttpPost("/Admin/Categories")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(TaxonomyFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "The title is required.";
            return RedirectToAction(nameof(Categories));
        }

        try
        {
            await categoryService.CreateCategoryAsync(form.Title!, form.Description, cancellationToken);
        }
        catch (ArgumentException)
        {
            TempData["Error"] = "The title is required.";
            return RedirectToAction(nameof(Categories));
        }

        TempData["Message"] = "Category added.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost("/Admin/Categories/{categoryId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCategory(int categoryId, TaxonomyFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "The title is required.";
            return RedirectToAction(nameof(Categories));
        }

        try
        {
            if (!await categoryService.UpdateCategoryAsync(categoryId, form.Title!, form.Description, cancellationToken))
            {
                return NotFound();
            }
        }
        catch (ArgumentException)
        {
            TempData["Error"] = "The title is required.";
            return RedirectToAction(nameof(Categories));
        }

        TempData["Message"] = "Category saved.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost("/Admin/Categories/{categoryId:int}/Activate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ActivateCategory(int categoryId, CancellationToken cancellationToken)
    {
        if (!await categoryService.ActivateCategoryAsync(categoryId, cancellationToken))
        {
            return NotFound();
        }

        TempData["Message"] = "Category activated.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost("/Admin/Categories/{categoryId:int}/Deactivate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeactivateCategory(int categoryId, CancellationToken cancellationToken)
    {
        if (!await categoryService.DeactivateCategoryAsync(categoryId, cancellationToken))
        {
            return NotFound();
        }

        TempData["Message"] = "Category hidden.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpGet("/Admin/Tags")]
    public async Task<IActionResult> Tags(CancellationToken cancellationToken)
    {
        var active = await categoryService.GetTagsAsync(true, cancellationToken);
        var inactive = await categoryService.GetTagsAsync(false, cancellationToken);
        return View("~/Views/Admin/Taxonomy.cshtml", new TaxonomyListViewModel
        {
            IsCategory = false,
            Tags = active.Concat(inactive).OrderBy(t => t.Title).ThenBy(t => t.Id).ToList()
        });
    }

    [HttpPost("/Admin/Tags")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTag(TaxonomyFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "The title is required.";
            return RedirectToAction(nameof(Tags));
        }

        try
        {
            await categoryService.CreateTagAsync(form.Title!, form.Description, cancellationToken);
        }
        catch (ArgumentException)
        {
            TempData["Error"] = "The title is required.";
            return RedirectToAction(nameof(Tags));
        }

        TempData["Message"] = "Tag added.";
        return RedirectToAction(nameof(Tags));
    }

    [HttpPost("/Admin/Tags/{tagId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateTag(int tagId, TaxonomyFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "The title is required.";
            return RedirectToAction(nameof(Tags));
        }

        try
        {
            if (!await categoryService.UpdateTagAsync(tagId, form.Title!, form.Description, cancellationToken))
            {
                return NotFound();
            }
        }
        catch (ArgumentException)
        {
            TempData["Error"] = "The title is required.";
            return RedirectToAction(nameof(Tags));
        }

        TempData["Message"] = "Tag saved.";
        return RedirectToAction(nameof(Tags));
    }

    [HttpPost("/Admin/Tags/{tagId:int}/Activate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ActivateTag(int tagId, CancellationToken cancellationToken)
    {
        if (!await categoryService.ActivateTagAsync(tagId, cancellationToken))
        {
            return NotFound();
        }

        TempData["Message"] = "Tag activated.";
        return RedirectToAction(nameof(Tags));
    }

    [HttpPost("/Admin/Tags/{tagId:int}/Deactivate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeactivateTag(int tagId, CancellationToken cancellationToken)
    {
        if (!await categoryService.DeactivateTagAsync(tagId, cancellationToken))
        {
            return NotFound();
        }

        TempData["Message"] = "Tag hidden.";
        return RedirectToAction(nameof(Tags));
    }
}
