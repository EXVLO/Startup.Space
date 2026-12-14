namespace StartupLab.Models.ViewModels.Toolkit;

/// <summary>
/// One video on the Toolkit videos page.
/// </summary>
public class ToolkitVideoItemViewModel
{
    public int Id { get; init; }

    /// <summary>
    /// Link to the video.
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
}
