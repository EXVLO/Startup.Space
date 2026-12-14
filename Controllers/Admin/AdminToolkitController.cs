using Microsoft.AspNetCore.Mvc;
using StartupLab.Models.ViewModels.Admin;
using StartupLab.Services.Toolkit.Interfaces;

namespace StartupLab.Controllers.Admin;

/// <summary>
/// Toolkit videos, documents and glossary. Route: <c>/Admin/Toolkit</c>.
/// </summary>
[Route("Admin/Toolkit")]
public class AdminToolkitController(IToolkitService toolkitService) : AdminController
{
    [HttpGet("Videos")]
    public async Task<IActionResult> Videos(CancellationToken cancellationToken) =>
        View("~/Views/Admin/ToolkitVideos.cshtml", await toolkitService.GetVideosAsync(cancellationToken));

    [HttpPost("Videos")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateVideo(LinkFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await InvalidVideos(cancellationToken);
        }

        try
        {
            await toolkitService.CreateVideoAsync(form.Url!, form.Title, form.Description, form.DisplayOrder, cancellationToken);
        }
        catch (ArgumentException)
        {
            ModelState.AddModelError(nameof(form.Url), "The link must start with http:// or https://.");
            return await InvalidVideos(cancellationToken);
        }

        TempData["Message"] = "Video added.";
        return RedirectToAction(nameof(Videos));
    }

    [HttpPost("Videos/{videoId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateVideo(int videoId, LinkFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await InvalidVideos(cancellationToken);
        }

        try
        {
            if (!await toolkitService.UpdateVideoAsync(videoId, form.Url!, form.Title, form.Description, form.DisplayOrder, cancellationToken))
            {
                return NotFound();
            }
        }
        catch (ArgumentException)
        {
            TempData["Error"] = "The link must start with http:// or https://.";
            return RedirectToAction(nameof(Videos));
        }

        TempData["Message"] = "Video saved.";
        return RedirectToAction(nameof(Videos));
    }

    [HttpPost("Videos/{videoId:int}/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteVideo(int videoId, CancellationToken cancellationToken)
    {
        if (!await toolkitService.DeleteVideoAsync(videoId, cancellationToken))
        {
            return NotFound();
        }

        TempData["Message"] = "Video deleted.";
        return RedirectToAction(nameof(Videos));
    }

    [HttpGet("Documents")]
    public async Task<IActionResult> Documents(CancellationToken cancellationToken) =>
        View("~/Views/Admin/ToolkitDocuments.cshtml", await toolkitService.GetDocumentsAsync(cancellationToken));

    [HttpPost("Documents")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDocument(LinkFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Admin/ToolkitDocuments.cshtml", await toolkitService.GetDocumentsAsync(cancellationToken));
        }

        try
        {
            await toolkitService.CreateDocumentAsync(form.Url!, form.Title, form.Description, form.DisplayOrder, cancellationToken);
        }
        catch (ArgumentException)
        {
            TempData["Error"] = "The link must start with http:// or https://.";
            return RedirectToAction(nameof(Documents));
        }

        TempData["Message"] = "Document added.";
        return RedirectToAction(nameof(Documents));
    }

    [HttpPost("Documents/{documentId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateDocument(int documentId, LinkFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Check the document link and try again.";
            return RedirectToAction(nameof(Documents));
        }

        try
        {
            if (!await toolkitService.UpdateDocumentAsync(documentId, form.Url!, form.Title, form.Description, form.DisplayOrder, cancellationToken))
            {
                return NotFound();
            }
        }
        catch (ArgumentException)
        {
            TempData["Error"] = "The link must start with http:// or https://.";
            return RedirectToAction(nameof(Documents));
        }

        TempData["Message"] = "Document saved.";
        return RedirectToAction(nameof(Documents));
    }

    [HttpPost("Documents/{documentId:int}/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDocument(int documentId, CancellationToken cancellationToken)
    {
        if (!await toolkitService.DeleteDocumentAsync(documentId, cancellationToken))
        {
            return NotFound();
        }

        TempData["Message"] = "Document deleted.";
        return RedirectToAction(nameof(Documents));
    }

    [HttpGet("Glossary")]
    public async Task<IActionResult> Glossary(CancellationToken cancellationToken) =>
        View("~/Views/Admin/ToolkitGlossary.cshtml", await toolkitService.GetGlossaryAsync(cancellationToken));

    [HttpPost("Glossary")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateGlossary(GlossaryFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Admin/ToolkitGlossary.cshtml", await toolkitService.GetGlossaryAsync(cancellationToken));
        }

        try
        {
            await toolkitService.CreateGlossaryEntryAsync(form.Term!, form.Definition!, form.DisplayOrder, cancellationToken);
        }
        catch (ArgumentException)
        {
            TempData["Error"] = "A glossary entry needs a term and a definition.";
            return RedirectToAction(nameof(Glossary));
        }

        TempData["Message"] = "Glossary entry added.";
        return RedirectToAction(nameof(Glossary));
    }

    [HttpPost("Glossary/{entryId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateGlossary(int entryId, GlossaryFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "A glossary entry needs a term and a definition.";
            return RedirectToAction(nameof(Glossary));
        }

        try
        {
            if (!await toolkitService.UpdateGlossaryEntryAsync(entryId, form.Term!, form.Definition!, form.DisplayOrder, cancellationToken))
            {
                return NotFound();
            }
        }
        catch (ArgumentException)
        {
            TempData["Error"] = "A glossary entry needs a term and a definition.";
            return RedirectToAction(nameof(Glossary));
        }

        TempData["Message"] = "Glossary entry saved.";
        return RedirectToAction(nameof(Glossary));
    }

    [HttpPost("Glossary/{entryId:int}/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteGlossary(int entryId, CancellationToken cancellationToken)
    {
        if (!await toolkitService.DeleteGlossaryEntryAsync(entryId, cancellationToken))
        {
            return NotFound();
        }

        TempData["Message"] = "Glossary entry deleted.";
        return RedirectToAction(nameof(Glossary));
    }

    private async Task<IActionResult> InvalidVideos(CancellationToken cancellationToken)
    {
        TempData["Error"] = "The video link must be a full http or https address.";
        return View("~/Views/Admin/ToolkitVideos.cshtml", await toolkitService.GetVideosAsync(cancellationToken));
    }
}
