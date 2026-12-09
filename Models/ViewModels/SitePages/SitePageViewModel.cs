namespace StartupLab.Models.ViewModels.SitePages;

/// <summary>
/// A page whose text an admin edits, ready to show.
/// </summary>
public class SitePageViewModel
{
    public string Slug { get; init; } = string.Empty;

    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// The page text, written in Markdown.
    /// </summary>
    public string Content { get; init; } = string.Empty;

    /// <summary>
    /// <see cref="Content"/> turned into HTML that is safe to show.
    /// </summary>
    public string ContentHtml { get; init; } = string.Empty;
}
