using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Repositories.NewsItems.Interfaces;
using StartupLab.Repositories.NewsPhotos.Interfaces;
using StartupLab.Repositories.NewsVideos.Interfaces;
using StartupLab.Repositories.Tags.Interfaces;
using StartupLab.Services.FileStorage.Interfaces;
using StartupLab.Services.Markdown;
using StartupLab.Services.NewsItems;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="NewsService"/>.
/// </summary>
public class NewsServiceTest
{
    private readonly INewsReadRepository newsRead = Substitute.For<INewsReadRepository>();
    private readonly INewsWriteRepository newsWrite = Substitute.For<INewsWriteRepository>();
    private readonly INewsPhotoWriteRepository photos = Substitute.For<INewsPhotoWriteRepository>();
    private readonly INewsPhotoReadRepository photoRead = Substitute.For<INewsPhotoReadRepository>();
    private readonly INewsVideoWriteRepository videos = Substitute.For<INewsVideoWriteRepository>();
    private readonly ITagReadRepository tags = Substitute.For<ITagReadRepository>();
    private readonly IFileStorageService files = Substitute.For<IFileStorageService>();
    private readonly NewsService service;

    public NewsServiceTest()
    {
        service = new NewsService(newsRead, newsWrite, photos, photoRead, videos, tags, files, new MarkdownRenderer());
        tags.GetTagsAsync(true, 0, 200, Arg.Any<CancellationToken>()).Returns([new Tag { Id = 1, Title = "Launch", IsActive = true }]);
        newsRead.CountNewsAsync(Arg.Any<int?>(), Arg.Any<CancellationToken>()).Returns(0);
        newsRead.GetNewsAsync(Arg.Any<int?>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns([]);
    }

    [Fact]
    public async Task GetNewsPage_IgnoresAMissingTagAndShowsTheFeaturedItemOnTheFirstPage()
    {
        var featured = new News
        {
            Id = 3,
            Title = "Opening",
            IsPrimary = true,
            DateCreated = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc),
            Photos = [new NewsPhoto { IsPrimary = true, AddressKey = "news/3.jpg" }],
            NewsTags = [new NewsTag { Tag = new Tag { Id = 1, Title = "Launch", IsActive = true } }]
        };
        newsRead.GetPrimaryAsync(Arg.Any<CancellationToken>()).Returns(featured);

        var page = await service.GetNewsPageAsync(99, 1, CancellationToken.None);

        Assert.Null(page.SelectedTagId);
        Assert.Equal("Opening", page.Featured!.Title);
        Assert.Equal("news/3.jpg", page.Featured.PrimaryPhotoAddressKey);
        Assert.Equal("Launch", Assert.Single(page.Featured.Tags).Title);
        Assert.Equal(1, page.TotalPages);
    }

    [Fact]
    public async Task GetNewsPage_SkipsTheFeaturedItemWhenATagIsSelected()
    {
        newsRead.CountNewsAsync(1, Arg.Any<CancellationToken>()).Returns(13);

        var page = await service.GetNewsPageAsync(1, 2, CancellationToken.None);

        Assert.Null(page.Featured);
        Assert.Equal(1, page.SelectedTagId);
        Assert.Equal(2, page.Page);
        Assert.Equal(2, page.TotalPages);
        await newsRead.DidNotReceive().GetPrimaryAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetDetails_ReturnsNullWhenTheItemDoesNotExist()
    {
        newsRead.GetDetailsAsync(3, Arg.Any<CancellationToken>()).Returns((News?)null);

        Assert.Null(await service.GetDetailsAsync(3, CancellationToken.None));
    }

    [Fact]
    public async Task Create_TrimsTheTitleAndClearsABlankDescription()
    {
        newsWrite.CreateAsync("Opening", null, Arg.Any<CancellationToken>())
            .Returns(new News { Id = 3, Title = "Opening" });

        var news = await service.CreateAsync(" Opening ", "  ", CancellationToken.None);

        Assert.Equal(3, news.Id);
        Assert.Empty(news.Photos);
    }

    [Fact]
    public async Task Create_RejectsABlankTitle()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync("  ", null, CancellationToken.None));
    }

    [Fact]
    public async Task SetTags_KeepsOnlyActiveTags()
    {
        newsWrite.SetTagsAsync(3, Arg.Is<IReadOnlyCollection<int>>(ids => ids.SequenceEqual(new[] { 1 })), Arg.Any<CancellationToken>()).Returns(true);

        Assert.True(await service.SetTagsAsync(3, [1, 1, 99], CancellationToken.None));
    }

    [Fact]
    public async Task Delete_DeletesStoredFilesAndReturnsFalseWhenNothingWasRemoved()
    {
        newsWrite.DeleteAsync(3, Arg.Any<CancellationToken>()).Returns(["news/3.jpg", "news/3.mp4"]);
        newsWrite.DeleteAsync(4, Arg.Any<CancellationToken>()).Returns((IReadOnlyList<string>?)null);

        Assert.True(await service.DeleteAsync(3, CancellationToken.None));
        Assert.False(await service.DeleteAsync(4, CancellationToken.None));
        files.Received(1).Delete("news/3.jpg");
        files.Received(1).Delete("news/3.mp4");
    }

    [Fact]
    public async Task AddPhoto_ReturnsNullWhenTheNewsItemDoesNotExist()
    {
        newsRead.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns((News?)null);

        Assert.Null(await service.AddPhotoAsync(3, "news/3.jpg", null, null, 1, CancellationToken.None));
        await photos.DidNotReceiveWithAnyArgs().AddAsync(0, null!, null, null, 0, CancellationToken.None);
    }

    [Fact]
    public async Task AddPhoto_TrimsTheKey()
    {
        newsRead.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(new News { Id = 3 });
        photos.AddAsync(3, "news/3.jpg", null, "Hall", 1, Arg.Any<CancellationToken>())
            .Returns(new NewsPhoto { Id = 8, AddressKey = "news/3.jpg", Description = "Hall", DisplayOrder = 1 });

        var photo = await service.AddPhotoAsync(3, " news/3.jpg ", "  ", " Hall ", 1, CancellationToken.None);

        Assert.NotNull(photo);
        Assert.Equal("news/3.jpg", photo.AddressKey);
        Assert.Null(photo.Title);
    }

    [Fact]
    public async Task DeletePhoto_DeletesTheFile()
    {
        photos.DeleteAsync(3, 8, Arg.Any<CancellationToken>()).Returns("news/3.jpg");
        photos.DeleteAsync(3, 9, Arg.Any<CancellationToken>()).Returns((string?)null);

        Assert.True(await service.DeletePhotoAsync(3, 8, CancellationToken.None));
        Assert.False(await service.DeletePhotoAsync(3, 9, CancellationToken.None));
        files.Received(1).Delete("news/3.jpg");
    }

    [Fact]
    public async Task AddVideo_ReturnsNullWhenTheNewsItemDoesNotExistAndUpdatePassesThrough()
    {
        newsRead.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns((News?)null);
        videos.UpdateAsync(3, 2, "https://youtu.be/abcdefghijk", "Talk", null, 1, Arg.Any<CancellationToken>()).Returns(true);
        videos.SetPrimaryAsync(3, 2, Arg.Any<CancellationToken>()).Returns(true);
        videos.DeleteAsync(3, 2, Arg.Any<CancellationToken>()).Returns(true);
        newsWrite.UpdateAsync(3, "Opening", null, Arg.Any<CancellationToken>()).Returns(true);
        newsWrite.SetPrimaryAsync(3, Arg.Any<CancellationToken>()).Returns(false);
        photos.UpdateAsync(3, 8, null, null, 2, Arg.Any<CancellationToken>()).Returns(true);
        photos.SetPrimaryAsync(3, 8, Arg.Any<CancellationToken>()).Returns(false);

        Assert.Null(await service.AddVideoAsync(3, "https://youtu.be/abcdefghijk", null, null, 1, CancellationToken.None));
        Assert.True(await service.UpdateAsync(3, " Opening ", " ", CancellationToken.None));
        Assert.False(await service.SetPrimaryAsync(3, CancellationToken.None));
        Assert.True(await service.UpdateVideoAsync(3, 2, "https://youtu.be/abcdefghijk", " Talk ", " ", 1, CancellationToken.None));
        Assert.True(await service.SetPrimaryVideoAsync(3, 2, CancellationToken.None));
        Assert.True(await service.DeleteVideoAsync(3, 2, CancellationToken.None));
        Assert.True(await service.UpdatePhotoAsync(3, 8, " ", " ", 2, CancellationToken.None));
        Assert.False(await service.SetPrimaryPhotoAsync(3, 8, CancellationToken.None));
        files.DidNotReceive().Delete("https://youtu.be/abcdefghijk");
    }
}
