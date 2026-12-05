using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.Categories;
using StartupLab.Models.ViewModels.MyStartups;
using StartupLab.Models.ViewModels.Startups;
using StartupLab.Repositories.Categories.Interfaces;
using StartupLab.Repositories.StartupDocuments.Interfaces;
using StartupLab.Repositories.StartupLinks.Interfaces;
using StartupLab.Repositories.StartupPhotos.Interfaces;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.FileStorage;
using StartupLab.Services.FileStorage.Interfaces;
using StartupLab.Services.Startups.Interfaces;

namespace StartupLab.Services.Startups;

/// <summary>
/// Implementation of <see cref="IStartupService"/>.
/// </summary>
public class StartupService(IStartupReadRepository startupReadRepository, IStartupWriteRepository startupWriteRepository, IStartupPhotoReadRepository photoReadRepository, IStartupPhotoWriteRepository photoWriteRepository, IStartupDocumentReadRepository documentReadRepository, IStartupDocumentWriteRepository documentWriteRepository, IStartupLinkWriteRepository linkWriteRepository, ICategoryReadRepository categoryReadRepository, IUserReadRepository userReadRepository, IFileStorageService fileStorage) : IStartupService
{
    // Page size is still open (Q-SU-12).
    private const int PageSize = 12;
    private const int MaxCategories = 200;
    private const int MaxSearchLength = 100;
    private const int MaxOwnStartups = 100;
    private const int MaxTitleLength = 200;
    private const string CoverTitle = "Cover";

    public async Task<StartupListViewModel> GetStartupsPageAsync(string? search, int? categoryId, int? founderId, int page, CancellationToken cancellationToken)
    {
        search = CleanSearch(search);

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
                founderName = FullName(founder.Name, founder.Surname);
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
            CoverUrl = CoverUrl(startup),
            Founders = ToTeam(startup),
            Categories = ActiveCategories(startup),
            Photos = startup.Photos
                .Where(p => !p.IsPrimary)
                .Select(p => ToMedia(p.Id, p.AddressKey, p.Title, p.Description, p.DisplayOrder, false))
                .ToList(),
            Videos = startup.Videos
                .Select(v => ToMedia(v.Id, v.AddressKey, v.Title, v.Description, v.DisplayOrder, false))
                .ToList(),
            Documents = ToDocuments(startup),
            Links = ToLinks(startup)
        };
    }

    public async Task<StoredFile?> GetCoverAsync(int startupId, CancellationToken cancellationToken)
    {
        var cover = (await photoReadRepository.GetByStartupIdAsync(startupId, cancellationToken)).FirstOrDefault(p => p.IsPrimary);
        var content = cover is null ? null : fileStorage.OpenRead(cover.AddressKey);
        return content is null ? null : new StoredFile(content, UploadRules.ContentTypeFor(cover!.AddressKey), null);
    }

    public async Task<StoredFile?> GetDocumentAsync(int startupId, int documentId, CancellationToken cancellationToken)
    {
        var document = await documentReadRepository.GetByIdAsync(startupId, documentId, cancellationToken);
        var content = document is null ? null : fileStorage.OpenRead(document.AddressKey);
        if (content is null)
        {
            return null;
        }

        var extension = Path.GetExtension(document!.AddressKey);
        var title = string.IsNullOrWhiteSpace(document.Title) ? "document" : document.Title;
        var downloadName = title.EndsWith(extension, StringComparison.OrdinalIgnoreCase) ? title : title + extension;
        return new StoredFile(content, UploadRules.ContentTypeFor(document.AddressKey), downloadName);
    }

    public async Task<MyStartupsViewModel> GetMyStartupsAsync(int userId, string? search, int? categoryId, CancellationToken cancellationToken)
    {
        search = CleanSearch(search);

        var categories = await categoryReadRepository.GetCategoriesAsync(true, 0, MaxCategories, cancellationToken);
        if (categoryId is not null && !categories.Any(c => c.Id == categoryId))
        {
            categoryId = null;
        }

        // One user has few startups, so the search and filter run on the loaded list.
        var startups = await startupReadRepository.GetByFounderAsync(userId, MaxOwnStartups, cancellationToken);
        var user = await userReadRepository.GetByIdAsync(userId, cancellationToken);
        var isAdmin = user is { IsActive: true, IsAdmin: true };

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
            SelectedCategoryId = categoryId,
            ManagedStartupIds = startups
                .Where(st => isAdmin || st.CreatorId == userId)
                .Select(st => st.Id)
                .ToHashSet()
        };
    }

    public async Task<StartupCreateViewModel> GetCreateFormAsync(CancellationToken cancellationToken) =>
        new()
        {
            Categories = await GetCategoryOptionsAsync(cancellationToken),
            RoleSuggestions = StartupRoles.Suggestions
        };

    public async Task<StartupEditViewModel?> GetEditAsync(int userId, int startupId, CancellationToken cancellationToken)
    {
        var access = await GetAccessAsync(userId, startupId, cancellationToken);
        if (!access.CanEdit)
        {
            return null;
        }

        var startup = await startupReadRepository.GetDetailsAsync(startupId, cancellationToken);
        if (startup is null)
        {
            return null;
        }

        return new StartupEditViewModel
        {
            StartupId = startup.Id,
            Info = new StartupFormViewModel
            {
                StartupId = startup.Id,
                Name = startup.Name,
                Description = startup.Description,
                CategoryIds = startup.StartupCategories.Select(sc => sc.CategoryId).ToList(),
                IsActive = startup.IsActive,
                Categories = await GetCategoryOptionsAsync(cancellationToken)
            },
            IsActive = startup.IsActive,
            CoverUrl = CoverUrl(startup),
            Documents = ToDocuments(startup),
            Links = ToLinks(startup),
            Team = ToTeam(startup),
            CurrentUserId = userId,
            CanManageTeam = access.CanManage,
            RoleSuggestions = StartupRoles.Suggestions
        };
    }

    public async Task<IReadOnlyList<CategoryItemViewModel>> GetCategoryOptionsAsync(CancellationToken cancellationToken) =>
        (await categoryReadRepository.GetCategoriesAsync(true, 0, MaxCategories, cancellationToken))
            .Select(ToCategory)
            .ToList();

    public async Task<bool> CanEditAsync(int startupId, int userId, CancellationToken cancellationToken) =>
        (await GetAccessAsync(userId, startupId, cancellationToken)).CanEdit;

    public async Task<StartupCreateResult> CreateAsync(int userId, NewStartup startup, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(startup.Name);

        var user = await userReadRepository.GetByIdAsync(userId, cancellationToken);
        if (user is not { IsActive: true })
        {
            return new StartupCreateResult(null, "Your account is inactive.");
        }

        // Everything is checked first, so a bad file or link doesn't leave a half-created startup behind.
        var role = CleanRole(startup.Role, out var roleValid);
        if (!roleValid)
        {
            return new StartupCreateResult(null, $"Role can be at most {StartupRoles.MaxLength} characters.");
        }

        byte[]? cover = null;
        if (startup.Cover is not null)
        {
            cover = ToCover(startup.Cover);
            if (cover is null)
            {
                return new StartupCreateResult(null, "The cover photo must be a JPG, PNG or WebP image of at most 5 MB and 40 megapixels.");
            }
        }

        if (startup.Documents.Count > StartupLimits.MaxDocuments)
        {
            return new StartupCreateResult(null, $"A startup can have at most {StartupLimits.MaxDocuments} documents.");
        }

        var badDocument = startup.Documents.FirstOrDefault(d => !UploadRules.IsAllowedDocument(d));
        if (badDocument is not null)
        {
            return new StartupCreateResult(null, $"\"{Path.GetFileName(badDocument.FileName)}\" must be a PDF, Word, PowerPoint or Excel file of at most 10 MB.");
        }

        var links = new List<(string Url, string? Title)>();
        foreach (var (url, title) in startup.Links.Where(l => !string.IsNullOrWhiteSpace(l.Url)))
        {
            var checkedUrl = CheckUrl(url!);
            if (checkedUrl is null)
            {
                return new StartupCreateResult(null, $"\"{url!.Trim()}\" isn't a full web address. Links must start with http:// or https://.");
            }

            links.Add((checkedUrl, Clean(title, MaxTitleLength)));
        }

        var created = await startupWriteRepository.CreateAsync(userId, startup.Name.Trim(), Clean(startup.Description, null), role, cancellationToken);
        var startupId = created.Id;

        // Repositories save step by step, so if a later step fails, the half-made startup and its files are removed.
        try
        {
            await startupWriteRepository.SetCategoriesAsync(startupId, await ActiveCategoryIdsAsync(startup.CategoryIds, cancellationToken), cancellationToken);

            if (cover is not null)
            {
                await SaveCoverAsync(startupId, cover, cancellationToken);
            }

            var order = 1;
            foreach (var document in startup.Documents)
            {
                await SaveDocumentAsync(startupId, document, null, order++, cancellationToken);
            }

            order = 1;
            foreach (var (url, title) in links)
            {
                await linkWriteRepository.AddAsync(startupId, url, title, null, order++, cancellationToken);
            }
        }
        catch
        {
            await RemoveStartupAsync(startupId);
            throw;
        }

        return new StartupCreateResult(startupId, null);
    }

    public async Task<StartupChange> UpdateInfoAsync(int userId, int startupId, string name, string? description, IReadOnlyCollection<int> categoryIds, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var check = await CheckEditAsync(userId, startupId, cancellationToken);
        if (check != StartupChange.Saved)
        {
            return check;
        }

        await startupWriteRepository.UpdateAsync(startupId, name.Trim(), Clean(description, null), cancellationToken);
        await startupWriteRepository.SetCategoriesAsync(startupId, await ActiveCategoryIdsAsync(categoryIds, cancellationToken), cancellationToken);
        return StartupChange.Saved;
    }

    public async Task<StartupChange> ActivateAsync(int userId, int startupId, CancellationToken cancellationToken) =>
        await ManageAsync(userId, startupId, () => startupWriteRepository.ActivateAsync(startupId, cancellationToken), cancellationToken);

    public async Task<StartupChange> DeactivateAsync(int userId, int startupId, CancellationToken cancellationToken) =>
        await ManageAsync(userId, startupId, () => startupWriteRepository.DeactivateAsync(startupId, cancellationToken), cancellationToken);

    public async Task<StartupChange> DeleteAsync(int userId, int startupId, CancellationToken cancellationToken)
    {
        var access = await GetAccessAsync(userId, startupId, cancellationToken);
        if (!access.Exists)
        {
            return StartupChange.NotFound;
        }

        // Only admins may hard delete a startup (team decision); the creator archives it instead.
        if (!access.IsAdmin)
        {
            return StartupChange.NotAllowed;
        }

        var addressKeys = await startupWriteRepository.DeleteAsync(startupId, cancellationToken);
        if (addressKeys is null)
        {
            return StartupChange.NotFound;
        }

        foreach (var key in addressKeys)
        {
            fileStorage.Delete(key);
        }

        return StartupChange.Saved;
    }

    public async Task<StartupChange> SetCoverAsync(int userId, int startupId, FileUpload upload, CancellationToken cancellationToken)
    {
        var check = await CheckEditAsync(userId, startupId, cancellationToken);
        if (check != StartupChange.Saved)
        {
            return check;
        }

        var cover = ToCover(upload);
        if (cover is null)
        {
            return StartupChange.InvalidFile;
        }

        await SaveCoverAsync(startupId, cover, cancellationToken);
        return StartupChange.Saved;
    }

    public async Task<StartupChange> RemoveCoverAsync(int userId, int startupId, CancellationToken cancellationToken)
    {
        var check = await CheckEditAsync(userId, startupId, cancellationToken);
        if (check != StartupChange.Saved)
        {
            return check;
        }

        var covers = (await photoReadRepository.GetByStartupIdAsync(startupId, cancellationToken)).Where(p => p.IsPrimary).ToList();
        return await DeletePhotosAsync(startupId, covers, cancellationToken) > 0 ? StartupChange.Saved : StartupChange.NotFound;
    }

    public async Task<StartupChange> AddDocumentAsync(int userId, int startupId, FileUpload upload, string? title, CancellationToken cancellationToken)
    {
        var check = await CheckEditAsync(userId, startupId, cancellationToken);
        if (check != StartupChange.Saved)
        {
            return check;
        }

        if (!UploadRules.IsAllowedDocument(upload))
        {
            return StartupChange.InvalidFile;
        }

        var documents = await documentReadRepository.GetByStartupIdAsync(startupId, cancellationToken);
        if (documents.Count >= StartupLimits.MaxDocuments)
        {
            return StartupChange.LimitReached;
        }

        await SaveDocumentAsync(startupId, upload, title, documents.Count + 1, cancellationToken);
        return StartupChange.Saved;
    }

    public async Task<StartupChange> DeleteDocumentAsync(int userId, int startupId, int documentId, CancellationToken cancellationToken)
    {
        var check = await CheckEditAsync(userId, startupId, cancellationToken);
        if (check != StartupChange.Saved)
        {
            return check;
        }

        var addressKey = await documentWriteRepository.DeleteAsync(startupId, documentId, cancellationToken);
        if (addressKey is null)
        {
            return StartupChange.NotFound;
        }

        fileStorage.Delete(addressKey);
        return StartupChange.Saved;
    }

    public async Task<StartupChange> AddLinkAsync(int userId, int startupId, string url, string? title, CancellationToken cancellationToken)
    {
        var check = await CheckEditAsync(userId, startupId, cancellationToken);
        if (check != StartupChange.Saved)
        {
            return check;
        }

        var checkedUrl = CheckUrl(url);
        if (checkedUrl is null)
        {
            return StartupChange.InvalidLink;
        }

        var startup = await startupReadRepository.GetDetailsAsync(startupId, cancellationToken);
        if (startup!.Links.Count >= StartupLimits.MaxLinks)
        {
            return StartupChange.LimitReached;
        }

        await linkWriteRepository.AddAsync(startupId, checkedUrl, Clean(title, MaxTitleLength), null, startup.Links.Count + 1, cancellationToken);
        return StartupChange.Saved;
    }

    public async Task<StartupChange> DeleteLinkAsync(int userId, int startupId, int linkId, CancellationToken cancellationToken)
    {
        var check = await CheckEditAsync(userId, startupId, cancellationToken);
        if (check != StartupChange.Saved)
        {
            return check;
        }

        return await linkWriteRepository.DeleteAsync(startupId, linkId, cancellationToken) ? StartupChange.Saved : StartupChange.NotFound;
    }

    public async Task<StartupChange> AddMemberAsync(int userId, int startupId, string email, string? role, CancellationToken cancellationToken)
    {
        var check = await CheckManageAsync(userId, startupId, cancellationToken);
        if (check != StartupChange.Saved)
        {
            return check;
        }

        var cleanRole = CleanRole(role, out var roleValid);
        if (!roleValid)
        {
            return StartupChange.InvalidRole;
        }

        var member = string.IsNullOrWhiteSpace(email) ? null : await userReadRepository.GetByEmailAsync(email, cancellationToken);
        if (member is not { IsActive: true })
        {
            return StartupChange.UserNotFound;
        }

        if (await startupReadRepository.IsFounderAsync(startupId, member.Id, cancellationToken))
        {
            return StartupChange.AlreadyMember;
        }

        // Members with an inactive account count too: they come back if their account is activated again.
        if (await startupReadRepository.CountFoundersAsync(startupId, cancellationToken) >= StartupLimits.MaxMembers)
        {
            return StartupChange.LimitReached;
        }

        return await startupWriteRepository.AddFounderAsync(startupId, member.Id, cleanRole, cancellationToken) ? StartupChange.Saved : StartupChange.UserNotFound;
    }

    public async Task<StartupChange> SetMemberRoleAsync(int userId, int startupId, int memberUserId, string? role, CancellationToken cancellationToken)
    {
        var check = await CheckManageAsync(userId, startupId, cancellationToken);
        if (check != StartupChange.Saved)
        {
            return check;
        }

        var cleanRole = CleanRole(role, out var roleValid);
        if (!roleValid)
        {
            return StartupChange.InvalidRole;
        }

        return await startupWriteRepository.SetFounderRoleAsync(startupId, memberUserId, cleanRole, cancellationToken) ? StartupChange.Saved : StartupChange.NotFound;
    }

    public async Task<StartupChange> RemoveMemberAsync(int userId, int startupId, int memberUserId, CancellationToken cancellationToken)
    {
        var access = await GetAccessAsync(userId, startupId, cancellationToken);
        if (!access.Exists)
        {
            return StartupChange.NotFound;
        }

        if (access.CreatorId == memberUserId)
        {
            return access.CanManage || userId == memberUserId ? StartupChange.CreatorMustTransferFirst : StartupChange.NotAllowed;
        }

        // The creator or an admin removes anyone else; any other member may only leave on their own.
        var leaving = userId == memberUserId && access.IsMember;
        if (!access.CanManage && !leaving)
        {
            return StartupChange.NotAllowed;
        }

        return await startupWriteRepository.RemoveFounderAsync(startupId, memberUserId, cancellationToken) ? StartupChange.Saved : StartupChange.NotFound;
    }

    public async Task<StartupChange> TransferCreatorAsync(int userId, int startupId, int newCreatorUserId, CancellationToken cancellationToken)
    {
        var check = await CheckManageAsync(userId, startupId, cancellationToken);
        if (check != StartupChange.Saved)
        {
            return check;
        }

        // The new creator must be an active member, so the role never goes to someone who can't use it.
        if (!await startupReadRepository.IsFounderAsync(startupId, newCreatorUserId, cancellationToken))
        {
            return StartupChange.NotFound;
        }

        return await startupWriteRepository.SetCreatorAsync(startupId, newCreatorUserId, cancellationToken) ? StartupChange.Saved : StartupChange.NotFound;
    }

    /// <summary>
    /// What the user may do with the startup.
    /// </summary>
    private sealed record Access(bool Exists, int? CreatorId, bool IsMember, bool IsAdmin, bool IsCreator)
    {
        /// <summary>
        /// Content: any active team member or an admin.
        /// </summary>
        public bool CanEdit => Exists && (IsMember || IsAdmin);

        /// <summary>
        /// Team, roles, archiving and the creator role: the creator or an admin.
        /// </summary>
        public bool CanManage => Exists && (IsCreator || IsAdmin);
    }

    private async Task<Access> GetAccessAsync(int userId, int startupId, CancellationToken cancellationToken)
    {
        var startup = await startupReadRepository.GetByIdAsync(startupId, cancellationToken);
        if (startup is null)
        {
            return new Access(false, null, false, false, false);
        }

        var user = await userReadRepository.GetByIdAsync(userId, cancellationToken);
        if (user is not { IsActive: true })
        {
            return new Access(true, startup.CreatorId, false, false, false);
        }

        var isMember = await startupReadRepository.IsFounderAsync(startupId, userId, cancellationToken);
        return new Access(true, startup.CreatorId, isMember, user.IsAdmin, isMember && startup.CreatorId == userId);
    }

    private async Task<StartupChange> CheckEditAsync(int userId, int startupId, CancellationToken cancellationToken)
    {
        var access = await GetAccessAsync(userId, startupId, cancellationToken);
        return !access.Exists ? StartupChange.NotFound : access.CanEdit ? StartupChange.Saved : StartupChange.NotAllowed;
    }

    private async Task<StartupChange> CheckManageAsync(int userId, int startupId, CancellationToken cancellationToken)
    {
        var access = await GetAccessAsync(userId, startupId, cancellationToken);
        return !access.Exists ? StartupChange.NotFound : access.CanManage ? StartupChange.Saved : StartupChange.NotAllowed;
    }

    private async Task<StartupChange> ManageAsync(int userId, int startupId, Func<Task<bool>> change, CancellationToken cancellationToken)
    {
        var check = await CheckManageAsync(userId, startupId, cancellationToken);
        if (check != StartupChange.Saved)
        {
            return check;
        }

        return await change() ? StartupChange.Saved : StartupChange.NotFound;
    }

    private async Task<List<int>> ActiveCategoryIdsAsync(IReadOnlyCollection<int> categoryIds, CancellationToken cancellationToken)
    {
        var activeIds = (await categoryReadRepository.GetCategoriesAsync(true, 0, MaxCategories, cancellationToken))
            .Select(c => c.Id)
            .ToHashSet();

        return categoryIds
            .Where(activeIds.Contains)
            .Distinct()
            .ToList();
    }

    /// <summary>
    /// Checks the upload and turns it into cover JPEG bytes, or returns null if it isn't an allowed image.
    /// </summary>
    private static byte[]? ToCover(FileUpload upload)
    {
        if (!UploadRules.IsAllowedCover(upload))
        {
            return null;
        }

        using var stream = upload.OpenReadStream();
        return CoverImage.ToCoverJpeg(stream);
    }

    /// <summary>
    /// Saves the cover as the startup's primary photo and removes the previous cover and its file.
    /// </summary>
    private async Task SaveCoverAsync(int startupId, byte[] cover, CancellationToken cancellationToken)
    {
        var oldCovers = (await photoReadRepository.GetByStartupIdAsync(startupId, cancellationToken)).Where(p => p.IsPrimary).ToList();

        var addressKey = await fileStorage.SaveAsync(cover, $"startups/{startupId}/cover", ".jpg", cancellationToken);
        StartupPhoto? photo = null;
        try
        {
            photo = await photoWriteRepository.AddAsync(startupId, addressKey, CoverTitle, null, 0, cancellationToken);
            await photoWriteRepository.SetPrimaryAsync(startupId, photo.Id, cancellationToken);
        }
        catch
        {
            // Without a row pointing to it, the saved file would stay on disk for good.
            if (photo is not null)
            {
                await photoWriteRepository.DeleteAsync(startupId, photo.Id, CancellationToken.None);
            }

            fileStorage.Delete(addressKey);
            throw;
        }

        await DeletePhotosAsync(startupId, oldCovers, cancellationToken);
    }

    /// <summary>
    /// Deletes the photos and their files. Returns how many were deleted.
    /// </summary>
    private async Task<int> DeletePhotosAsync(int startupId, IEnumerable<StartupPhoto> photos, CancellationToken cancellationToken)
    {
        var deleted = 0;
        foreach (var photo in photos)
        {
            var addressKey = await photoWriteRepository.DeleteAsync(startupId, photo.Id, cancellationToken);
            if (addressKey is not null)
            {
                fileStorage.Delete(addressKey);
                deleted++;
            }
        }

        return deleted;
    }

    private async Task SaveDocumentAsync(int startupId, FileUpload upload, string? title, int displayOrder, CancellationToken cancellationToken)
    {
        await using var stream = upload.OpenReadStream();
        var addressKey = await fileStorage.SaveAsync(stream, $"startups/{startupId}/documents", UploadRules.DocumentExtension(upload.FileName), cancellationToken);
        var shownTitle = Clean(title, MaxTitleLength) ?? Clean(Path.GetFileName(upload.FileName), MaxTitleLength) ?? "Document";
        try
        {
            await documentWriteRepository.AddAsync(startupId, addressKey, shownTitle, null, displayOrder, cancellationToken);
        }
        catch
        {
            // Without a row pointing to it, the saved file would stay on disk for good.
            fileStorage.Delete(addressKey);
            throw;
        }
    }

    /// <summary>
    /// Deletes a half-made startup with everything already saved for it, including its files.
    /// </summary>
    // CancellationToken.None: the clean-up must finish even when the request that failed was cancelled.
    private async Task RemoveStartupAsync(int startupId)
    {
        var addressKeys = await startupWriteRepository.DeleteAsync(startupId, CancellationToken.None);
        foreach (var addressKey in addressKeys ?? [])
        {
            fileStorage.Delete(addressKey);
        }
    }

    private static string? CleanSearch(string? search)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        return search?.Length > MaxSearchLength ? search[..MaxSearchLength] : search;
    }

    /// <summary>
    /// Trims a text value, turns a blank one into null, and cuts it to <paramref name="maxLength"/> when given.
    /// </summary>
    private static string? Clean(string? value, int? maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        return maxLength is int max && trimmed.Length > max ? trimmed[..max] : trimmed;
    }

    /// <summary>
    /// Trims a role and turns a blank one into null. <paramref name="valid"/> is false when it's too long.
    /// </summary>
    private static string? CleanRole(string? role, out bool valid)
    {
        var cleaned = Clean(role, null);
        valid = cleaned is null || cleaned.Length <= StartupRoles.MaxLength;
        return cleaned;
    }

    /// <summary>
    /// Returns the trimmed URL, or null if it isn't an absolute http or https address.
    /// </summary>
    // Only http and https are allowed, so a "javascript:" link can't end up in a page.
    private static string? CheckUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return null;
        }

        var trimmed = url.Trim();
        return Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps) ? trimmed : null;
    }

    private static string FullName(string name, string? surname) =>
        $"{name} {surname}".Trim();

    private static string? CoverUrl(Startup startup) =>
        startup.Photos.Any(p => p.IsPrimary) ? $"/Startups/{startup.Id}/Cover" : null;

    private static List<StartupFounderViewModel> ToTeam(Startup startup) =>
        startup.UserStartups
            .Select(us => new StartupFounderViewModel
            {
                UserId = us.UserId,
                Name = us.User.Name,
                Surname = us.User.Surname,
                Role = us.Role,
                IsCreator = us.UserId == startup.CreatorId,
                PhotoAddressKey = us.User.Photo?.AddressKey
            })
            .ToList();

    private static List<StartupDocumentViewModel> ToDocuments(Startup startup) =>
        startup.Documents
            .Select(d => new StartupDocumentViewModel { Id = d.Id, Title = d.Title ?? "Document", Url = $"/Startups/{startup.Id}/Documents/{d.Id}" })
            .ToList();

    private static List<StartupLinkViewModel> ToLinks(Startup startup) =>
        startup.Links
            .Select(l => new StartupLinkViewModel { Id = l.Id, Url = l.Link, Title = l.Title, Description = l.Description, DisplayOrder = l.DisplayOrder })
            .ToList();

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
