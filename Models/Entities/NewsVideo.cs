namespace StartupLab.Models.Entities;

/// <summary>
/// A video in a news item.
/// </summary>
public class NewsVideo
{
    public int Id { get; set; }

    public int NewsId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    /// <summary>
    /// Link to the video, for example a YouTube address.
    /// </summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// Position in the list. Lower numbers come first.
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// True for the news item's main video.
    /// </summary>
    public bool IsPrimary { get; set; }

    public DateTime DateCreated { get; set; }

    public News News { get; set; } = null!;
}
