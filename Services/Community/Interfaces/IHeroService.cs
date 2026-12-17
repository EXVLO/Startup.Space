using StartupLab.Models.ViewModels.Community;

namespace StartupLab.Services.Community.Interfaces;

/// <summary>
/// The community page heroes. An admin chooses at most five startups and five founders.
/// </summary>
public interface IHeroService
{
    /// <summary>
    /// Gets the highlighted startups and founders. Each list has at most five items.
    /// </summary>
    Task<CommunityViewModel> GetCommunityAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Gets the active startups and founders an admin can choose from.
    /// </summary>
    Task<HeroAdminViewModel> GetChoicesAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Replaces the highlighted startups. Returns false if more than five ids are sent.
    /// </summary>
    Task<bool> SetStartupsAsync(IReadOnlyCollection<int> startupIds, CancellationToken cancellationToken);

    /// <summary>
    /// Replaces the highlighted founders. Returns false if more than five ids are sent.
    /// </summary>
    Task<bool> SetFoundersAsync(IReadOnlyCollection<int> userIds, CancellationToken cancellationToken);
}
