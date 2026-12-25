using Microsoft.AspNetCore.Mvc;
using StartupLab.Controllers.Users;
using StartupLab.Models.ViewModels.Startups;
using StartupLab.Services.FileStorage;
using StartupLab.Services.Startups;
using StartupLab.Services.Startups.Interfaces;

namespace StartupLab.Controllers.MyStartups;

/// <summary>
/// The signed-in user's startups: the list, creating a startup, and the edit page with its sections
/// (info, cover photo, documents, links, team and roles). The checklist is on the startup page. Route: /MyStartups.
/// </summary>
[Route("MyStartups")]
public class MyStartupsController(IStartupService startupService) : Controller
{
    // These stop huge requests before they are read. They are twice the file limits, so a file that is only a bit
    // too big still reaches the service and gets a readable message instead of a bare 400 page.
    private const long MaxCreateRequestBytes = 64 * 1024 * 1024;
    private const long MaxDocumentRequestBytes = UploadRules.MaxDocumentBytes * 2;
    private const long MaxCoverRequestBytes = UploadRules.MaxCoverBytes * 2;
    private const long MaxVideoRequestBytes = UploadRules.MaxVideoBytes + 1024 * 1024;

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
        if (CurrentUser.Id(User) is null)
        {
            return Redirect("/Login");
        }

        var model = await startupService.GetCreateFormAsync(cancellationToken);
        return View(model);
    }

    [HttpPost("New")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxCreateRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxCreateRequestBytes)]
    public async Task<IActionResult> New(StartupCreateViewModel model, IFormFile? cover, double? cropX, double? cropY, double? cropSize, List<IFormFile>? documents, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (!ModelState.IsValid)
        {
            return await ShowCreateFormAgainAsync(model, null, cancellationToken);
        }

        var links = model.LinkUrls
            .Select((url, i) => (url, i < model.LinkTitles.Count ? model.LinkTitles[i] : null))
            .Take(StartupLimits.LinksOnCreate)
            .ToList();

        var result = await startupService.CreateAsync(userId, new NewStartup(
            model.Name!,
            model.Description,
            model.Role,
            model.CategoryIds,
            cover is { Length: > 0 } ? ToUpload(cover) : null,
            (documents ?? []).Where(d => d.Length > 0).Select(ToUpload).ToList(),
            links,
            ImageCrop.From(cropX, cropY, cropSize)), cancellationToken);

        if (result.StartupId is not int startupId)
        {
            return await ShowCreateFormAgainAsync(model, result.Error, cancellationToken);
        }

        TempData["Message"] = "Startup created. Add team members and anything else below.";
        return Redirect($"/MyStartups/{startupId}/Edit");
    }

    [HttpGet("{startupId:int}/Edit")]
    public async Task<IActionResult> Edit(int startupId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var model = await startupService.GetEditAsync(userId, startupId, cancellationToken);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost("{startupId:int}/Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int startupId, StartupFormViewModel info, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (!ModelState.IsValid)
        {
            var model = await startupService.GetEditAsync(userId, startupId, cancellationToken);
            if (model is null)
            {
                return NotFound();
            }

            info.StartupId = startupId;
            info.Categories = model.Info.Categories;
            model.Info = info;
            return View(model);
        }

        var result = await startupService.UpdateInfoAsync(userId, startupId, info.Name!, info.Description, info.CategoryIds, cancellationToken);
        return Back(startupId, result, "Info saved.");
    }

    [HttpPost("{startupId:int}/Cover")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxCoverRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxCoverRequestBytes)]
    public async Task<IActionResult> Cover(int startupId, IFormFile? cover, double? cropX, double? cropY, double? cropSize, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (cover is not { Length: > 0 })
        {
            return Back(startupId, StartupChange.InvalidFile, "");
        }

        var result = await startupService.SetCoverAsync(userId, startupId, ToUpload(cover), ImageCrop.From(cropX, cropY, cropSize), cancellationToken);
        return Back(startupId, result, "Cover photo and logo saved.");
    }

    [HttpPost("{startupId:int}/Photos")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxCoverRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxCoverRequestBytes)]
    public async Task<IActionResult> AddPhoto(int startupId, IFormFile? photo, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (photo is not { Length: > 0 })
        {
            return Back(startupId, StartupChange.InvalidFile, "");
        }

        var result = await startupService.AddPhotoAsync(userId, startupId, ToUpload(photo), cancellationToken);
        return Back(startupId, result, "Photo added.");
    }

    [HttpPost("{startupId:int}/Videos")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxVideoRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxVideoRequestBytes)]
    public async Task<IActionResult> AddVideo(int startupId, IFormFile? video, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (video is not { Length: > 0 })
        {
            return Back(startupId, StartupChange.InvalidFile, "");
        }

        var result = await startupService.AddVideoAsync(userId, startupId, ToUpload(video), cancellationToken);
        return Back(startupId, result, "Video added.");
    }

    [HttpPost("{startupId:int}/Videos/{videoId:int}/Remove")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveVideo(int startupId, int videoId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var result = await startupService.RemoveVideoAsync(userId, startupId, videoId, cancellationToken);
        return Back(startupId, result, "Video removed.");
    }

    [HttpPost("{startupId:int}/Photos/{photoId:int}/Remove")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemovePhoto(int startupId, int photoId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var result = await startupService.RemovePhotoAsync(userId, startupId, photoId, cancellationToken);
        return Back(startupId, result, "Photo removed.");
    }

    [HttpPost("{startupId:int}/Cover/Remove")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveCover(int startupId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var result = await startupService.RemoveCoverAsync(userId, startupId, cancellationToken);
        return Back(startupId, result, "Cover photo removed.");
    }

    [HttpPost("{startupId:int}/Documents")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxDocumentRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxDocumentRequestBytes)]
    public async Task<IActionResult> AddDocument(int startupId, IFormFile? document, string? title, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (document is not { Length: > 0 })
        {
            return Back(startupId, StartupChange.InvalidFile, "");
        }

        var result = await startupService.AddDocumentAsync(userId, startupId, ToUpload(document), title, cancellationToken);
        return Back(startupId, result, "Document uploaded.");
    }

    [HttpPost("{startupId:int}/Documents/{documentId:int}/Remove")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveDocument(int startupId, int documentId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var result = await startupService.DeleteDocumentAsync(userId, startupId, documentId, cancellationToken);
        return Back(startupId, result, "Document removed.");
    }

    [HttpPost("{startupId:int}/Links")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddLink(int startupId, string? url, string? title, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var result = await startupService.AddLinkAsync(userId, startupId, url ?? string.Empty, title, cancellationToken);
        return Back(startupId, result, "Link added.");
    }

    [HttpPost("{startupId:int}/Links/{linkId:int}/Remove")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveLink(int startupId, int linkId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var result = await startupService.DeleteLinkAsync(userId, startupId, linkId, cancellationToken);
        return Back(startupId, result, "Link removed.");
    }

    [HttpPost("{startupId:int}/Team")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMember(int startupId, string? email, string? role, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var result = await startupService.AddMemberAsync(userId, startupId, email ?? string.Empty, role, cancellationToken);
        return Back(startupId, result, "Team member added.");
    }

    [HttpPost("{startupId:int}/Team/{memberUserId:int}/Role")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetRole(int startupId, int memberUserId, string? role, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var result = await startupService.SetMemberRoleAsync(userId, startupId, memberUserId, role, cancellationToken);
        return Back(startupId, result, "Role saved.");
    }

    [HttpPost("{startupId:int}/Team/{memberUserId:int}/Remove")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveMember(int startupId, int memberUserId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var result = await startupService.RemoveMemberAsync(userId, startupId, memberUserId, cancellationToken);
        if (result == StartupChange.Saved && memberUserId == userId)
        {
            TempData["Message"] = "You left the startup.";
            return Redirect("/MyStartups");
        }

        return Back(startupId, result, "Team member removed.");
    }

    [HttpPost("{startupId:int}/Creator")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TransferCreator(int startupId, int newCreatorUserId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var result = await startupService.TransferCreatorAsync(userId, startupId, newCreatorUserId, cancellationToken);
        return Back(startupId, result, "Creator role transferred.");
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

    private async Task<IActionResult> ShowCreateFormAgainAsync(StartupCreateViewModel model, string? error, CancellationToken cancellationToken)
    {
        var blank = await startupService.GetCreateFormAsync(cancellationToken);
        model.Categories = blank.Categories;
        model.RoleSuggestions = blank.RoleSuggestions;
        model.Error = error;
        return View("New", model);
    }

    /// <summary>
    /// Goes back to the edit page with a message, or returns 404 / 403 when the startup is missing or not allowed.
    /// </summary>
    private IActionResult Back(int startupId, StartupChange result, string? savedMessage)
    {
        switch (result)
        {
            case StartupChange.NotFound:
                return NotFound();
            case StartupChange.NotAllowed:
                return StatusCode(StatusCodes.Status403Forbidden);
            case StartupChange.Saved:
                if (savedMessage is not null)
                {
                    TempData["Message"] = savedMessage;
                }

                break;
            default:
                TempData["Error"] = ErrorMessage(result);
                break;
        }

        return Redirect($"/MyStartups/{startupId}/Edit");
    }

    private static string ErrorMessage(StartupChange result) =>
        result switch
        {
            StartupChange.InvalidFile => "Choose a valid file: a photo must be JPG, PNG or WebP up to 5 MB and 40 megapixels, a video MP4 or WebM up to 50 MB, a document PDF, Word, PowerPoint or Excel up to 10 MB.",
            StartupChange.InvalidLink => "Links must be full web addresses starting with http:// or https://.",
            StartupChange.InvalidRole => $"A role can be at most {StartupRoles.MaxLength} characters.",
            StartupChange.LimitReached => $"A startup can have at most {StartupLimits.MaxPhotos} photos, {StartupLimits.MaxVideos} videos, {StartupLimits.MaxDocuments} documents, {StartupLimits.MaxLinks} links and {StartupLimits.MaxMembers} team members.",
            StartupChange.UserNotFound => "No active account has that email.",
            StartupChange.AlreadyMember => "That person is already on the team.",
            StartupChange.CreatorMustTransferFirst => "The creator can't leave or be removed. Give the creator role to another member first.",
            _ => "Something went wrong."
        };

    private IActionResult ToResponse(StartupChange result, string redirectTo) =>
        result switch
        {
            StartupChange.Saved => Redirect(redirectTo),
            StartupChange.NotAllowed => StatusCode(StatusCodes.Status403Forbidden),
            _ => NotFound()
        };

    private static FileUpload ToUpload(IFormFile file) =>
        new(file.FileName, file.Length, file.OpenReadStream);
}
