using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.Categories;
using StartupLab.Models.ViewModels.Founders;
using StartupLab.Models.ViewModels.Startups;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Founders.Interfaces;

namespace StartupLab.Services.Founders;

/// <summary>
/// Implementation of <see cref="IFounderService"/>.
/// </summary>
public class FounderService(IUserReadRepository userReadRepository, IStartupReadRepository startupReadRepository) : IFounderService
{
    private const int PageSize = 12;
    private const int MaxSearchLength = 100;

    // The wireframe shows three startup cards, then "More startups by this founder".
    private const int StartupsShown = 3;

    public async Task<FounderListViewModel> GetFoundersPageAsync(string? search, int page, CancellationToken cancellationToken)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        if (search?.Length > MaxSearchLength)
        {
            search = search[..MaxSearchLength];
        }

        var total = await userReadRepository.CountUsersAsync(true, search, cancellationToken);
        var totalPages = Math.Max(1, (total + PageSize - 1) / PageSize);
        page = Math.Clamp(page, 1, totalPages);

        var users = await userReadRepository.GetUsersAsync(true, search, (page - 1) * PageSize, PageSize, cancellationToken);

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
        if (user is not { IsActive: true })
        {
            return null;
        }

        var startups = await startupReadRepository.GetStartupsAsync(true, null, null, userId, 0, StartupsShown, cancellationToken);
        var startupCount = await startupReadRepository.CountStartupsAsync(true, null, null, userId, cancellationToken);

        return new FounderDetailsViewModel
        {
            UserId = user.Id,
            Name = user.Name,
            Surname = user.Surname,
            Description = user.Description,
            PhotoAddressKey = user.Photo?.AddressKey,
            IsMentor = user.IsMentor,
            Startups = startups.Select(ToStartupCard).ToList(),
            HasMoreStartups = startupCount > StartupsShown,
            Experiences = user.Experiences
                .Select(e => new FounderExperienceViewModel { Title = e.Title, Description = e.Description })
                .ToList(),
            CanSeeContacts = isViewerSignedIn,
            Contacts = isViewerSignedIn
                ? user.Contacts.Select(c => c.ContactInfo).ToList()
                : []
        };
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

    private static StartupCardViewModel ToStartupCard(Startup startup) =>
        new()
        {
            Id = startup.Id,
            Name = startup.Name,
            Description = startup.Description,
            IsActive = startup.IsActive,
            PrimaryPhotoAddressKey = startup.Photos.FirstOrDefault(p => p.IsPrimary)?.AddressKey,
            Categories = startup.StartupCategories
                .Where(sc => sc.Category.IsActive)
                .Select(sc => new CategoryItemViewModel { Id = sc.Category.Id, Title = sc.Category.Title, Description = sc.Category.Description, IsActive = sc.Category.IsActive })
                .ToList()
        };
}
