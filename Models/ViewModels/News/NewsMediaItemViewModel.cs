namespace StartupLab.Models.ViewModels.News;

/// <summary>
/// One photo or video of a news item.
/// </summary>
public class NewsMediaItemViewModel
{
    public int Id { get; init; }

    /// <summary>
    /// Key of the stored file. Its format is not decided yet.
    /// </summary>
    public string AddressKey { get; init; } = string.Empty;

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
