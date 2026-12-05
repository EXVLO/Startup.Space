namespace StartupLab.Models.ViewModels.Toolkit;

/// <summary>
/// One video on the Toolkit videos page.
/// </summary>
public class ToolkitVideoItemViewModel
{
    public int Id { get; init; }

    /// <summary>
    /// Key of the stored file. Its format is not decided yet.
    /// </summary>
    public string AddressKey { get; init; } = string.Empty;

    public string? Title { get; init; }

    public string? Description { get; init; }

    /// <summary>
    /// Position in the list. Lower numbers come first.
    /// </summary>
    public int DisplayOrder { get; init; }
}
