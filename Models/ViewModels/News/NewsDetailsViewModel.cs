using StartupLab.Models.ViewModels.Categories;

namespace StartupLab.Models.ViewModels.News;

/// <summary>
/// One news item with all its photos, videos and tags. Used to edit a news item.
/// </summary>
public class NewsDetailsViewModel
{
    public int Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string? Description { get; init; }

    /// <summary>
    /// <see cref="Description"/> turned into HTML that is safe to show.
    /// </summary>
    public string DescriptionHtml { get; init; } = string.Empty;

    public DateTime DateCreated { get; init; }

    public DateTime? DateModified { get; init; }

    /// <summary>
    /// True for the featured ("main") news item at the top of the News page.
    /// </summary>
    public bool IsPrimary { get; init; }

    /// <summary>
    /// Photos in display order. Empty when there are none.
    /// </summary>
    public IReadOnlyList<NewsMediaItemViewModel> Photos { get; init; } = [];

    /// <summary>
    /// Videos in display order. Empty when there are none.
    /// </summary>
    public IReadOnlyList<NewsMediaItemViewModel> Videos { get; init; } = [];

    /// <summary>
    /// The item's tags, sorted by id. Empty when it has none.
    /// </summary>
    public IReadOnlyList<TagItemViewModel> Tags { get; init; } = [];
}
