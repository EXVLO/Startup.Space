using StartupLab.Models.ViewModels.News;
using StartupLab.Services.FileStorage;
using StartupLab.Services.NewsItems;

namespace StartupLab.Services.NewsItems.Interfaces;

/// <summary>
/// News items with their photos, videos and tags. News has no <c>is_active</c>, so it is only hard deleted.
/// </summary>
public interface INewsService
{
    /// <summary>
    /// Gets one page of news, newest first, with the active tags to filter by. A missing or inactive
    /// <paramref name="tagId"/> shows all news. A page number outside the range shows the nearest page.
    /// </summary>
    Task<NewsListViewModel> GetNewsPageAsync(int? tagId, int page, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a news item with its photos, videos and tags, or null if not found.
    /// </summary>
    Task<NewsDetailsViewModel?> GetDetailsAsync(int newsId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a news item and returns it with its new id. New items are not featured.
    /// </summary>
    Task<NewsDetailsViewModel> CreateAsync(string title, string? description, CancellationToken cancellationToken);

    /// <summary>
    /// Changes a news item's title and description. Returns false if it doesn't exist.
    /// </summary>
    Task<bool> UpdateAsync(int newsId, string title, string? description, CancellationToken cancellationToken);

    /// <summary>
    /// Makes the news item the featured one, and every other news item not featured. Returns false if it doesn't exist.
    /// </summary>
    Task<bool> SetPrimaryAsync(int newsId, CancellationToken cancellationToken);

    /// <summary>
    /// Replaces the news item's tags. Ids of tags that don't exist or are inactive are skipped.
    /// Returns false if the news item doesn't exist.
    /// </summary>
    Task<bool> SetTagsAsync(int newsId, IReadOnlyCollection<int> tagIds, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a news item for good, with its photos, videos and tag links. Returns false if it doesn't exist.
    /// </summary>
    Task<bool> DeleteAsync(int newsId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a photo to the news item and returns it, or null if the news item doesn't exist. New photos are not primary.
    /// </summary>
    Task<NewsMediaItemViewModel?> AddPhotoAsync(int newsId, string addressKey, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Checks the upload (JPG, PNG or WebP, up to 5 MB and 40 megapixels) and adds it as a photo.
    /// </summary>
    Task<NewsFileChange> AddPhotoFileAsync(int newsId, FileUpload upload, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Opens a news photo for the browser, or null if it doesn't exist or the file is missing.
    /// </summary>
    Task<StoredFile?> OpenPhotoAsync(int newsId, int photoId, CancellationToken cancellationToken);

    /// <summary>
    /// Changes a photo's title, description and position. Returns false if it doesn't exist or belongs to another news item.
    /// </summary>
    Task<bool> UpdatePhotoAsync(int newsId, int photoId, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Makes the photo the news item's primary photo. Returns false if it doesn't exist or belongs to another news item.
    /// </summary>
    Task<bool> SetPrimaryPhotoAsync(int newsId, int photoId, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a photo. Returns false if it doesn't exist or belongs to another news item.
    /// </summary>
    Task<bool> DeletePhotoAsync(int newsId, int photoId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a video link to the news item and returns it, or null if the news item doesn't exist. The URL must be http or https.
    /// New videos are not primary.
    /// </summary>
    Task<NewsMediaItemViewModel?> AddVideoAsync(int newsId, string url, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Changes a video's link, title, description and position. The URL must be http or https.
    /// Returns false if it doesn't exist or belongs to another news item.
    /// </summary>
    Task<bool> UpdateVideoAsync(int newsId, int videoId, string url, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Makes the video the news item's primary video. Returns false if it doesn't exist or belongs to another news item.
    /// </summary>
    Task<bool> SetPrimaryVideoAsync(int newsId, int videoId, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a video. Returns false if it doesn't exist or belongs to another news item.
    /// </summary>
    Task<bool> DeleteVideoAsync(int newsId, int videoId, CancellationToken cancellationToken);
}
