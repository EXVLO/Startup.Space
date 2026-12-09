using Ganss.Xss;
using Markdig;
using StartupLab.Services.Markdown.Interfaces;

namespace StartupLab.Services.Markdown;

/// <summary>
/// Implementation of <see cref="IMarkdownRenderer"/>.
/// </summary>
public class MarkdownRenderer : IMarkdownRenderer
{
    // Markdig keeps HTML that an author typed. The sanitizer below removes anything that isn't safe.
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder().Build();

    private readonly HtmlSanitizer sanitizer = new();

    public MarkdownRenderer()
    {
        sanitizer.AllowedSchemes.Remove("javascript");
        sanitizer.AllowedAttributes.Remove("onerror");
        sanitizer.AllowedAttributes.Remove("onload");
        sanitizer.AllowedAttributes.Remove("onclick");
    }

    public string ToHtml(string? markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
        {
            return string.Empty;
        }

        return sanitizer.Sanitize(Markdig.Markdown.ToHtml(markdown, Pipeline));
    }
}
