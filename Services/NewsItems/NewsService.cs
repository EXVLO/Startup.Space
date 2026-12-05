using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.Categories;
using StartupLab.Models.ViewModels.News;
using StartupLab.Repositories.NewsItems.Interfaces;
using StartupLab.Repositories.NewsPhotos.Interfaces;
using StartupLab.Repositories.NewsVideos.Interfaces;
using StartupLab.Repositories.Tags.Interfaces;
using StartupLab.Services.FileStorage.Interfaces;
using StartupLab.Services.NewsItems.Interfaces;

namespace StartupLab.Services.NewsItems;

/// <summary>
/// Implementation of <see cref="INewsService"/>.
/// </summary>
public class NewsService(INewsReadRepository newsReadRepository, INewsWriteRepository newsWriteRepository, INewsPhotoWriteRepository photoWriteRepository, INewsVideoWriteRepository videoWriteRepository, ITagReadRepository tagReadRepository, IFileStorageService fileStorage) : INewsService
{
    // Page size is still open (Q-NEWS-6).
    private const int PageSize = 12;
    private const int MaxTags = 200;

    public async Task<NewsListViewModel> GetNewsPageAsync(int? tagId, int page, CancellationToken cancellationToken)
    {
        var tags = await tagReadRepository.GetTagsAsync(true, 0, MaxTags, cancellationToken);
        if (tagId is not null && !tags.Any(t => t.Id == tagId))
        {
            tagId = null;
        }

        var total = await newsReadRepository.CountNewsAsync(tagId, cancellationToken);
        var totalPages = Math.Max(1, (total + PageSize - 1) / PageSize);
        page = Math.Clamp(page, 1, totalPages);

        var news = await newsReadRepository.GetNewsAsync(tagId, (page - 1) * PageSize, PageSize, cancellationToken);

        NewsCardViewModel? featured = null;
        if (page == 1 && tagId is null)
        {
            var primary = await newsReadRepository.GetPrimaryAsync(cancellationToken);
            featured = primary is null ? null : ToCard(primary);
        }

        return new NewsListViewModel
        {
            Featured = featured,
            Items = news.Select(ToCard).ToList(),
            Tags = tags.Select(ToTag).ToList(),
            SelectedTagId = tagId,
            Page = page,
            TotalPages = totalPages
        };
    }

    public async Task<NewsDetailsViewModel?> GetDetailsAsync(int newsId, CancellationToken cancellationToken)
    {
        var news = await newsReadRepository.GetDetailsAsync(newsId, cancellationToken);
        return news is null ? null : ToDetails(news);
    }

    public async Task<NewsDetailsViewModel> CreateAsync(string title, string? description, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        var news = await newsWriteRepository.CreateAsync(title.Trim(), Clean(description), cancellationToken);
        return ToDetails(news);
    }

    public async Task<bool> UpdateAsync(int newsId, string title, string? description, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        return await newsWriteRepository.UpdateAsync(newsId, title.Trim(), Clean(description), cancellationToken);
    }

    public async Task<bool> SetPrimaryAsync(int newsId, CancellationToken cancellationToken) =>
        await newsWriteRepository.SetPrimaryAsync(newsId, cancellationToken);

    public async Task<bool> SetTagsAsync(int newsId, IReadOnlyCollection<int> tagIds, CancellationToken cancellationToken)
    {
        var activeTagIds = (await tagReadRepository.GetTagsAsync(true, 0, MaxTags, cancellationToken))
            .Select(t => t.Id)
            .ToHashSet();

        var allowedTagIds = tagIds
            .Where(activeTagIds.Contains)
            .Distinct()
            .ToList();

        return await newsWriteRepository.SetTagsAsync(newsId, allowedTagIds, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int newsId, CancellationToken cancellationToken)
    {
        var addressKeys = await newsWriteRepository.DeleteAsync(newsId, cancellationToken);
        if (addressKeys is null)
        {
            return false;
        }

        foreach (var addressKey in addressKeys)
        {
            fileStorage.Delete(addressKey);
        }

        return true;
    }

    public async Task<NewsMediaItemViewModel?> AddPhotoAsync(int newsId, string addressKey, string? title, string? description, int displayOrder, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(addressKey);

        if (await newsReadRepository.GetByIdAsync(newsId, cancellationToken) is null)
        {
            return null;
        }

        var photo = await photoWriteRepository.AddAsync(newsId, addressKey.Trim(), Clean(title), Clean(description), displayOrder, cancellationToken);
        return ToMedia(photo);
    }

    public async Task<bool> UpdatePhotoAsync(int newsId, int photoId, string? title, string? description, int displayOrder, CancellationToken cancellationToken) =>
        await photoWriteRepository.UpdateAsync(newsId, photoId, Clean(title), Clean(description), displayOrder, cancellationToken);

    public async Task<bool> SetPrimaryPhotoAsync(int newsId, int photoId, CancellationToken cancellationToken) =>
        await photoWriteRepository.SetPrimaryAsync(newsId, photoId, cancellationToken);

    public async Task<bool> DeletePhotoAsync(int newsId, int photoId, CancellationToken cancellationToken) =>
        DeleteFile(await photoWriteRepository.DeleteAsync(newsId, photoId, cancellationToken));

    public async Task<NewsMediaItemViewModel?> AddVideoAsync(int newsId, string addressKey, string? title, string? description, int displayOrder, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(addressKey);

        if (await newsReadRepository.GetByIdAsync(newsId, cancellationToken) is null)
        {
            return null;
        }

        var video = await videoWriteRepository.AddAsync(newsId, addressKey.Trim(), Clean(title), Clean(description), displayOrder, cancellationToken);
        return ToMedia(video);
    }

    public async Task<bool> UpdateVideoAsync(int newsId, int videoId, string? title, string? description, int displayOrder, CancellationToken cancellationToken) =>
        await videoWriteRepository.UpdateAsync(newsId, videoId, Clean(title), Clean(description), displayOrder, cancellationToken);

    public async Task<bool> SetPrimaryVideoAsync(int newsId, int videoId, CancellationToken cancellationToken) =>
        await videoWriteRepository.SetPrimaryAsync(newsId, videoId, cancellationToken);

    public async Task<bool> DeleteVideoAsync(int newsId, int videoId, CancellationToken cancellationToken) =>
        DeleteFile(await videoWriteRepository.DeleteAsync(newsId, videoId, cancellationToken));

    /// <summary>
    /// Deletes the stored file of a removed photo or video. Returns false when nothing was removed.
    /// </summary>
    private bool DeleteFile(string? addressKey)
    {
        if (addressKey is null)
        {
            return false;
        }

        fileStorage.Delete(addressKey);
        return true;
    }

    /// <summary>
    /// Trims a text value and turns a blank one into null.
    /// </summary>
    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static NewsCardViewModel ToCard(News news) =>
        new()
        {
            Id = news.Id,
            Title = news.Title,
            Description = news.Description,
            DateCreated = news.DateCreated,
            IsPrimary = news.IsPrimary,
            PrimaryPhotoAddressKey = news.Photos.FirstOrDefault(p => p.IsPrimary)?.AddressKey,
            Tags = news.NewsTags
                .Where(nt => nt.Tag.IsActive)
                .Select(nt => ToTag(nt.Tag))
                .ToList()
        };

    private static NewsDetailsViewModel ToDetails(News news) =>
        new()
        {
            Id = news.Id,
            Title = news.Title,
            Description = news.Description,
            DateCreated = news.DateCreated,
            DateModified = news.DateModified,
            IsPrimary = news.IsPrimary,
            Photos = news.Photos.Select(ToMedia).ToList(),
            Videos = news.Videos.Select(ToMedia).ToList(),
            Tags = news.NewsTags.Select(nt => ToTag(nt.Tag)).ToList()
        };

    private static NewsMediaItemViewModel ToMedia(NewsPhoto photo) =>
        new()
        {
            Id = photo.Id,
            AddressKey = photo.AddressKey,
            Title = photo.Title,
            Description = photo.Description,
            DisplayOrder = photo.DisplayOrder,
            IsPrimary = photo.IsPrimary
        };

    private static NewsMediaItemViewModel ToMedia(NewsVideo video) =>
        new()
        {
            Id = video.Id,
            AddressKey = video.AddressKey,
            Title = video.Title,
            Description = video.Description,
            DisplayOrder = video.DisplayOrder,
            IsPrimary = video.IsPrimary
        };

    private static TagItemViewModel ToTag(Tag tag) =>
        new()
        {
            Id = tag.Id,
            Title = tag.Title,
            Description = tag.Description,
            IsActive = tag.IsActive
        };
}
