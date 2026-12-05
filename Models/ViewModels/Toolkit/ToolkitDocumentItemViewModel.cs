namespace StartupLab.Models.ViewModels.Toolkit;

/// <summary>
/// One document link on the Toolkit documents page.
/// </summary>
public class ToolkitDocumentItemViewModel
{
    public int Id { get; init; }

    /// <summary>
    /// Link to the document. Always an http or https address.
    /// </summary>
    public string Url { get; init; } = string.Empty;

    public string? Title { get; init; }

    public string? Description { get; init; }

    /// <summary>
    /// Position in the list. Lower numbers come first.
    /// </summary>
    public int DisplayOrder { get; init; }
}
