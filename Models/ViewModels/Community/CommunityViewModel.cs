using StartupLab.Models.ViewModels.Founders;
using StartupLab.Models.ViewModels.Startups;

namespace StartupLab.Models.ViewModels.Community;

/// <summary>
/// The community page: up to five chosen startups and up to five chosen founders.
/// </summary>
public class CommunityViewModel
{
    public IReadOnlyList<StartupCardViewModel> Startups { get; init; } = [];

    public IReadOnlyList<FounderCardViewModel> Founders { get; init; } = [];
}
