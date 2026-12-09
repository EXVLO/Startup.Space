using Microsoft.AspNetCore.Mvc;
using StartupLab.Models.ViewModels.Admin;
using StartupLab.Models.ViewModels.News;
using StartupLab.Services.Categories.Interfaces;
using StartupLab.Services.FileStorage;
using StartupLab.Services.Markdown.Interfaces;
using StartupLab.Services.NewsItems;
using StartupLab.Services.NewsItems.Interfaces;

namespace StartupLab.Controllers.Admin;

/// <summary>
/// News an admin can add, edit, feature and delete. Route: <c>/Admin/News</c>.
/// </summary>
[Route("Admin/News")]
public class AdminNewsController(INewsService newsService, ICategoryService categoryService, IMarkdownRenderer markdown) : AdminController
{
    private const long MaxPhotoBytes = UploadRules.MaxCoverBytes * 2;

    [HttpGet("")]
    public async Task<IActionResult> Index(int? tagId, int page, CancellationToken cancellationToken)
    {
        var model = await newsService.GetNewsPageAsync(tagId, page, cancellationToken);
        return View("~/Views/Admin/News.cshtml", model);
    }

    [HttpGet("New")]
    public IActionResult New() => View("~/Views/Admin/NewsEdit.cshtml", new AdminNewsEditViewModel());

    [HttpPost("New")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminNewsEditViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Admin/NewsEdit.cshtml", form);
        }

        NewsDetailsViewModel created;
        try
        {
            created = await newsService.CreateAsync(form.Title!, form.Description, cancellationToken);
        }
        catch (ArgumentException)
        {
            ModelState.AddModelError(nameof(form.Title), "Title is required.");
            return View("~/Views/Admin/NewsEdit.cshtml", form);
        }

        return Redirect($"/Admin/News/{created.Id}/Edit");
    }

    [HttpGet("{newsId:int}/Edit")]
    public async Task<IActionResult> Edit(int newsId, CancellationToken cancellationToken)
    {
        var model = await LoadAsync(newsId, cancellationToken);
        return model is null ? NotFound() : View("~/Views/Admin/NewsEdit.cshtml", model);
    }

    [HttpPost("{newsId:int}/Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(int newsId, AdminNewsEditViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await FillListsAsync(newsId, form, cancellationToken);
            return View("~/Views/Admin/NewsEdit.cshtml", form);
        }

        try
        {
            if (!await newsService.UpdateAsync(newsId, form.Title!, form.Description, cancellationToken))
            {
                return NotFound();
            }
        }
        catch (ArgumentException)
        {
            ModelState.AddModelError(nameof(form.Title), "Title is required.");
            await FillListsAsync(newsId, form, cancellationToken);
            return View("~/Views/Admin/NewsEdit.cshtml", form);
        }

        TempData["Message"] = "News saved.";
        return RedirectToAction(nameof(Edit), new { newsId });
    }

    [HttpPost("{newsId:int}/Primary")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPrimary(int newsId, CancellationToken cancellationToken)
    {
        if (!await newsService.SetPrimaryAsync(newsId, cancellationToken))
        {
            return NotFound();
        }

        TempData["Message"] = "This news item is now the featured one.";
        return RedirectToAction(nameof(Edit), new { newsId });
    }

    [HttpPost("{newsId:int}/Tags")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetTags(int newsId, List<int>? tagIds, CancellationToken cancellationToken)
    {
        if (!await newsService.SetTagsAsync(newsId, tagIds ?? [], cancellationToken))
        {
            return NotFound();
        }

        TempData["Message"] = "Tags saved.";
        return RedirectToAction(nameof(Edit), new { newsId });
    }

    [HttpPost("{newsId:int}/Photos")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxPhotoBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxPhotoBytes)]
    public async Task<IActionResult> AddPhoto(int newsId, IFormFile? photo, string? title, CancellationToken cancellationToken)
    {
        if (photo is not { Length: > 0 })
        {
            TempData["Error"] = "Choose a JPG, PNG or WebP image up to 5 MB.";
            return RedirectToAction(nameof(Edit), new { newsId });
        }

        var result = await newsService.AddPhotoFileAsync(newsId, new FileUpload(photo.FileName, photo.Length, photo.OpenReadStream), title, null, 0, cancellationToken);
        TempData[result == NewsFileChange.Saved ? "Message" : "Error"] = result switch
        {
            NewsFileChange.Saved => "Photo added.",
            NewsFileChange.InvalidFile => "The photo must be a JPG, PNG or WebP up to 5 MB and 40 megapixels.",
            _ => "That news item wasn't found."
        };
        return RedirectToAction(nameof(Edit), new { newsId });
    }

    [HttpPost("{newsId:int}/Photos/{photoId:int}/Primary")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPrimaryPhoto(int newsId, int photoId, CancellationToken cancellationToken)
    {
        if (!await newsService.SetPrimaryPhotoAsync(newsId, photoId, cancellationToken))
        {
            return NotFound();
        }

        TempData["Message"] = "Primary photo updated.";
        return RedirectToAction(nameof(Edit), new { newsId });
    }

    [HttpPost("{newsId:int}/Photos/{photoId:int}/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePhoto(int newsId, int photoId, CancellationToken cancellationToken)
    {
        if (!await newsService.DeletePhotoAsync(newsId, photoId, cancellationToken))
        {
            return NotFound();
        }

        TempData["Message"] = "Photo deleted.";
        return RedirectToAction(nameof(Edit), new { newsId });
    }

    [HttpGet("{newsId:int}/Photos/{photoId:int}")]
    public async Task<IActionResult> Photo(int newsId, int photoId, CancellationToken cancellationToken)
    {
        var file = await newsService.OpenPhotoAsync(newsId, photoId, cancellationToken);
        return file is null ? NotFound() : File(file.Content, file.ContentType);
    }

    [HttpPost("{newsId:int}/Videos")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddVideo(int newsId, LinkFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = FirstError();
            return RedirectToAction(nameof(Edit), new { newsId });
        }

        try
        {
            if (await newsService.AddVideoAsync(newsId, form.Url!, form.Title, form.Description, form.DisplayOrder, cancellationToken) is null)
            {
                return NotFound();
            }
        }
        catch (ArgumentException)
        {
            TempData["Error"] = "The video link must start with http:// or https://.";
            return RedirectToAction(nameof(Edit), new { newsId });
        }

        TempData["Message"] = "Video added.";
        return RedirectToAction(nameof(Edit), new { newsId });
    }

    [HttpPost("{newsId:int}/Videos/{videoId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateVideo(int newsId, int videoId, LinkFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = FirstError();
            return RedirectToAction(nameof(Edit), new { newsId });
        }

        try
        {
            if (!await newsService.UpdateVideoAsync(newsId, videoId, form.Url!, form.Title, form.Description, form.DisplayOrder, cancellationToken))
            {
                return NotFound();
            }
        }
        catch (ArgumentException)
        {
            TempData["Error"] = "The video link must start with http:// or https://.";
            return RedirectToAction(nameof(Edit), new { newsId });
        }

        TempData["Message"] = "Video saved.";
        return RedirectToAction(nameof(Edit), new { newsId });
    }

    [HttpPost("{newsId:int}/Videos/{videoId:int}/Primary")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPrimaryVideo(int newsId, int videoId, CancellationToken cancellationToken)
    {
        if (!await newsService.SetPrimaryVideoAsync(newsId, videoId, cancellationToken))
        {
            return NotFound();
        }

        TempData["Message"] = "Primary video updated.";
        return RedirectToAction(nameof(Edit), new { newsId });
    }

    [HttpPost("{newsId:int}/Videos/{videoId:int}/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteVideo(int newsId, int videoId, CancellationToken cancellationToken)
    {
        if (!await newsService.DeleteVideoAsync(newsId, videoId, cancellationToken))
        {
            return NotFound();
        }

        TempData["Message"] = "Video deleted.";
        return RedirectToAction(nameof(Edit), new { newsId });
    }

    [HttpPost("{newsId:int}/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int newsId, CancellationToken cancellationToken)
    {
        if (!await newsService.DeleteAsync(newsId, cancellationToken))
        {
            return NotFound();
        }

        TempData["Message"] = "News deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<AdminNewsEditViewModel?> LoadAsync(int newsId, CancellationToken cancellationToken)
    {
        var news = await newsService.GetDetailsAsync(newsId, cancellationToken);
        if (news is null)
        {
            return null;
        }

        var model = new AdminNewsEditViewModel
        {
            Id = news.Id,
            Title = news.Title,
            Description = news.Description,
            DescriptionHtml = news.DescriptionHtml,
            IsPrimary = news.IsPrimary,
            TagIds = news.Tags.Select(t => t.Id).ToList(),
            Photos = news.Photos,
            Videos = news.Videos
        };
        await FillListsAsync(newsId, model, cancellationToken);
        return model;
    }

    private async Task FillListsAsync(int newsId, AdminNewsEditViewModel model, CancellationToken cancellationToken)
    {
        model.Id = newsId;
        model.Tags = await categoryService.GetTagsAsync(true, cancellationToken);
        model.DescriptionHtml = markdown.ToHtml(model.Description);
        var news = await newsService.GetDetailsAsync(newsId, cancellationToken);
        if (news is not null)
        {
            model.Photos = news.Photos;
            model.Videos = news.Videos;
            model.IsPrimary = news.IsPrimary;
        }
    }

    private string FirstError() =>
        ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault(message => message.Length > 0)
        ?? "Check the form and try again.";
}
