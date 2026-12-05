using StartupLab.Models.ViewModels.Categories;
using StartupLab.Models.ViewModels.Startups;

namespace StartupLab.Models.ViewModels.MyStartups;

/// <summary>
/// Data for the My Startups page (<c>/MyStartups</c>): the signed-in user's startups, the search and the category filter.
/// </summary>
public class MyStartupsViewModel
{
    /// <summary>
    /// The user's startups, active and inactive, sorted by name. Empty when none match.
    /// </summary>
    public IReadOnlyList<StartupCardViewModel> Items { get; init; } = [];

    /// <summary>
    /// Active categories to filter by, sorted by title.
    /// </summary>
    public IReadOnlyList<CategoryItemViewModel> Categories { get; init; } = [];

    /// <summary>
    /// The trimmed search text, or null when there is no search.
    /// </summary>
    public string? Search { get; init; }

    /// <summary>
    /// The category the list is filtered by, or null for all categories.
    /// </summary>
    public int? SelectedCategoryId { get; init; }

    /// <summary>
    /// Ids of the startups the user may archive and reactivate: the ones they created, or all of them for an admin.
    /// </summary>
    public IReadOnlySet<int> ManagedStartupIds { get; init; } = new HashSet<int>();
}
