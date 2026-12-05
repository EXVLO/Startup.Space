namespace StartupLab.Models.ViewModels.Categories;

/// <summary>
/// One startup category, used in startup filters and forms.
/// </summary>
public class CategoryItemViewModel
{
    public int Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string? Description { get; init; }

    /// <summary>
    /// False when the category is no longer used.
    /// </summary>
    public bool IsActive { get; init; }
}
