using Microsoft.Extensions.Options;
using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.Archive;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Admin;
using StartupLab.Services.Archive;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="ArchiveService"/>.
/// </summary>
public class ArchiveServiceTest
{
    private readonly IStartupReadRepository startups = Substitute.For<IStartupReadRepository>();
    private readonly IUserReadRepository users = Substitute.For<IUserReadRepository>();
    private readonly ArchiveService service;

    public ArchiveServiceTest()
    {
        service = new ArchiveService(startups, users, Options.Create(new AdminOptions()));
        startups.CountStartupsAsync(false, null, null, null, null, Arg.Any<CancellationToken>()).Returns(5);
        users.CountUsersAsync(false, null, Arg.Any<CancellationToken>()).Returns(2);
    }

    [Fact]
    public async Task GetArchive_LoadsInactiveStartupsOnTheStartupsTab()
    {
        startups.CountStartupsAsync(false, "lab", null, null, null, Arg.Any<CancellationToken>()).Returns(1);
        startups.GetStartupsAsync(false, "lab", null, null, null, 0, 12, Arg.Any<CancellationToken>()).Returns(
        [
            new Startup
            {
                Id = 9,
                Name = "Old Lab",
                IsActive = false,
                Photos = [new StartupPhoto { IsPrimary = true, AddressKey = "covers/9.jpg" }],
                StartupCategories = [new StartupCategory { Category = new Category { Id = 1, Title = "Health", IsActive = false } }]
            }
        ]);

        var page = await service.GetArchiveAsync(ArchiveTab.Startups, "  lab  ", 1, CancellationToken.None);

        Assert.Equal(ArchiveTab.Startups, page.Tab);
        Assert.Equal("lab", page.Search);
        Assert.Equal(5, page.StartupCount);
        Assert.Equal(2, page.FounderCount);
        Assert.Empty(page.Founders);
        var card = Assert.Single(page.Startups);
        Assert.Equal("Old Lab", card.Name);
        Assert.Equal("covers/9.jpg", card.PrimaryPhotoAddressKey);
        Assert.Empty(card.Categories);
    }

    [Fact]
    public async Task GetArchive_LoadsInactiveFoundersAndClampsThePage()
    {
        users.CountUsersAsync(false, null, Arg.Any<CancellationToken>()).Returns(13);
        users.GetUsersAsync(false, null, 12, 12, Arg.Any<CancellationToken>()).Returns(
        [
            new User { Name = "Ada", Surname = "Lovelace" }
        ]);

        var page = await service.GetArchiveAsync(ArchiveTab.Founders, "   ", 40, CancellationToken.None);

        Assert.Null(page.Search);
        Assert.Equal(2, page.Page);
        Assert.Equal(2, page.TotalPages);
        Assert.Empty(page.Startups);
        Assert.Equal("Ada", Assert.Single(page.Founders).Name);
    }
}
