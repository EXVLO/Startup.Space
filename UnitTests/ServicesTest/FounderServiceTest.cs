using Microsoft.Extensions.Options;
using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Admin;
using StartupLab.Services.FileStorage.Interfaces;
using StartupLab.Services.Founders;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="FounderService"/>.
/// </summary>
public class FounderServiceTest
{
    private const string BootstrapEmail = "ROOT@LAB.DEV";

    private readonly IUserReadRepository users = Substitute.For<IUserReadRepository>();
    private readonly IStartupReadRepository startups = Substitute.For<IStartupReadRepository>();
    private readonly FounderService service;

    public FounderServiceTest()
    {
        service = new FounderService(users, startups, Substitute.For<IFileStorageService>(), Options.Create(new AdminOptions { BootstrapEmail = " root@lab.dev " }));
    }

    [Fact]
    public async Task GetFoundersPage_TrimsTheSearchAndClampsThePage()
    {
        users.CountFoundersAsync("ada", BootstrapEmail, Arg.Any<CancellationToken>()).Returns(13);
        users.GetFoundersAsync("ada", BootstrapEmail, 12, 12, Arg.Any<CancellationToken>()).Returns(
        [
            new User { Id = 4, Name = "Ada", Surname = "Lovelace", IsMentor = true, Photo = new UserPhoto { AddressKey = "users/4.jpg" } }
        ]);

        var page = await service.GetFoundersPageAsync("  ada  ", 99, CancellationToken.None);

        Assert.Equal("ada", page.Search);
        Assert.Equal(2, page.Page);
        Assert.Equal(2, page.TotalPages);
        var card = Assert.Single(page.Items);
        Assert.Equal(4, card.UserId);
        Assert.Equal("Ada", card.Name);
        Assert.True(card.IsMentor);
        Assert.Equal("users/4.jpg", card.PhotoAddressKey);
    }

    [Fact]
    public async Task GetFoundersPage_CutsASearchLongerThan100Characters()
    {
        var search = new string('a', 120);
        var cut = search[..100];
        users.CountFoundersAsync(cut, BootstrapEmail, Arg.Any<CancellationToken>()).Returns(0);
        users.GetFoundersAsync(cut, BootstrapEmail, 0, 12, Arg.Any<CancellationToken>()).Returns([]);

        var page = await service.GetFoundersPageAsync(search, 0, CancellationToken.None);

        Assert.Equal(cut, page.Search);
        Assert.Equal(1, page.Page);
        Assert.Empty(page.Items);
    }

    [Fact]
    public async Task GetDetails_ReturnsNullWhenTheUserIsMissingOrInactive()
    {
        users.GetProfileAsync(1, Arg.Any<CancellationToken>()).Returns((User?)null);
        users.GetProfileAsync(2, Arg.Any<CancellationToken>()).Returns(new User { Id = 2, IsActive = false });

        Assert.Null(await service.GetDetailsAsync(1, true, CancellationToken.None));
        Assert.Null(await service.GetDetailsAsync(2, true, CancellationToken.None));
    }

    [Fact]
    public async Task GetDetails_HidesAnAccountThatIsNotAUserAndTheBootstrapAdmin()
    {
        users.GetProfileAsync(5, Arg.Any<CancellationToken>()).Returns(new User { Id = 5, IsActive = true, IsAdmin = true, IsUser = false });
        users.GetProfileAsync(6, Arg.Any<CancellationToken>()).Returns(new User { Id = 6, IsActive = true, IsAdmin = true, NormalizedEmail = BootstrapEmail });

        Assert.Null(await service.GetDetailsAsync(5, true, CancellationToken.None));
        Assert.Null(await service.GetDetailsAsync(6, true, CancellationToken.None));
    }

    [Fact]
    public async Task GetDetails_HidesContactsFromAVisitorAndShowsThemToASignedInUser()
    {
        var user = Profile();
        users.GetProfileAsync(3, Arg.Any<CancellationToken>()).Returns(user);
        startups.GetStartupsAsync(true, null, null, 3, null, 0, 3, Arg.Any<CancellationToken>()).Returns(
        [
            new Startup
            {
                Id = 8,
                Name = "Lab",
                Photos = [new StartupPhoto { IsPrimary = true, AddressKey = "covers/8.jpg" }],
                StartupCategories = [new StartupCategory { Category = new Category { Id = 1, Title = "Fintech", IsActive = true } }],
                CreatorId = 3,
                Creator = user
            }
        ]);
        startups.CountStartupsAsync(true, null, null, 3, null, Arg.Any<CancellationToken>()).Returns(4);

        var hidden = await service.GetDetailsAsync(3, false, CancellationToken.None);
        var shown = await service.GetDetailsAsync(3, true, CancellationToken.None);

        Assert.NotNull(hidden);
        Assert.False(hidden.CanSeeContacts);
        Assert.Empty(hidden.Contacts);
        Assert.NotNull(shown);
        Assert.Equal(["ada@lab.dev"], shown.Contacts);
        Assert.Equal(4, shown.StartupCount);
        Assert.Equal("Built a lab", Assert.Single(shown.Experiences).Title);
        var card = Assert.Single(shown.Startups);
        Assert.Equal("covers/8.jpg", card.PrimaryPhotoAddressKey);
        Assert.Equal("Fintech", Assert.Single(card.Categories).Title);
        Assert.Equal("Ada Lovelace", card.CreatorName);
        Assert.True(card.IsCreatorPublic);
    }

    private static User Profile() =>
        new()
        {
            Id = 3,
            Name = "Ada",
            Surname = "Lovelace",
            IsActive = true,
            Description = "Founder",
            Contacts = [new UserContact { ContactInfo = "ada@lab.dev" }],
            Experiences = [new UserExperience { Title = "Built a lab", Description = "Notes" }]
        };
}
