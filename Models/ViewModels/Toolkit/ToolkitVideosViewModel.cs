namespace StartupLab.Models.ViewModels.Toolkit;

/// <summary>
/// Data for the Toolkit videos page (<c>/Toolkit/Videos</c>).
/// </summary>
public class ToolkitVideosViewModel
{
    /// <summary>
    /// Videos in display order. Empty when there are none.
    /// </summary>
    public IReadOnlyList<ToolkitVideoItemViewModel> Videos { get; init; } = [];
}
