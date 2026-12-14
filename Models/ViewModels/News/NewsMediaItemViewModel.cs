namespace StartupLab.Models.ViewModels.News;

/// <summary>
/// One photo or video of a news item.
/// </summary>
public class NewsMediaItemViewModel
{
    public int Id { get; init; }

    /// <summary>
    /// Key of the stored photo. Empty for a video, which uses <see cref="Url"/> instead.
    /// </summary>
    public string AddressKey { get; init; } = string.Empty;

    /// <summary>
    /// Link to a video. Empty for a photo.
    /// </summary>
    public string Url { get; init; } = string.Empty;

    /// <summary>
    /// A YouTube or Vimeo embed address, or null when the link can't be embedded.
    /// </summary>
    public string? EmbedUrl { get; init; }

    public string? Title { get; init; }

    public string? Description { get; init; }

    /// <summary>
    /// Position in the list. Lower numbers come first.
    /// </summary>
    public int DisplayOrder { get; init; }

    /// <summary>
    /// True for the news item's main photo or video.
    /// </summary>
    public bool IsPrimary { get; init; }
}
