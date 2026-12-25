namespace StartupLab.Models.ViewModels.Startups;

/// <summary>
/// One photo, video or document of a startup.
/// </summary>
public class StartupMediaItemViewModel
{
    public int Id { get; init; }

    /// <summary>
    /// Key of the stored file. Its format is not decided yet.
    /// </summary>
    public string AddressKey { get; init; } = string.Empty;

    /// <summary>
    /// Where the browser loads the picture or video.
    /// </summary>
    public string? Url { get; init; }

    public string? Title { get; init; }

    public string? Description { get; init; }

    /// <summary>
    /// Position in the list. Lower numbers come first.
    /// </summary>
    public int DisplayOrder { get; init; }

    /// <summary>
    /// True for the startup's main photo. Always false for videos and documents.
    /// </summary>
    public bool IsPrimary { get; init; }
}
