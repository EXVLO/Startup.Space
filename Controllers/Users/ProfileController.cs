using Microsoft.AspNetCore.Mvc;
using StartupLab.Models.ViewModels.Profile;
using StartupLab.Services.Account.Interfaces;
using StartupLab.Services.FileStorage;
using StartupLab.Services.Users;
using StartupLab.Services.Users.Interfaces;

namespace StartupLab.Controllers.Users;

/// <summary>
/// The signed-in user's profile: name, photo, contacts and experience. Route: /Profile.
/// </summary>
[Route("Profile")]
public class ProfileController(IUserService userService, IAccountService accountService) : Controller
{
    private const long MaxPhotoRequestBytes = UploadRules.MaxCoverBytes * 2;

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var user = await userService.GetProfileAsync(userId, cancellationToken);
        if (user is null)
        {
            await accountService.LogoutAsync(cancellationToken);
            return Redirect("/Login");
        }

        return View(new ProfileViewModel
        {
            UserId = user.Id,
            IsMentor = user.IsMentor,
            Name = user.Name,
            Surname = user.Surname ?? string.Empty,
            Description = user.Description,
            Email = user.Email,
            PhotoAddressKey = user.Photo?.AddressKey,
            Contacts = user.Contacts
                .Select(c => new ProfileContactViewModel { ContactId = c.Id, ContactInfo = c.ContactInfo })
                .ToList(),
            Experiences = user.Experiences
                .Select(e => new ProfileExperienceViewModel { ExperienceId = e.Id, Title = e.Title, Description = e.Description })
                .ToList()
        });
    }

    [HttpPost("Update")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string name, string? surname, string? description, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Name is required.";
            return RedirectToAction(nameof(Index));
        }

        if (!await userService.UpdateProfileAsync(userId, name, surname, description, cancellationToken))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Photo")]
    public async Task<IActionResult> PhotoFile(bool card, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var file = await userService.OpenPhotoAsync(userId, card, cancellationToken);
        return file is null ? NotFound() : File(file.Content, file.ContentType);
    }

    [HttpPost("Photo")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxPhotoRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxPhotoRequestBytes)]
    public async Task<IActionResult> Photo(IFormFile? photo, double? cropX, double? cropY, double? cropSize, double? cardX, double? cardY, double? cardSize, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        var change = photo is { Length: > 0 }
            ? await userService.UploadPhotoAsync(userId, new FileUpload(photo.FileName, photo.Length, photo.OpenReadStream), ImageCrop.From(cropX, cropY, cropSize), ImageCrop.From(cardX, cardY, cardSize), cancellationToken)
            : new PhotoChange(false, []);
        if (!change.Saved)
        {
            TempData["Error"] = "The photo must be a JPG, PNG or WebP image of at most 5 MB.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("DeletePhoto")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePhoto(CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        await userService.DeletePhotoAsync(userId, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("AddContact")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddContact(string contactInfo, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (string.IsNullOrWhiteSpace(contactInfo))
        {
            TempData["Error"] = "Contact info is required.";
            return RedirectToAction(nameof(Index));
        }

        if (await userService.AddContactAsync(userId, contactInfo, cancellationToken) is null)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("UpdateContact")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateContact(int contactId, string contactInfo, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (string.IsNullOrWhiteSpace(contactInfo))
        {
            TempData["Error"] = "Contact info is required.";
            return RedirectToAction(nameof(Index));
        }

        if (!await userService.UpdateContactAsync(userId, contactId, contactInfo, cancellationToken))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("DeleteContact")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteContact(int contactId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (!await userService.DeleteContactAsync(userId, contactId, cancellationToken))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("AddExperience")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddExperience(string? title, string? description, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (await userService.AddExperienceAsync(userId, title, description, cancellationToken) is null)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("UpdateExperience")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateExperience(int experienceId, string? title, string? description, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (!await userService.UpdateExperienceAsync(userId, experienceId, title, description, cancellationToken))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("DeleteExperience")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteExperience(int experienceId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Id(User) is not int userId)
        {
            return Redirect("/Login");
        }

        if (!await userService.DeleteExperienceAsync(userId, experienceId, cancellationToken))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }
}
