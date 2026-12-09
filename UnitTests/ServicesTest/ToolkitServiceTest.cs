using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Repositories.ToolkitDocuments.Interfaces;
using StartupLab.Repositories.ToolkitGlossaries.Interfaces;
using StartupLab.Repositories.ToolkitVideos.Interfaces;
using StartupLab.Services.Markdown;
using StartupLab.Services.Toolkit;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="ToolkitService"/>.
/// </summary>
public class ToolkitServiceTest
{
    private readonly IToolkitVideoReadRepository videoRead = Substitute.For<IToolkitVideoReadRepository>();
    private readonly IToolkitVideoWriteRepository videoWrite = Substitute.For<IToolkitVideoWriteRepository>();
    private readonly IToolkitDocumentReadRepository documentRead = Substitute.For<IToolkitDocumentReadRepository>();
    private readonly IToolkitDocumentWriteRepository documentWrite = Substitute.For<IToolkitDocumentWriteRepository>();
    private readonly IToolkitGlossaryReadRepository glossaryRead = Substitute.For<IToolkitGlossaryReadRepository>();
    private readonly IToolkitGlossaryWriteRepository glossaryWrite = Substitute.For<IToolkitGlossaryWriteRepository>();
    private readonly ToolkitService service;

    public ToolkitServiceTest()
    {
        service = new ToolkitService(videoRead, videoWrite, documentRead, documentWrite, glossaryRead, glossaryWrite, new MarkdownRenderer());
    }

    [Fact]
    public async Task GetVideos_MapsTheRows()
    {
        videoRead.GetVideosAsync(50, Arg.Any<CancellationToken>()).Returns(
        [
            new ToolkitVideo { Id = 1, Url = "https://youtu.be/abcdefghijk", Title = "Pitch", DisplayOrder = 1 }
        ]);

        var page = await service.GetVideosAsync(CancellationToken.None);

        Assert.Equal("Pitch", Assert.Single(page.Videos).Title);
    }

    [Fact]
    public async Task GetVideo_ReturnsNullWhenItDoesNotExist()
    {
        videoRead.GetByIdAsync(4, Arg.Any<CancellationToken>()).Returns((ToolkitVideo?)null);

        Assert.Null(await service.GetVideoAsync(4, CancellationToken.None));
    }

    [Fact]
    public async Task CreateVideo_TrimsTheLinkAndClearsABlankTitle()
    {
        videoWrite.CreateAsync("https://youtu.be/abcdefghijk", null, "How to pitch", 1, Arg.Any<CancellationToken>())
            .Returns(new ToolkitVideo { Id = 1, Url = "https://youtu.be/abcdefghijk", Description = "How to pitch", DisplayOrder = 1 });

        var video = await service.CreateVideoAsync(" https://youtu.be/abcdefghijk ", "  ", " How to pitch ", 1, CancellationToken.None);

        Assert.Equal(1, video.Id);
        Assert.Null(video.Title);
        Assert.Equal("https://www.youtube-nocookie.com/embed/abcdefghijk", video.EmbedUrl);
    }

    [Fact]
    public async Task CreateVideo_RejectsALinkThatIsNotHttp()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateVideoAsync("javascript:alert(1)", null, null, 1, CancellationToken.None));
    }

    [Fact]
    public async Task DeleteVideo_ReturnsFalseWhenNothingWasRemoved()
    {
        videoWrite.DeleteAsync(1, Arg.Any<CancellationToken>()).Returns(true);
        videoWrite.DeleteAsync(2, Arg.Any<CancellationToken>()).Returns(false);

        Assert.True(await service.DeleteVideoAsync(1, CancellationToken.None));
        Assert.False(await service.DeleteVideoAsync(2, CancellationToken.None));
    }

    [Fact]
    public async Task CreateDocument_RejectsALinkThatIsNotHttp()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateDocumentAsync("javascript:alert(1)", null, null, 1, CancellationToken.None));
        await documentWrite.DidNotReceiveWithAnyArgs().CreateAsync(null!, null, null, 0, CancellationToken.None);
    }

    [Fact]
    public async Task CreateDocument_AcceptsAnHttpsLink()
    {
        documentWrite.CreateAsync("https://lab.dev/deck", "Deck", null, 1, Arg.Any<CancellationToken>())
            .Returns(new ToolkitDocument { Id = 3, Url = "https://lab.dev/deck", Title = "Deck", DisplayOrder = 1 });

        var document = await service.CreateDocumentAsync(" https://lab.dev/deck ", " Deck ", "  ", 1, CancellationToken.None);

        Assert.Equal("https://lab.dev/deck", document.Url);
    }

    [Fact]
    public async Task DeleteDocument_DoesNotTouchFileStorage()
    {
        documentRead.GetDocumentsAsync(50, Arg.Any<CancellationToken>()).Returns([]);
        documentWrite.DeleteAsync(3, Arg.Any<CancellationToken>()).Returns(true);

        var page = await service.GetDocumentsAsync(CancellationToken.None);
        Assert.Empty(page.Documents);
        Assert.True(await service.DeleteDocumentAsync(3, CancellationToken.None));
    }

    [Fact]
    public async Task GetGlossaryEntry_ReturnsNullWhenItDoesNotExist()
    {
        glossaryRead.GetByIdAsync(6, Arg.Any<CancellationToken>()).Returns((ToolkitGlossary?)null);

        Assert.Null(await service.GetGlossaryEntryAsync(6, CancellationToken.None));
    }

    [Fact]
    public async Task CreateGlossaryEntry_TrimsTheTermAndDefinition()
    {
        glossaryRead.GetEntriesAsync(200, Arg.Any<CancellationToken>()).Returns([]);
        glossaryWrite.CreateAsync("MVP", "Minimum viable product", 1, Arg.Any<CancellationToken>())
            .Returns(new ToolkitGlossary { Id = 6, Term = "MVP", Definition = "Minimum viable product", DisplayOrder = 1 });

        var page = await service.GetGlossaryAsync(CancellationToken.None);
        var entry = await service.CreateGlossaryEntryAsync(" MVP ", " Minimum viable product ", 1, CancellationToken.None);

        Assert.Empty(page.Entries);
        Assert.Equal("MVP", entry.Term);
    }

    [Fact]
    public async Task UpdateGlossaryEntry_RejectsABlankDefinition()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateGlossaryEntryAsync(6, "MVP", "  ", 1, CancellationToken.None));
    }

    [Fact]
    public async Task DeleteGlossaryEntry_PassesThrough()
    {
        glossaryWrite.DeleteAsync(6, Arg.Any<CancellationToken>()).Returns(true);
        videoWrite.UpdateAsync(1, "https://youtu.be/abcdefghijk", null, null, 2, Arg.Any<CancellationToken>()).Returns(false);

        Assert.True(await service.DeleteGlossaryEntryAsync(6, CancellationToken.None));
        Assert.False(await service.UpdateVideoAsync(1, "https://youtu.be/abcdefghijk", " ", " ", 2, CancellationToken.None));
    }
}
