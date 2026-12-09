using StartupLab.Services.Markdown;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="MarkdownRenderer"/>.
/// </summary>
public class MarkdownRendererTest
{
    private readonly MarkdownRenderer renderer = new();

    [Fact]
    public void ToHtml_RendersMarkdownAndDropsABlankValue()
    {
        Assert.Equal(string.Empty, renderer.ToHtml("  "));
        Assert.Contains("<strong>bold</strong>", renderer.ToHtml("**bold**"));
    }

    [Fact]
    public void ToHtml_RemovesScriptsJavascriptLinksAndEventAttributes()
    {
        var html = renderer.ToHtml("<script>alert(1)</script>\n\n[click](javascript:alert(1))\n\n<img src=\"x\" onerror=\"alert(1)\">");

        Assert.DoesNotContain("<script", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("javascript:", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("onerror", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("alert(1)", html, StringComparison.OrdinalIgnoreCase);
    }
}
