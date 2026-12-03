using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.Categories;
using StartupLab.Models.ViewModels.MyStartups;
using StartupLab.Models.ViewModels.Startups;
using StartupLab.Repositories.Categories.Interfaces;
using StartupLab.Repositories.StartupDocuments.Interfaces;
using StartupLab.Repositories.StartupLinks.Interfaces;
using StartupLab.Repositories.StartupPhotos.Interfaces;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Repositories.StartupVideos.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Startups.Interfaces;

namespace StartupLab.Services.Startups;

/// <summary>
/// Implementation of <see cref="IStartupService"/>.
/// </summary>
public class StartupService(IStartupReadRepository startupReadRepository, IStartupWriteRepository startupWriteRepository, IStartupPhotoWriteRepository photoWriteRepository, IStartupVideoWriteRepository videoWriteRepository, IStartupDocumentWriteRepository documentWriteRepository, IStartupLinkWriteRepository linkWriteRepository, ICategoryReadRepository categoryReadRepository, IUserReadRepository userReadRepository) : IStartupService
{
    // Page size is still open (Q-SU-12).
    private const int PageSize = 12;
    private const int MaxCategories = 200;
    private const int MaxSearchLength = 100;
    private const int MaxOwnStartups = 100;

    public async Task<StartupListViewModel> GetStartupsPageAsync(string? search, int? categoryId, int? founderId, int page, CancellationToken cancellationToken)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        if (search?.Length > MaxSearchLength)
        {
            search = search[..MaxSearchLength];
        }

        var categories = await categoryReadRepository.GetCategoriesAsync(true, 0, MaxCategories, cancellationToken);
        if (categoryId is not null && !categories.Any(c => c.Id == categoryId))
        {
            categoryId = null;
        }

        string? founderName = null;
        if (founderId is int id)
        {
            var founder = await userReadRepository.GetByIdAsync(id, cancellationToken);
            if (founder is { IsActive: true })
            {
                founderName = $"{founder.Name} {founder.Surname}".Trim();
            }
            else
            {
                founderId = null;
            }
        }

        var total = await startupReadRepository.CountStartupsAsync(true, search, categoryId, founderId, cancellationToken);
        var totalPages = Math.Max(1, (total + PageSize - 1) / PageSize);
        page = Math.Clamp(page, 1, totalPages);

        var startups = await startupReadRepository.GetStartupsAsync(true, search, categoryId, founderId, (page - 1) * PageSize, PageSize, cancellationToken);

        return new StartupListViewModel
        {
            Items = startups.Select(ToCard).ToList(),
            Categories = categories.Select(ToCategory).ToList(),
            Search = search,
            SelectedCategoryId = categoryId,
            SelectedFounderId = founderId,
            SelectedFounderName = founderName,
            Page = page,
            TotalPages = totalPages
        };
    }

    public async Task<StartupDetailsViewModel?> GetDetailsAsync(int startupId, int? userId, CancellationToken cancellationToken)
    {
        var startup = await startupReadRepository.GetDetailsAsync(startupId, cancellationToken);
        if (startup is null)
        {
            return null;
        }

        var canEdit = userId is int id && await CanEditAsync(startupId, id, cancellationToken);

        return new StartupDetailsViewModel
        {
            Id = startup.Id,
            Name = startup.Name,
            Description = startup.Description,
            DateCreated = startup.DateCreated,
            IsActive = startup.IsActive,
            CanEdit = canEdit,
            Founders = startup.UserStartups
                .Select(us => new StartupFounderViewModel
                {
                    UserId = us.UserId,
                    Name = us.User.Name,
                    Surname = us.User.Surname,
                    Role = us.Role,
                    PhotoAddressKey = us.User.Photo?.AddressKey
                })
                .ToList(),
            Categories = ActiveCategories(startup),
            Photos = startup.Photos
                .Select(p => ToMedia(p.Id, p.AddressKey, p.Title, p.Description, p.DisplayOrder, p.IsPrimary))
                .ToList(),
            Videos = startup.Videos
                .Select(v => ToMedia(v.Id, v.AddressKey, v.Title, v.Description, v.DisplayOrder, false))
                .ToList(),
            Documents = startup.Documents
                .Select(d => ToMedia(d.Id, d.AddressKey, d.Title, d.Description, d.DisplayOrder, false))
                .ToList(),
            Links = startup.Links
                .Select(l => new StartupLinkViewModel { Id = l.Id, Url = l.Link, Title = l.Title, Description = l.Description, DisplayOrder = l.DisplayOrder })
                .ToList()
        };
    }

    public async Task<MyStartupsViewModel> GetMyStartupsAsync(int userId, string? search, int? categoryId, CancellationToken cancellationToken)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        if (search?.Length > MaxSearchLength)
        {
            search = search[..MaxSearchLength];
        }

        var categories = await categoryReadRepository.GetCategoriesAsync(true, 0, MaxCategories, cancellationToken);
        if (categoryId is not null && !categories.Any(c => c.Id == categoryId))
        {
            categoryId = null;
        }

        // One user has few startups, so the search and filter run on the loaded list.
        var startups = await startupReadRepository.GetByFounderAsync(userId, MaxOwnStartups, cancellationToken);
        var cards = startups
            .Where(st => search is null || st.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
            .Select(ToCard)
            .Where(c => categoryId is null || c.Categories.Any(cat => cat.Id == categoryId))
            .ToList();

        return new MyStartupsViewModel
        {
            Items = cards,
            Categories = categories.Select(ToCategory).ToList(),
            Search = search,
            SelectedCategoryId = categoryId
        };
    }

    public async Task<StartupFormViewModel?> GetFormAsync(int userId, int? startupId, CancellationToken cancellationToken)
    {
        var categories = (await categoryReadRepository.GetCategoriesAsync(true, 0, MaxCategories, cancellationToken))
            .Select(ToCategory)
            .ToList();

        if (startupId is not int id)
        {
            return new StartupFormViewModel { Categories = categories };
        }

        if (await CheckAsync(userId, id, cancellationToken) != StartupChange.Saved)
        {
            return null;
        }

        var startup = await startupReadRepository.GetDetailsAsync(id, cancellationToken);
        if (startup is null)
        {
            return null;
        }

        return new StartupFormViewModel
        {
            StartupId = startup.Id,
            Name = startup.Name,
            Description = startup.Description,
            CategoryIds = startup.StartupCategories.Select(sc => sc.CategoryId).ToList(),
            IsActive = startup.IsActive,
            Categories = categories
        };
    }

    public async Task<bool> CanEditAsync(int startupId, int userId, CancellationToken cancellationToken) =>
        await CheckAsync(userId, startupId, cancellationToken) == StartupChange.Saved;

    public async Task<int?> CreateAsync(int userId, string name, string? description, string? role, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var user = await userReadRepository.GetByIdAsync(userId, cancellationToken);
        if (user is not { IsActive: true })
        {
            return null;
        }

        var startup = await startupWriteRepository.CreateAsync(userId, name.Trim(), Clean(description), Clean(role), cancellationToken);
        return startup.Id;
    }

    public async Task<StartupChange> UpdateAsync(int userId, int startupId, string name, string? description, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return await ChangeAsync(userId, startupId, () => startupWriteRepository.UpdateAsync(startupId, name.Trim(), Clean(description), cancellationToken), cancellationToken);
    }

    public async Task<StartupChange> ActivateAsync(int userId, int startupId, CancellationToken cancellationToken) =>
        await ChangeAsync(userId, startupId, () => startupWriteRepository.ActivateAsync(startupId, cancellationToken), cancellationToken);

    public async Task<StartupChange> DeactivateAsync(int userId, int startupId, CancellationToken cancellationToken) =>
        await ChangeAsync(userId, startupId, () => startupWriteRepository.DeactivateAsync(startupId, cancellationToken), cancellationToken);

    public async Task<StartupChange> DeleteAsync(int userId, int startupId, CancellationToken cancellationToken)
    {
        if (await startupReadRepository.GetByIdAsync(startupId, cancellationToken) is null)
        {
            return StartupChange.NotFound;
        }

        // Only admins may hard delete a startup (team decision); founders use DeactivateAsync.
        var user = await userReadRepository.GetByIdAsync(userId, cancellationToken);
        if (user is not { IsActive: true, IsAdmin: true })
        {
            return StartupChange.NotAllowed;
        }

        // The photo, video and document files stay in storage until FileStorageService exists (Q-DATA-2).
        return await startupWriteRepository.DeleteAsync(startupId, cancellationToken) is null ? StartupChange.NotFound : StartupChange.Saved;
    }

    public async Task<StartupChange> AddFounderAsync(int userId, int startupId, int founderUserId, string? role, CancellationToken cancellationToken) =>
        await ChangeAsync(userId, startupId, () => startupWriteRepository.AddFounderAsync(startupId, founderUserId, Clean(role), cancellationToken), cancellationToken);

    public async Task<StartupChange> RemoveFounderAsync(int userId, int startupId, int founderUserId, CancellationToken cancellationToken) =>
        await ChangeAsync(userId, startupId, () => startupWriteRepository.RemoveFounderAsync(startupId, founderUserId, cancellationToken), cancellationToken);

    public async Task<StartupChange> SetCategoriesAsync(int userId, int startupId, IReadOnlyCollection<int> categoryIds, CancellationToken cancellationToken)
    {
        var activeIds = (await categoryReadRepository.GetCategoriesAsync(true, 0, MaxCategories, cancellationToken))
            .Select(c => c.Id)
            .ToHashSet();

        var allowedIds = categoryIds
            .Where(activeIds.Contains)
            .Distinct()
            .ToList();

        return await ChangeAsync(userId, startupId, () => startupWriteRepository.SetCategoriesAsync(startupId, allowedIds, cancellationToken), cancellationToken);
    }

    public async Task<StartupChange> AddPhotoAsync(int userId, int startupId, string addressKey, string? title, string? description, int displayOrder, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(addressKey);

        return await ChangeAsync(userId, startupId, async () =>
        {
            await photoWriteRepository.AddAsync(startupId, addressKey.Trim(), Clean(title), Clean(description), displayOrder, cancellationToken);
            return true;
        }, cancellationToken);
    }

    public async Task<StartupChange> UpdatePhotoAsync(int userId, int startupId, int photoId, string? title, string? description, int displayOrder, CancellationToken cancellationToken) =>
        await ChangeAsync(userId, startupId, () => photoWriteRepository.UpdateAsync(startupId, photoId, Clean(title), Clean(description), displayOrder, cancellationToken), cancellationToken);

    public async Task<StartupChange> SetPrimaryPhotoAsync(int userId, int startupId, int photoId, CancellationToken cancellationToken) =>
        await ChangeAsync(userId, startupId, () => photoWriteRepository.SetPrimaryAsync(startupId, photoId, cancellationToken), cancellationToken);

    public async Task<StartupChange> DeletePhotoAsync(int userId, int startupId, int photoId, CancellationToken cancellationToken) =>
        await ChangeAsync(userId, startupId, async () => await photoWriteRepository.DeleteAsync(startupId, photoId, cancellationToken) is not null, cancellationToken);

    public async Task<StartupChange> AddVideoAsync(int userId, int startupId, string addressKey, string? title, string? description, int displayOrder, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(addressKey);

        return await ChangeAsync(userId, startupId, async () =>
        {
            await videoWriteRepository.AddAsync(startupId, addressKey.Trim(), Clean(title), Clean(description), displayOrder, cancellationToken);
            return true;
        }, cancellationToken);
    }

    public async Task<StartupChange> UpdateVideoAsync(int userId, int startupId, int videoId, string? title, string? description, int displayOrder, CancellationToken cancellationToken) =>
        await ChangeAsync(userId, startupId, () => videoWriteRepository.UpdateAsync(startupId, videoId, Clean(title), Clean(description), displayOrder, cancellationToken), cancellationToken);

    public async Task<StartupChange> DeleteVideoAsync(int userId, int startupId, int videoId, CancellationToken cancellationToken) =>
        await ChangeAsync(userId, startupId, async () => await videoWriteRepository.DeleteAsync(startupId, videoId, cancellationToken) is not null, cancellationToken);

    public async Task<StartupChange> AddDocumentAsync(int userId, int startupId, string addressKey, string? title, string? description, int displayOrder, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(addressKey);

        return await ChangeAsync(userId, startupId, async () =>
        {
            await documentWriteRepository.AddAsync(startupId, addressKey.Trim(), Clean(title), Clean(description), displayOrder, cancellationToken);
            return true;
        }, cancellationToken);
    }

    public async Task<StartupChange> UpdateDocumentAsync(int userId, int startupId, int documentId, string? title, string? description, int displayOrder, CancellationToken cancellationToken) =>
        await ChangeAsync(userId, startupId, () => documentWriteRepository.UpdateAsync(startupId, documentId, Clean(title), Clean(description), displayOrder, cancellationToken), cancellationToken);

    public async Task<StartupChange> DeleteDocumentAsync(int userId, int startupId, int documentId, CancellationToken cancellationToken) =>
        await ChangeAsync(userId, startupId, async () => await documentWriteRepository.DeleteAsync(startupId, documentId, cancellationToken) is not null, cancellationToken);

    public async Task<StartupChange> AddLinkAsync(int userId, int startupId, string url, string? title, string? description, int displayOrder, CancellationToken cancellationToken)
    {
        var checkedUrl = CheckUrl(url);

        return await ChangeAsync(userId, startupId, async () =>
        {
            await linkWriteRepository.AddAsync(startupId, checkedUrl, Clean(title), Clean(description), displayOrder, cancellationToken);
            return true;
        }, cancellationToken);
    }

    public async Task<StartupChange> UpdateLinkAsync(int userId, int startupId, int linkId, string url, string? title, string? description, int displayOrder, CancellationToken cancellationToken)
    {
        var checkedUrl = CheckUrl(url);

        return await ChangeAsync(userId, startupId, () => linkWriteRepository.UpdateAsync(startupId, linkId, checkedUrl, Clean(title), Clean(description), displayOrder, cancellationToken), cancellationToken);
    }

    public async Task<StartupChange> DeleteLinkAsync(int userId, int startupId, int linkId, CancellationToken cancellationToken) =>
        await ChangeAsync(userId, startupId, () => linkWriteRepository.DeleteAsync(startupId, linkId, cancellationToken), cancellationToken);

    /// <summary>
    /// Checks that the startup exists and the user may change it, then runs <paramref name="change"/>.
    /// The change returns false when the part it changes doesn't exist.
    /// </summary>
    private async Task<StartupChange> ChangeAsync(int userId, int startupId, Func<Task<bool>> change, CancellationToken cancellationToken)
    {
        var check = await CheckAsync(userId, startupId, cancellationToken);
        if (check != StartupChange.Saved)
        {
            return check;
        }

        return await change() ? StartupChange.Saved : StartupChange.NotFound;
    }

    /// <summary>
    /// Returns <see cref="StartupChange.Saved"/> when the startup exists and the user is active and either
    /// one of its active founders or an admin.
    /// </summary>
    private async Task<StartupChange> CheckAsync(int userId, int startupId, CancellationToken cancellationToken)
    {
        if (await startupReadRepository.GetByIdAsync(startupId, cancellationToken) is null)
        {
            return StartupChange.NotFound;
        }

        var user = await userReadRepository.GetByIdAsync(userId, cancellationToken);
        if (user is not { IsActive: true })
        {
            return StartupChange.NotAllowed;
        }

        if (user.IsAdmin || await startupReadRepository.IsFounderAsync(startupId, userId, cancellationToken))
        {
            return StartupChange.Saved;
        }

        return StartupChange.NotAllowed;
    }

    /// <summary>
    /// Trims a text value and turns a blank one into null.
    /// </summary>
    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    /// <summary>
    /// Returns the trimmed URL, or throws if it isn't an absolute http or https address.
    /// </summary>
    private static string CheckUrl(string url)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);

        // Only http and https are allowed, so a "javascript:" link can't end up in a page.
        var trimmed = url.Trim();
        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("The URL must be an absolute http or https address.", nameof(url));
        }

        return trimmed;
    }

    private static StartupCardViewModel ToCard(Startup startup) =>
        new()
        {
            Id = startup.Id,
            Name = startup.Name,
            Description = startup.Description,
            IsActive = startup.IsActive,
            PrimaryPhotoAddressKey = startup.Photos.FirstOrDefault(p => p.IsPrimary)?.AddressKey,
            Categories = ActiveCategories(startup)
        };

    private static List<CategoryItemViewModel> ActiveCategories(Startup startup) =>
        startup.StartupCategories
            .Where(sc => sc.Category.IsActive)
            .Select(sc => ToCategory(sc.Category))
            .ToList();

    private static CategoryItemViewModel ToCategory(Category category) =>
        new()
        {
            Id = category.Id,
            Title = category.Title,
            Description = category.Description,
            IsActive = category.IsActive
        };

    private static StartupMediaItemViewModel ToMedia(int id, string addressKey, string? title, string? description, int displayOrder, bool isPrimary) =>
        new()
        {
            Id = id,
            AddressKey = addressKey,
            Title = title,
            Description = description,
            DisplayOrder = displayOrder,
            IsPrimary = isPrimary
        };
}
