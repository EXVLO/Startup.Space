namespace StartupLab.Models.ViewModels.Startups;

/// <summary>
/// Data for a startup's checklist page (<c>/MyStartups/{id}/Checklist</c>). Only its founders and admins see it.
/// </summary>
public class StartupChecklistViewModel
{
    public int StartupId { get; init; }

    public string StartupName { get; init; } = string.Empty;

    /// <summary>
    /// Active checklist items in display order, with this startup's progress. Empty when there are none.
    /// </summary>
    public IReadOnlyList<StartupChecklistItemViewModel> Items { get; init; } = [];

    /// <summary>
    /// How many of <see cref="Items"/> the startup has done.
    /// </summary>
    public int CompletedCount { get; init; }
}
