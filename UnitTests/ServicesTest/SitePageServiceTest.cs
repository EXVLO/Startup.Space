using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Repositories.SitePages.Interfaces;
using StartupLab.Services.Markdown;
using StartupLab.Services.SitePages;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="SitePageService"/>.
/// </summary>
public class SitePageServiceTest
{
    private readonly ISitePageReadRepository read = Substitute.For<ISitePageReadRepository>();
    private readonly ISitePageWriteRepository write = Substitute.For<ISitePageWriteRepository>();
    private readonly SitePageService service;

    public SitePageServiceTest()
    {
        service = new SitePageService(read, write, new MarkdownRenderer());
    }

    [Fact]
    public async Task Get_ReturnsNullWhenTheSlugDoesNotExist()
    {
        read.GetBySlugAsync("missing", Arg.Any<CancellationToken>()).Returns((SitePage?)null);

        Assert.Null(await service.GetAsync("missing", CancellationToken.None));
    }

    [Fact]
    public async Task Get_RendersTheMarkdown()
    {
        read.GetBySlugAsync("faq", Arg.Any<CancellationToken>())
            .Returns(new SitePage { Slug = "faq", Title = "FAQ", Content = "**Hello**" });

        var page = await service.GetAsync("faq", CancellationToken.None);

        Assert.NotNull(page);
        Assert.Contains("<strong>Hello</strong>", page.ContentHtml);
        Assert.DoesNotContain("<script", page.ContentHtml);
    }

    [Fact]
    public async Task Update_TrimsTheTitleAndReturnsWhetherTheRowWasSaved()
    {
        write.UpdateAsync("privacy", "Privacy Policy", "Text", Arg.Any<CancellationToken>()).Returns(true);

        Assert.True(await service.UpdateAsync("privacy", " Privacy Policy ", "Text", CancellationToken.None));
    }

    [Fact]
    public async Task Update_RejectsABlankTitle()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateAsync("privacy", "  ", "Text", CancellationToken.None));
        await write.DidNotReceiveWithAnyArgs().UpdateAsync(null!, null!, null!, CancellationToken.None);
    }
}
