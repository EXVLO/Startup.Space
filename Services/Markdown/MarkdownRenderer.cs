using System.Text;
using System.Text.Encodings.Web;
using Markdig;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using StartupLab.Services.Markdown.Interfaces;

namespace StartupLab.Services.Markdown;

/// <summary>
/// Implementation of <see cref="IMarkdownRenderer"/>.
/// </summary>
public class MarkdownRenderer : IMarkdownRenderer
{
    // Raw HTML in the Markdown is turned into text, so an author can't add their own tags.
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .DisableHtml()
        .Build();

    public string ToHtml(string? markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
        {
            return string.Empty;
        }

        var html = new StringBuilder();
        foreach (var block in Markdig.Markdown.Parse(markdown, Pipeline))
        {
            WriteBlock(html, block);
        }

        return html.ToString();
    }

    /// <summary>
    /// Writes one block. Every piece of the author's text is encoded before it is added.
    /// </summary>
    private static void WriteBlock(StringBuilder html, Block block)
    {
        switch (block)
        {
            case HeadingBlock heading:
                var level = Math.Clamp(heading.Level, 1, 6);
                html.Append("<h").Append(level).Append('>');
                WriteInlines(html, heading.Inline);
                html.Append("</h").Append(level).Append('>');
                break;
            case ParagraphBlock paragraph:
                html.Append("<p>");
                WriteInlines(html, paragraph.Inline);
                html.Append("</p>");
                break;
            case ListBlock list:
                var listTag = list.IsOrdered ? "ol" : "ul";
                html.Append('<').Append(listTag).Append('>');
                foreach (var item in list)
                {
                    WriteBlock(html, item);
                }

                html.Append("</").Append(listTag).Append('>');
                break;
            case ListItemBlock item:
                html.Append("<li>");
                foreach (var child in item)
                {
                    WriteBlock(html, child);
                }

                html.Append("</li>");
                break;
            case QuoteBlock quote:
                html.Append("<blockquote>");
                foreach (var child in quote)
                {
                    WriteBlock(html, child);
                }

                html.Append("</blockquote>");
                break;
            case FencedCodeBlock or CodeBlock:
                html.Append("<pre><code>");
                foreach (var line in ((CodeBlock)block).Lines)
                {
                    html.Append(Encode(line.ToString()));
                    html.Append('\n');
                }

                html.Append("</code></pre>");
                break;
            case ThematicBreakBlock:
                html.Append("<hr>");
                break;
            case ContainerBlock container:
                foreach (var child in container)
                {
                    WriteBlock(html, child);
                }

                break;
        }
    }

    /// <summary>
    /// Writes inline text. Links are kept only when they are http or https.
    /// </summary>
    private static void WriteInlines(StringBuilder html, ContainerInline? inline)
    {
        for (var child = inline?.FirstChild; child is not null; child = child.NextSibling)
        {
            switch (child)
            {
                case LiteralInline literal:
                    html.Append(Encode(literal.Content.ToString()));
                    break;
                case CodeInline code:
                    html.Append("<code>").Append(Encode(code.Content)).Append("</code>");
                    break;
                case EmphasisInline emphasis:
                    var tag = emphasis.DelimiterCount >= 2 ? "strong" : "em";
                    html.Append('<').Append(tag).Append('>');
                    WriteInlines(html, emphasis);
                    html.Append("</").Append(tag).Append('>');
                    break;
                case LinkInline link:
                    WriteLink(html, link);
                    break;
                case LineBreakInline:
                    html.Append("<br>");
                    break;
                case AutolinkInline autolink:
                    WriteAddress(html, autolink.Url, autolink.Url);
                    break;
                case HtmlInline or HtmlEntityInline:
                    html.Append(Encode(child.ToString()));
                    break;
                case ContainerInline container:
                    WriteInlines(html, container);
                    break;
            }
        }
    }

    private static void WriteLink(StringBuilder html, LinkInline link)
    {
        if (!IsHttp(link.Url))
        {
            WriteInlines(html, link);
            return;
        }

        if (link.IsImage)
        {
            html.Append("<img src=\"").Append(Encode(link.Url)).Append("\" alt=\"");
            WriteInlines(html, link);
            html.Append("\">");
            return;
        }

        html.Append("<a href=\"").Append(Encode(link.Url)).Append("\" rel=\"noopener noreferrer\">");
        WriteInlines(html, link);
        html.Append("</a>");
    }

    /// <summary>
    /// Writes a link when the address is http or https. Otherwise only the text is written by the caller.
    /// </summary>
    private static void WriteAddress(StringBuilder html, string? url, string? text)
    {
        if (!IsHttp(url))
        {
            if (text is not null)
            {
                html.Append(Encode(text));
            }

            return;
        }

        html.Append("<a href=\"").Append(Encode(url)).Append("\" rel=\"noopener noreferrer\">");
        html.Append(Encode(text ?? url));
        html.Append("</a>");
    }

    private static bool IsHttp(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

    private static string Encode(string? value) =>
        HtmlEncoder.Default.Encode(value ?? string.Empty);
}
