using StartupLab.Models.ViewModels.Categories;

namespace StartupLab.Models.ViewModels.Startups;

/// <summary>
/// Data for the startup details page (<c>/Startups/{id}</c>).
/// </summary>
public class StartupDetailsViewModel
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    public DateTime DateCreated { get; init; }

    /// <summary>
    /// False when the startup is inactive. Inactive startups are shown in the Archive.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// True when the signed-in user may edit and delete the startup: one of its active founders or an admin.
    /// </summary>
    public bool CanEdit { get; init; }

    /// <summary>
    /// Active founders, sorted by user id. Empty when it has none.
    /// </summary>
    public IReadOnlyList<StartupFounderViewModel> Founders { get; init; } = [];

    /// <summary>
    /// The startup's active categories, sorted by id. Empty when it has none.
    /// </summary>
    public IReadOnlyList<CategoryItemViewModel> Categories { get; init; } = [];

    /// <summary>
    /// Photos in display order. Empty when there are none.
    /// </summary>
    public IReadOnlyList<StartupMediaItemViewModel> Photos { get; init; } = [];

    /// <summary>
    /// Videos in display order. Empty when there are none.
    /// </summary>
    public IReadOnlyList<StartupMediaItemViewModel> Videos { get; init; } = [];

    /// <summary>
    /// Documents in display order. Empty when there are none.
    /// </summary>
    public IReadOnlyList<StartupMediaItemViewModel> Documents { get; init; } = [];

    /// <summary>
    /// Links in display order. Empty when there are none.
    /// </summary>
    public IReadOnlyList<StartupLinkViewModel> Links { get; init; } = [];
}
