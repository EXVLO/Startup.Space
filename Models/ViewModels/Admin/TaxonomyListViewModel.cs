using StartupLab.Models.ViewModels.Categories;

namespace StartupLab.Models.ViewModels.Admin;

/// <summary>
/// Categories or tags, active and inactive, on one admin page.
/// </summary>
public class TaxonomyListViewModel
{
    public IReadOnlyList<CategoryItemViewModel> Categories { get; init; } = [];

    public IReadOnlyList<TagItemViewModel> Tags { get; init; } = [];

    /// <summary>
    /// True on the categories page, false on the tags page.
    /// </summary>
    public bool IsCategory { get; init; }
}
