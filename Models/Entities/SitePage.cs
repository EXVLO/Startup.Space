namespace StartupLab.Models.Entities;

/// <summary>
/// A page whose text an admin edits, such as the Privacy Policy or the FAQ.
/// </summary>
public class SitePage
{
    public int Id { get; set; }

    /// <summary>
    /// The address of the page, for example <c>privacy</c> or <c>faq</c>.
    /// </summary>
    public string Slug { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The page text, written in Markdown.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    public DateTime? DateModified { get; set; }
}
