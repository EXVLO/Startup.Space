using StartupLab.Models.ViewModels.Startups;

namespace StartupLab.Models.ViewModels.Archive;

/// <summary>
/// Data for the Archive page (<c>/Archive</c>): one page of inactive startups or inactive founders.
/// </summary>
public class ArchiveViewModel
{
    /// <summary>
    /// The part of the Archive that is shown.
    /// </summary>
    public ArchiveTab Tab { get; init; }

    /// <summary>
    /// Inactive startups on this page, sorted by name. Empty on the Founders tab or when none match.
    /// </summary>
    public IReadOnlyList<StartupCardViewModel> Startups { get; init; } = [];

    /// <summary>
    /// Inactive founders on this page, sorted by name and surname. Empty on the Startups tab or when none match.
    /// </summary>
    public IReadOnlyList<ArchivedFounderViewModel> Founders { get; init; } = [];

    /// <summary>
    /// How many inactive startups there are in total, without the search. Shown on the tab.
    /// </summary>
    public int StartupCount { get; init; }

    /// <summary>
    /// How many inactive founders there are in total, without the search. Shown on the tab.
    /// </summary>
    public int FounderCount { get; init; }

    /// <summary>
    /// The trimmed search text, or null when there is no search.
    /// </summary>
    public string? Search { get; init; }

    /// <summary>
    /// The current page, starting at 1.
    /// </summary>
    public int Page { get; init; }

    /// <summary>
    /// How many pages the shown tab has. At least 1, even when nothing matches.
    /// </summary>
    public int TotalPages { get; init; }
}
