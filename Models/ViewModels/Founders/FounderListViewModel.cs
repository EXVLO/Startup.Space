namespace StartupLab.Models.ViewModels.Founders;

/// <summary>
/// Data for the Founders page (<c>/Founders</c>): one page of active founders and the search.
/// </summary>
public class FounderListViewModel
{
    /// <summary>
    /// Founders on this page, sorted by name and surname. Empty when none match.
    /// </summary>
    public IReadOnlyList<FounderCardViewModel> Items { get; init; } = [];

    /// <summary>
    /// The trimmed search text, or null when there is no search.
    /// </summary>
    public string? Search { get; init; }

    /// <summary>
    /// The current page, starting at 1.
    /// </summary>
    public int Page { get; init; }

    /// <summary>
    /// How many pages there are. At least 1, even when no founder matches.
    /// </summary>
    public int TotalPages { get; init; }
}
