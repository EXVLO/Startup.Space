using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.Categories;
using StartupLab.Models.ViewModels.Community;
using StartupLab.Models.ViewModels.Founders;
using StartupLab.Models.ViewModels.Startups;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Community.Interfaces;

namespace StartupLab.Services.Community;

/// <summary>
/// Implementation of <see cref="IHeroService"/>.
/// </summary>
public class HeroService(IStartupReadRepository startupReadRepository, IStartupWriteRepository startupWriteRepository, IUserReadRepository userReadRepository, IUserWriteRepository userWriteRepository) : IHeroService
{
    public const int MaxHeroes = 5;

    private const int ChoiceLimit = 200;

    public async Task<CommunityViewModel> GetCommunityAsync(CancellationToken cancellationToken)
    {
        var startups = await startupReadRepository.GetHighlightedAsync(MaxHeroes, cancellationToken);
        var founders = await userReadRepository.GetHighlightedAsync(MaxHeroes, cancellationToken);
        return new CommunityViewModel
        {
            Startups = startups.Select(ToCard).ToList(),
            Founders = founders.Select(ToFounder).ToList()
        };
    }

    public async Task<HeroAdminViewModel> GetChoicesAsync(CancellationToken cancellationToken)
    {
        var startups = await startupReadRepository.GetStartupsAsync(true, null, null, null, 0, ChoiceLimit, cancellationToken);
        var founders = await userReadRepository.GetUsersAsync(true, null, 0, ChoiceLimit, cancellationToken);
        return new HeroAdminViewModel
        {
            Startups = startups.Select(st => new HeroChoiceViewModel { Id = st.Id, Name = st.Name, IsHighlighted = st.IsHighlighted }).ToList(),
            Founders = founders.Select(u => new HeroChoiceViewModel
            {
                Id = u.Id,
                Name = string.IsNullOrWhiteSpace(u.Surname) ? u.Name : $"{u.Name} {u.Surname}",
                IsHighlighted = u.IsHighlighted
            }).ToList()
        };
    }

    public async Task<bool> SetStartupsAsync(IReadOnlyCollection<int> startupIds, CancellationToken cancellationToken)
    {
        var ids = startupIds.Distinct().ToList();
        if (ids.Count > MaxHeroes)
        {
            return false;
        }

        await startupWriteRepository.SetHighlightedAsync(ids, cancellationToken);
        return true;
    }

    public async Task<bool> SetFoundersAsync(IReadOnlyCollection<int> userIds, CancellationToken cancellationToken)
    {
        var ids = userIds.Distinct().ToList();
        if (ids.Count > MaxHeroes)
        {
            return false;
        }

        await userWriteRepository.SetHighlightedAsync(ids, cancellationToken);
        return true;
    }

    private static StartupCardViewModel ToCard(Startup startup) =>
        new()
        {
            Id = startup.Id,
            Name = startup.Name,
            Description = startup.Description,
            IsActive = startup.IsActive,
            PrimaryPhotoAddressKey = startup.Photos.FirstOrDefault(p => p.IsPrimary)?.AddressKey,
            Categories = startup.StartupCategories
                .Where(sc => sc.Category.IsActive)
                .Select(sc => new CategoryItemViewModel { Id = sc.Category.Id, Title = sc.Category.Title, IsActive = true })
                .ToList()
        };

    private static FounderCardViewModel ToFounder(User user) =>
        new()
        {
            UserId = user.Id,
            Name = user.Name,
            Surname = user.Surname,
            Description = user.Description,
            PhotoAddressKey = user.Photo?.AddressKey,
            IsMentor = user.IsMentor
        };
}
