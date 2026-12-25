using StartupLab.Models.ViewModels.Categories;

namespace StartupLab.Models.ViewModels.News;

/// <summary>
/// One news item in the News grid or the featured area.
/// </summary>
public class NewsCardViewModel
{
    public int Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string? Description { get; init; }

    /// <summary>
    /// <see cref="Description"/> turned into HTML that is safe to show.
    /// </summary>
    public string DescriptionHtml { get; init; } = string.Empty;

    public DateTime DateCreated { get; init; }

    /// <summary>
    /// True for the featured ("main") news item at the top of the News page.
    /// </summary>
    public bool IsPrimary { get; init; }

    /// <summary>
    /// Key of the primary photo's stored file, or null if the item has no primary photo.
    /// </summary>
    public string? PrimaryPhotoAddressKey { get; init; }

    /// <summary>
    /// Id of the primary photo, used for its address <c>/News/{id}/Photos/{photoId}</c>. Null when there is none.
    /// </summary>
    public int? PrimaryPhotoId { get; init; }

    /// <summary>
    /// The item's tags, sorted by id. Empty when it has none.
    /// </summary>
    public IReadOnlyList<TagItemViewModel> Tags { get; init; } = [];
}
