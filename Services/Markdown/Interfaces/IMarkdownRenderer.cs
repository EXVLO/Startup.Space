namespace StartupLab.Services.Markdown.Interfaces;

/// <summary>
/// Turns Markdown into HTML that is safe to show on a page.
/// </summary>
public interface IMarkdownRenderer
{
    /// <summary>
    /// Turns Markdown into HTML. A blank value becomes an empty string.
    /// Script tags, javascript links and event attributes are removed.
    /// </summary>
    string ToHtml(string? markdown);
}
