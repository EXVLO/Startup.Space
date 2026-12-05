namespace StartupLab.Models.ViewModels.Toolkit;

/// <summary>
/// One term and its definition on the Toolkit glossary page.
/// </summary>
public class ToolkitGlossaryEntryViewModel
{
    public int Id { get; init; }

    public string Term { get; init; } = string.Empty;

    public string Definition { get; init; } = string.Empty;

    /// <summary>
    /// Position in the list. Lower numbers come first.
    /// </summary>
    public int DisplayOrder { get; init; }
}
