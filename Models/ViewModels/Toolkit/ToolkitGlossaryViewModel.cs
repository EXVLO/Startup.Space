namespace StartupLab.Models.ViewModels.Toolkit;

/// <summary>
/// Data for the Toolkit glossary page (<c>/Toolkit/Glossary</c>).
/// </summary>
public class ToolkitGlossaryViewModel
{
    /// <summary>
    /// Glossary entries in display order. Empty when there are none.
    /// </summary>
    public IReadOnlyList<ToolkitGlossaryEntryViewModel> Entries { get; init; } = [];
}
