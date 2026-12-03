using StartupLab.Models.ViewModels.MyStartups;
using StartupLab.Models.ViewModels.Startups;

namespace StartupLab.Services.Startups.Interfaces;

/// <summary>
/// Startups: the public list and details, and creating, changing and deleting a startup and its founders,
/// categories, photos, videos, documents and links. Only the startup's active founders and admins may change it
/// (overview §7.4); every change method checks that first.
/// </summary>
public interface IStartupService
{
    /// <summary>
    /// Gets one page of active startups, sorted by name. <paramref name="search"/> matches part of the name.
    /// A missing or inactive category or founder is not applied. A page number outside the range shows the nearest page.
    /// </summary>
    Task<StartupListViewModel> GetStartupsPageAsync(string? search, int? categoryId, int? founderId, int page, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a startup with its founders, categories, photos, videos, documents and links, or null if not found.
    /// Inactive startups are returned too, so the Archive can link to them. <paramref name="userId"/> is the
    /// signed-in user, used only to fill <see cref="StartupDetailsViewModel.CanEdit"/>.
    /// </summary>
    Task<StartupDetailsViewModel?> GetDetailsAsync(int startupId, int? userId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the user's own startups, active and inactive, sorted by name, for My Startups.
    /// <paramref name="search"/> matches part of the name. A missing or inactive category is not applied.
    /// </summary>
    Task<MyStartupsViewModel> GetMyStartupsAsync(int userId, string? search, int? categoryId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the create form (when <paramref name="startupId"/> is null) or the edit form for a startup, with the
    /// categories to choose from. Returns null if the startup doesn't exist or the user may not change it.
    /// </summary>
    Task<StartupFormViewModel?> GetFormAsync(int userId, int? startupId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks whether the user may change the startup: they are active and either one of its active founders or an admin.
    /// Returns false if the startup or the user doesn't exist.
    /// </summary>
    Task<bool> CanEditAsync(int startupId, int userId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a startup with the user as its first founder and returns its new id, or null if the user doesn't exist or is inactive.
    /// <paramref name="role"/> is the user's role in the startup, for example CEO, or null.
    /// </summary>
    Task<int?> CreateAsync(int userId, string name, string? description, string? role, CancellationToken cancellationToken);

    /// <summary>
    /// Changes the startup's name and description.
    /// </summary>
    Task<StartupChange> UpdateAsync(int userId, int startupId, string name, string? description, CancellationToken cancellationToken);

    /// <summary>
    /// Makes an inactive startup active again, so it leaves the Archive.
    /// </summary>
    Task<StartupChange> ActivateAsync(int userId, int startupId, CancellationToken cancellationToken);

    /// <summary>
    /// Makes the startup inactive (soft delete), which moves it to the Archive.
    /// </summary>
    Task<StartupChange> DeactivateAsync(int userId, int startupId, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes the startup for good (hard delete), with everything that belongs to it. Only admins may do this.
    /// </summary>
    Task<StartupChange> DeleteAsync(int userId, int startupId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds another user as a founder with their role in the startup, or null for no role.
    /// Returns <see cref="StartupChange.NotFound"/> if that user doesn't exist or is inactive.
    /// </summary>
    Task<StartupChange> AddFounderAsync(int userId, int startupId, int founderUserId, string? role, CancellationToken cancellationToken);

    /// <summary>
    /// Removes a founder. If no active founders are left, the startup becomes inactive.
    /// Returns <see cref="StartupChange.NotFound"/> if that user wasn't a founder.
    /// </summary>
    Task<StartupChange> RemoveFounderAsync(int userId, int startupId, int founderUserId, CancellationToken cancellationToken);

    /// <summary>
    /// Replaces the startup's categories. Ids of categories that don't exist or are inactive are skipped.
    /// </summary>
    Task<StartupChange> SetCategoriesAsync(int userId, int startupId, IReadOnlyCollection<int> categoryIds, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a photo to the startup. New photos are not primary.
    /// </summary>
    Task<StartupChange> AddPhotoAsync(int userId, int startupId, string addressKey, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Changes a photo's title, description and position.
    /// </summary>
    Task<StartupChange> UpdatePhotoAsync(int userId, int startupId, int photoId, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Makes the photo the startup's primary photo, and every other photo of the startup not primary.
    /// </summary>
    Task<StartupChange> SetPrimaryPhotoAsync(int userId, int startupId, int photoId, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a photo.
    /// </summary>
    Task<StartupChange> DeletePhotoAsync(int userId, int startupId, int photoId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a video to the startup.
    /// </summary>
    Task<StartupChange> AddVideoAsync(int userId, int startupId, string addressKey, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Changes a video's title, description and position.
    /// </summary>
    Task<StartupChange> UpdateVideoAsync(int userId, int startupId, int videoId, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a video.
    /// </summary>
    Task<StartupChange> DeleteVideoAsync(int userId, int startupId, int videoId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a document to the startup.
    /// </summary>
    Task<StartupChange> AddDocumentAsync(int userId, int startupId, string addressKey, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Changes a document's title, description and position.
    /// </summary>
    Task<StartupChange> UpdateDocumentAsync(int userId, int startupId, int documentId, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a document.
    /// </summary>
    Task<StartupChange> DeleteDocumentAsync(int userId, int startupId, int documentId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a link to the startup. The URL must be an absolute http or https address.
    /// </summary>
    Task<StartupChange> AddLinkAsync(int userId, int startupId, string url, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Changes a link's URL, title, description and position. The URL must be an absolute http or https address.
    /// </summary>
    Task<StartupChange> UpdateLinkAsync(int userId, int startupId, int linkId, string url, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a link.
    /// </summary>
    Task<StartupChange> DeleteLinkAsync(int userId, int startupId, int linkId, CancellationToken cancellationToken);
}
