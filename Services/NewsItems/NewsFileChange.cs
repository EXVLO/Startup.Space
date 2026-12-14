namespace StartupLab.Services.NewsItems;

/// <summary>
/// Result of adding a news photo.
/// </summary>
public enum NewsFileChange
{
    /// <summary>
    /// The photo was saved.
    /// </summary>
    Saved,

    /// <summary>
    /// The news item doesn't exist.
    /// </summary>
    NotFound,

    /// <summary>
    /// The file has the wrong type, is too big, or can't be read as an image.
    /// </summary>
    InvalidFile
}
