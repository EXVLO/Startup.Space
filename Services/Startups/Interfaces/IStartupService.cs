using StartupLab.Models.ViewModels.MyStartups;
using StartupLab.Models.ViewModels.Startups;
using StartupLab.Services.FileStorage;

namespace StartupLab.Services.Startups.Interfaces;

/// <summary>
/// Startups: the public list and details, and everything on My Startups. Content (info, categories, cover photo,
/// documents, links) may be changed by any active team member or an admin. The team, roles, archiving and the
/// creator role are managed only by the creator or an admin (team decisions, overview §7.4). Every change method
/// checks this first.
/// </summary>
public interface IStartupService
{
    /// <summary>
    /// Gets one page of active startups, sorted by name. <paramref name="search"/> matches part of the name, and
    /// <paramref name="founderSearch"/> part of a team member's name. A missing or inactive category or founder is not applied. A page number outside the range shows the nearest page.
    /// </summary>
    Task<StartupListViewModel> GetStartupsPageAsync(string? search, string? founderSearch, int? categoryId, int? founderId, int page, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a startup with its cover, team, categories, photos, videos, documents and links, or null if not found.
    /// Inactive startups are returned too, so the Archive can link to them. <paramref name="userId"/> is the
    /// signed-in user, used only to fill <see cref="StartupDetailsViewModel.CanEdit"/>.
    /// </summary>
    Task<StartupDetailsViewModel?> GetDetailsAsync(int startupId, int? userId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the startup's cover photo, or null if it has none or the file is missing.
    /// </summary>
    Task<StoredFile?> GetCoverAsync(int startupId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the startup's round logo, or null if it has none or the file is missing.
    /// </summary>
    Task<StoredFile?> GetLogoAsync(int startupId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets one of the startup's gallery photos, or null if it doesn't exist or the file is missing.
    /// </summary>
    Task<StoredFile?> GetPhotoAsync(int startupId, int photoId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets one of the startup's videos, or null if it doesn't exist or the file is missing.
    /// </summary>
    Task<StoredFile?> GetVideoAsync(int startupId, int videoId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets one of the startup's documents for download, or null if it doesn't exist or the file is missing.
    /// </summary>
    Task<StoredFile?> GetDocumentAsync(int startupId, int documentId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the user's own startups, active and inactive, sorted by name, for My Startups.
    /// <paramref name="search"/> matches part of the name. A missing or inactive category is not applied.
    /// </summary>
    Task<MyStartupsViewModel> GetMyStartupsAsync(int userId, string? search, int? categoryId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets an empty create form with the categories and roles to choose from.
    /// </summary>
    Task<StartupCreateViewModel> GetCreateFormAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Gets the edit page for a startup, without the checklist. Returns null if the startup doesn't exist
    /// or the user isn't an active team member or an admin.
    /// </summary>
    Task<StartupEditViewModel?> GetEditAsync(int userId, int startupId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the categories to choose from on the forms, sorted by title.
    /// </summary>
    Task<IReadOnlyList<Models.ViewModels.Categories.CategoryItemViewModel>> GetCategoryOptionsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Checks whether the user may change the startup's content: they are active and either one of its active team
    /// members or an admin. Returns false if the startup or the user doesn't exist.
    /// </summary>
    Task<bool> CanEditAsync(int startupId, int userId, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a startup with the user as its creator and first team member, then adds the categories, cover photo,
    /// documents and links. Every file and link is checked before anything is saved.
    /// </summary>
    Task<StartupCreateResult> CreateAsync(int userId, NewStartup startup, CancellationToken cancellationToken);

    /// <summary>
    /// Changes the startup's name, description and categories. Inactive or missing categories are skipped.
    /// </summary>
    Task<StartupChange> UpdateInfoAsync(int userId, int startupId, string name, string? description, IReadOnlyCollection<int> categoryIds, CancellationToken cancellationToken);

    /// <summary>
    /// Makes an archived startup active again. Creator or admin only.
    /// </summary>
    Task<StartupChange> ActivateAsync(int userId, int startupId, CancellationToken cancellationToken);

    /// <summary>
    /// Archives the startup (soft delete). Creator or admin only.
    /// </summary>
    Task<StartupChange> DeactivateAsync(int userId, int startupId, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes the startup for good (hard delete), with everything that belongs to it and its stored files. Admins only.
    /// </summary>
    Task<StartupChange> DeleteAsync(int userId, int startupId, CancellationToken cancellationToken);

    /// <summary>
    /// Sets the cover photo, cropped to 16:9 and resized to 1200x675 JPEG, and the round logo cut from the same picture:
    /// the <paramref name="logoCrop"/> square, or the middle one when it is null. The previous cover, logo and files are deleted.
    /// </summary>
    Task<StartupChange> SetCoverAsync(int userId, int startupId, FileUpload upload, ImageCrop? logoCrop, CancellationToken cancellationToken);

    /// <summary>
    /// Removes the cover photo and the logo and deletes their files. Returns <see cref="StartupChange.NotFound"/> if there is no cover.
    /// </summary>
    Task<StartupChange> RemoveCoverAsync(int userId, int startupId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a gallery photo (JPG, PNG or WebP, up to 5 MB), resized so its longest side is at most 1600 pixels.
    /// A startup can have at most <see cref="StartupLimits.MaxPhotos"/>.
    /// </summary>
    Task<StartupChange> AddPhotoAsync(int userId, int startupId, FileUpload upload, CancellationToken cancellationToken);

    /// <summary>
    /// Removes a gallery photo and deletes its file. The cover and the logo are not gallery photos.
    /// </summary>
    Task<StartupChange> RemovePhotoAsync(int userId, int startupId, int photoId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a video (MP4 or WebM, up to 50 MB). A startup can have at most <see cref="StartupLimits.MaxVideos"/>.
    /// </summary>
    Task<StartupChange> AddVideoAsync(int userId, int startupId, FileUpload upload, CancellationToken cancellationToken);

    /// <summary>
    /// Removes a video and deletes its file.
    /// </summary>
    Task<StartupChange> RemoveVideoAsync(int userId, int startupId, int videoId, CancellationToken cancellationToken);

    /// <summary>
    /// Uploads a document (PDF, Word, PowerPoint or Excel, up to 10 MB). A blank <paramref name="title"/> uses the file name.
    /// </summary>
    Task<StartupChange> AddDocumentAsync(int userId, int startupId, FileUpload upload, string? title, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a document and its file.
    /// </summary>
    Task<StartupChange> DeleteDocumentAsync(int userId, int startupId, int documentId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a link. The URL must be an absolute http or https address; a blank title shows the URL instead.
    /// </summary>
    Task<StartupChange> AddLinkAsync(int userId, int startupId, string url, string? title, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a link.
    /// </summary>
    Task<StartupChange> DeleteLinkAsync(int userId, int startupId, int linkId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds the active user with that email to the team, with a role or none. Creator or admin only.
    /// </summary>
    Task<StartupChange> AddMemberAsync(int userId, int startupId, string email, string? role, CancellationToken cancellationToken);

    /// <summary>
    /// Changes a team member's role; a blank role clears it. Creator or admin only.
    /// </summary>
    Task<StartupChange> SetMemberRoleAsync(int userId, int startupId, int memberUserId, string? role, CancellationToken cancellationToken);

    /// <summary>
    /// Removes a team member. The creator or an admin can remove anyone except the creator; any other member can
    /// remove themselves (Leave). If no active members are left, the startup becomes inactive.
    /// </summary>
    Task<StartupChange> RemoveMemberAsync(int userId, int startupId, int memberUserId, CancellationToken cancellationToken);

    /// <summary>
    /// Gives the creator role to another active team member, who then manages the team. The old creator stays on the
    /// team with their role. Creator or admin only.
    /// </summary>
    Task<StartupChange> TransferCreatorAsync(int userId, int startupId, int newCreatorUserId, CancellationToken cancellationToken);
}
