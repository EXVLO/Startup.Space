namespace StartupLab.Models.ViewModels.Community;

/// <summary>
/// The admin page for choosing the community hero.
/// </summary>
public class HeroAdminViewModel
{
    public IReadOnlyList<HeroChoiceViewModel> Startups { get; init; } = [];

    public IReadOnlyList<HeroChoiceViewModel> Founders { get; init; } = [];
}
