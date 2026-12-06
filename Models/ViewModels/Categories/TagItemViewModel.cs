namespace StartupLab.Models.ViewModels.Categories;

/// <summary>
/// One news tag, used in news filters and forms.
/// </summary>
public class TagItemViewModel
{
    public int Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string? Description { get; init; }

    /// <summary>
    /// False when the tag is no longer used.
    /// </summary>
    public bool IsActive { get; init; }
}
