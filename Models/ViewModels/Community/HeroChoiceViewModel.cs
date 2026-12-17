namespace StartupLab.Models.ViewModels.Community;

/// <summary>
/// One startup or founder an admin can put on the community hero.
/// </summary>
public class HeroChoiceViewModel
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public bool IsHighlighted { get; init; }
}
