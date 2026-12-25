using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.Landing;
using StartupLab.Repositories.ResidencySteps.Interfaces;
using StartupLab.Repositories.SiteTexts.Interfaces;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Services.Community;
using StartupLab.Services.Landing.Interfaces;
using StartupLab.Services.SitePages.Interfaces;

namespace StartupLab.Services.Landing;

/// <summary>
/// Implementation of <see cref="ILandingService"/>.
/// </summary>
public class LandingService(
    ISiteTextReadRepository siteTextReadRepository,
    IResidencyStepReadRepository residencyStepReadRepository,
    IStartupReadRepository startupReadRepository,
    ISitePageService sitePageService) : ILandingService
{
    /// <summary>
    /// The design has room for two startup cards next to the "Your startup could be next" card.
    /// </summary>
    public const int MaxStartups = 2;

    /// <summary>
    /// The slug of the About Us page shown before the footer.
    /// </summary>
    public const string AboutUsSlug = "about";

    public async Task<LandingViewModel> GetLandingAsync(CancellationToken cancellationToken)
    {
        var texts = await siteTextReadRepository.GetAsync([], cancellationToken);
        var steps = await residencyStepReadRepository.GetAllAsync(cancellationToken);
        var startups = await startupReadRepository.GetHighlightedAsync(HeroService.MaxHeroes, cancellationToken);
        var aboutUs = await sitePageService.GetAsync(AboutUsSlug, cancellationToken);

        return new LandingViewModel
        {
            Texts = texts,
            Steps = steps.Select((s, i) => new ResidencyStepViewModel
            {
                Number = i + 1,
                DateLabel = s.DateLabel,
                Title = s.Title,
                Description = s.Description
            }).ToList(),
            // Oldest first, so the startups keep the order they were highlighted in rather than A to Z.
            Startups = startups.OrderBy(s => s.Id).Take(MaxStartups).Select(ToStartup).ToList(),
            AboutUsTitle = aboutUs?.Title ?? "About Us",
            AboutUsHtml = aboutUs?.ContentHtml ?? string.Empty
        };
    }

    private static LandingStartupViewModel ToStartup(Startup startup) =>
        new()
        {
            Id = startup.Id,
            Name = startup.Name,
            Description = startup.Description,
            Category = startup.StartupCategories.Where(sc => sc.Category.IsActive).Select(sc => sc.Category.Title).FirstOrDefault(),
            Status = string.IsNullOrWhiteSpace(startup.StatusLabel) ? null : startup.StatusLabel,
            HasCover = startup.Photos.Any(p => p.IsPrimary)
        };
}
