using StartupLab.Models.ViewModels.Categories;

namespace StartupLab.Models.ViewModels.News;

/// <summary>
/// Data for the News page (<c>/News</c>): the featured item, one page of news and the tag filter.
/// </summary>
public class NewsListViewModel
{
    /// <summary>
    /// The featured news item, or null if none is featured. Only filled on the first page without a tag filter.
    /// </summary>
    public NewsCardViewModel? Featured { get; init; }

    /// <summary>
    /// News items on this page, newest first. Empty when there are none.
    /// </summary>
    public IReadOnlyList<NewsCardViewModel> Items { get; init; } = [];

    /// <summary>
    /// Active tags to filter by, sorted by title.
    /// </summary>
    public IReadOnlyList<TagItemViewModel> Tags { get; init; } = [];

    /// <summary>
    /// The tag the list is filtered by, or null for all news.
    /// </summary>
    public int? SelectedTagId { get; init; }

    /// <summary>
    /// The current page, starting at 1.
    /// </summary>
    public int Page { get; init; }

    /// <summary>
    /// How many pages there are. At least 1, even when there is no news.
    /// </summary>
    public int TotalPages { get; init; }
}
