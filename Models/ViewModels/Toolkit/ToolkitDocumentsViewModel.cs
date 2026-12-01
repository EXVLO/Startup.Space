namespace StartupLab.Models.ViewModels.Toolkit;

/// <summary>
/// Data for the Toolkit documents page (<c>/Toolkit/Documents</c>).
/// </summary>
public class ToolkitDocumentsViewModel
{
    /// <summary>
    /// Documents in display order. Empty when there are none.
    /// </summary>
    public IReadOnlyList<ToolkitDocumentItemViewModel> Documents { get; init; } = [];
}
