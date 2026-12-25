namespace StartupLab.Models.ViewModels.Toolkit;

/// <summary>
/// One item on the Toolkit checklist page, with the signed-in user's progress.
/// </summary>
public class ToolkitChecklistItemViewModel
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
    /// True when the signed-in user marked the item as done. Always false for visitors.
    /// </summary>
    public bool IsCompleted { get; init; }

    /// <summary>
    /// When the signed-in user marked the item done (UTC), or null if it isn't done.
    /// </summary>
    public DateTime? DateCompleted { get; init; }
}
