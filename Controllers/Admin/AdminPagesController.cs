using Microsoft.AspNetCore.Mvc;
using StartupLab.Models.ViewModels.Admin;
using StartupLab.Services.Markdown.Interfaces;
using StartupLab.Services.SitePages.Interfaces;

namespace StartupLab.Controllers.Admin;

/// <summary>
/// About Us, the Privacy Policy and the FAQ. Route: <c>/Admin/Pages</c>.
/// </summary>
[Route("Admin/Pages")]
public class AdminPagesController(ISitePageService sitePageService, IMarkdownRenderer markdown) : AdminController
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Admin/Pages.cshtml");

    [HttpGet("{slug}")]
    public async Task<IActionResult> Edit(string slug, CancellationToken cancellationToken)
    {
        var page = await sitePageService.GetAsync(slug, cancellationToken);
        if (page is null)
        {
            return NotFound();
        }

        return View("~/Views/Admin/PageEdit.cshtml", ToForm(page.Slug, page.Title, page.Content, page.ContentHtml));
    }

    [HttpPost("{slug}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(string slug, SitePageFormViewModel form, CancellationToken cancellationToken)
    {
        form.Slug = slug;
        form.ContentHtml = markdown.ToHtml(form.Content);
        if (!ModelState.IsValid)
        {
            return View("~/Views/Admin/PageEdit.cshtml", form);
        }

        try
        {
            if (!await sitePageService.UpdateAsync(slug, form.Title!, form.Content ?? string.Empty, cancellationToken))
            {
                return NotFound();
            }
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(nameof(form.Title), exception.Message);
            return View("~/Views/Admin/PageEdit.cshtml", form);
        }

        TempData["Message"] = "Page saved.";
        return RedirectToAction(nameof(Edit), new { slug });
    }

    private static SitePageFormViewModel ToForm(string slug, string title, string content, string html) =>
        new()
        {
            Slug = slug,
            Title = title,
            Content = content,
            ContentHtml = html
        };
}
