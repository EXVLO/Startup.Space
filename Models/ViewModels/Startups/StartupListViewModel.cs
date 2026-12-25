using StartupLab.Models.ViewModels.Categories;

namespace StartupLab.Models.ViewModels.Startups;

/// <summary>
/// Data for the Startups page (<c>/Startups</c>): one page of active startups, the search and the filters.
/// </summary>
public class StartupListViewModel
{
    /// <summary>
    /// Startups on this page, sorted by name. Empty when none match.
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
    /// The founder name search, or null when it isn't used.
    /// </summary>
    public string? FounderSearch { get; init; }

    /// <summary>
    /// The category the list is filtered by, or null for all categories.
    /// </summary>
    public int? SelectedCategoryId { get; init; }

    /// <summary>
    /// The founder the list is filtered by, or null for all founders.
    /// </summary>
    public int? SelectedFounderId { get; init; }

    /// <summary>
    /// Full name of <see cref="SelectedFounderId"/>, or null when there is no founder filter.
    /// </summary>
    public string? SelectedFounderName { get; init; }

    /// <summary>
    /// The current page, starting at 1.
    /// </summary>
    public int Page { get; init; }

    /// <summary>
    /// How many pages there are. At least 1, even when no startup matches.
    /// </summary>
    public int TotalPages { get; init; }
}
