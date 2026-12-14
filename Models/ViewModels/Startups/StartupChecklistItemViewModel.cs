namespace StartupLab.Models.ViewModels.Startups;

/// <summary>
/// One item on a startup's checklist page, with that startup's progress.
/// </summary>
public class StartupChecklistItemViewModel
{
    public int Id { get; init; }

    /// <summary>
    /// The text shown for the item.
    /// </summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>
    /// Position in the list. Lower numbers come first.
    /// </summary>
    public int DisplayOrder { get; init; }

    /// <summary>
    /// False when the item is hidden.
    /// </summary>
    public bool IsActive { get; init; } = true;

    /// <summary>
    /// True when the startup has done the item.
    /// </summary>
    public bool IsCompleted { get; init; }

    /// <summary>
    /// When the item was marked done (UTC), or null if it isn't done.
    /// </summary>
    public DateTime? DateCompleted { get; init; }
}
