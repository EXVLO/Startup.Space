using Microsoft.Extensions.Options;
using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.Founders;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Admin;
using StartupLab.Services.FileStorage;
using StartupLab.Services.FileStorage.Interfaces;
using StartupLab.Services.Founders.Interfaces;
using StartupLab.Services.Startups;

namespace StartupLab.Services.Founders;

/// <summary>
/// Implementation of <see cref="IFounderService"/>.
/// </summary>
public class FounderService(IUserReadRepository userReadRepository, IStartupReadRepository startupReadRepository, IFileStorageService fileStorage, IOptions<AdminOptions> adminOptions) : IFounderService
{
    private const int PageSize = 12;
    private const int MaxSearchLength = 100;

    // The wireframe shows three startup cards, then a link to all of the founder's startups.
    private const int StartupsShown = 3;

    private readonly string? bootstrapEmail = adminOptions.Value.NormalizedBootstrapEmail;

    public async Task<FounderListViewModel> GetFoundersPageAsync(string? search, int page, CancellationToken cancellationToken)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        if (search?.Length > MaxSearchLength)
        {
            search = search[..MaxSearchLength];
        }

        var total = await userReadRepository.CountFoundersAsync(search, bootstrapEmail, cancellationToken);
        var totalPages = Math.Max(1, (total + PageSize - 1) / PageSize);
        page = Math.Clamp(page, 1, totalPages);

        var users = await userReadRepository.GetFoundersAsync(search, bootstrapEmail, (page - 1) * PageSize, PageSize, cancellationToken);

        return new FounderListViewModel
        {
            Items = users.Select(ToCard).ToList(),
            Search = search,
            Page = page,
            TotalPages = totalPages
        };
    }

    public async Task<FounderDetailsViewModel?> GetDetailsAsync(int userId, bool isViewerSignedIn, CancellationToken cancellationToken)
    {
        var user = await userReadRepository.GetProfileAsync(userId, cancellationToken);
        if (user is null || !PublicFounder.IsPublic(user, bootstrapEmail))
        {
            return null;
        }

        var startups = await startupReadRepository.GetStartupsAsync(true, null, null, userId, null, 0, StartupsShown, cancellationToken);
        var startupCount = await startupReadRepository.CountStartupsAsync(true, null, null, userId, null, cancellationToken);

        return new FounderDetailsViewModel
        {
            UserId = user.Id,
            Name = user.Name,
            Surname = user.Surname,
            Description = user.Description,
            PhotoAddressKey = user.Photo?.AddressKey,
            IsMentor = user.IsMentor,
            Startups = startups.Select(st => StartupCards.ToCard(st, bootstrapEmail)).ToList(),
            StartupCount = startupCount,
            Experiences = user.Experiences
                .Select(e => new FounderExperienceViewModel { Title = e.Title, Description = e.Description })
                .ToList(),
            CanSeeContacts = isViewerSignedIn,
            Contacts = isViewerSignedIn
                ? user.Contacts.Select(c => c.ContactInfo).ToList()
                : []
        };
    }

    public async Task<StoredFile?> GetPhotoAsync(int userId, bool card, CancellationToken cancellationToken)
    {
        var user = await userReadRepository.GetProfileAsync(userId, cancellationToken);
        if (user?.Photo is null || !PublicFounder.IsPublic(user, bootstrapEmail))
        {
            return null;
        }

        var addressKey = card ? user.Photo.CardAddressKey ?? user.Photo.AddressKey : user.Photo.AddressKey;
        var content = fileStorage.OpenRead(addressKey);
        return content is null ? null : new StoredFile(content, UploadRules.ContentTypeFor(addressKey), null);
    }

    private static FounderCardViewModel ToCard(User user) =>
        new()
        {
            UserId = user.Id,
            Name = user.Name,
            Surname = user.Surname,
            Description = user.Description,
            PhotoAddressKey = user.Photo?.AddressKey,
            IsMentor = user.IsMentor
        };
}
