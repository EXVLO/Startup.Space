namespace StartupLab.Models.ViewModels.Toolkit;

/// <summary>
/// Data for the Toolkit checklist page (<c>/Toolkit/Checklist</c>).
/// </summary>
public class ToolkitChecklistViewModel
{
    /// <summary>
    /// Active checklist items in display order. Empty when there are none.
    /// </summary>
    public IReadOnlyList<ToolkitChecklistItemViewModel> Items { get; init; } = [];

    /// <summary>
    /// True when a user is signed in, so progress is shown and can be changed.
    /// </summary>
    public bool IsSignedIn { get; init; }

    /// <summary>
    /// How many of <see cref="Items"/> the signed-in user has done.
    /// </summary>
    public int CompletedCount { get; init; }
}
