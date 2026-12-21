using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Repositories.ResidencySteps.Interfaces;
using StartupLab.Repositories.SiteTexts.Interfaces;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Models.ViewModels.SitePages;
using StartupLab.Services.Landing;
using StartupLab.Services.SitePages.Interfaces;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="LandingService"/>.
/// </summary>
public class LandingServiceTest
{
    private readonly ISiteTextReadRepository texts = Substitute.For<ISiteTextReadRepository>();
    private readonly IResidencyStepReadRepository steps = Substitute.For<IResidencyStepReadRepository>();
    private readonly IStartupReadRepository startups = Substitute.For<IStartupReadRepository>();
    private readonly ISitePageService sitePages = Substitute.For<ISitePageService>();
    private readonly LandingService service;

    public LandingServiceTest()
    {
        texts.GetAsync(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>())
            .Returns(new Dictionary<string, string> { [LandingTextKeys.HeroTitle] = "From University\nto Unicorn" });
        steps.GetAllAsync(Arg.Any<CancellationToken>()).Returns([]);
        startups.GetHighlightedAsync(Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns([]);
        service = new LandingService(texts, steps, startups, sitePages);
    }

    private static Startup Startup(int id, string name, string? category = null, string? status = null, bool cover = false)
    {
        var startup = new Startup { Id = id, Name = name, StatusLabel = status };
        if (category is not null)
        {
            startup.StartupCategories.Add(new StartupCategory { Category = new Category { Title = category } });
        }

        if (cover)
        {
            startup.Photos.Add(new StartupPhoto { AddressKey = "seed/startups/a.jpg", IsPrimary = true });
        }

        return startup;
    }

    [Fact]
    public async Task GetLanding_ReadsTheTextsAndSplitsLists()
    {
        var page = await service.GetLandingAsync(CancellationToken.None);

        Assert.Equal(["From University", "to Unicorn"], page.Lines(LandingTextKeys.HeroTitle));
        Assert.Equal(string.Empty, page.Text("missing.key"));
    }

    [Fact]
    public async Task GetLanding_NumbersTheStepsInOrder()
    {
        steps.GetAllAsync(Arg.Any<CancellationToken>()).Returns([
            new ResidencyStep { Id = 7, DisplayOrder = 1, Title = "Apply", DateLabel = "Nov 17 – Dec 7" },
            new ResidencyStep { Id = 3, DisplayOrder = 2, Title = "Screening", DateLabel = "Dec 8 – 12" }
        ]);

        var page = await service.GetLandingAsync(CancellationToken.None);

        Assert.Equal([1, 2], page.Steps.Select(s => s.Number));
        Assert.Equal("Screening", page.Steps[1].Title);
    }

    [Fact]
    public async Task GetLanding_ShowsTheTwoOldestHighlightedStartups()
    {
        // The repository returns them A to Z; the page keeps the order they were added in.
        startups.GetHighlightedAsync(Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns([
            Startup(5, "Alpha"),
            Startup(2, "SabaiJob", "Software Platform", "Cohort 1"),
            Startup(1, "Thalio", "ClimateTech", "Live", cover: true)
        ]);

        var page = await service.GetLandingAsync(CancellationToken.None);

        Assert.Equal(["Thalio", "SabaiJob"], page.Startups.Select(s => s.Name));
        Assert.Equal("ClimateTech", page.Startups[0].Category);
        Assert.Equal("Live", page.Startups[0].Status);
        Assert.True(page.Startups[0].HasCover);
        Assert.False(page.Startups[1].HasCover);
    }

    [Fact]
    public async Task GetLanding_LeavesOutAnInactiveCategoryAndABlankStatus()
    {
        var startup = Startup(1, "Thalio", status: " ");
        startup.StartupCategories.Add(new StartupCategory { Category = new Category { Title = "Old", IsActive = false } });
        startups.GetHighlightedAsync(Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns([startup]);

        var page = await service.GetLandingAsync(CancellationToken.None);

        Assert.Null(page.Startups[0].Category);
        Assert.Null(page.Startups[0].Status);
    }

    [Fact]
    public async Task GetLanding_ShowsTheAboutUsPage()
    {
        sitePages.GetAsync(LandingService.AboutUsSlug, Arg.Any<CancellationToken>())
            .Returns(new SitePageViewModel { Slug = "about", Title = "About PurpleLab", ContentHtml = "<p>Hello</p>" });

        var page = await service.GetLandingAsync(CancellationToken.None);

        Assert.Equal("About PurpleLab", page.AboutUsTitle);
        Assert.Equal("<p>Hello</p>", page.AboutUsHtml);
    }

    [Fact]
    public async Task GetLanding_FallsBackWhenTheAboutUsPageIsMissing()
    {
        var page = await service.GetLandingAsync(CancellationToken.None);

        Assert.Equal("About Us", page.AboutUsTitle);
        Assert.Equal(string.Empty, page.AboutUsHtml);
    }
}
