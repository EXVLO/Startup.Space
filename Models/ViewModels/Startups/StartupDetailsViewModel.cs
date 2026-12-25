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
    /// True when the signed-in user may edit the startup: one of its active team members or an admin.
    /// </summary>
    public bool CanEdit { get; init; }

    /// <summary>
    /// Where the cover photo is shown from (<c>/Startups/{id}/Cover</c>), or null when the startup has no cover.
    /// </summary>
    public string? CoverUrl { get; init; }

    /// <summary>
    /// Address of the round logo cut from the cover picture, or null if the startup has none.
    /// </summary>
    public string? LogoUrl { get; init; }

    /// <summary>
    /// Active team members, sorted by user id. Empty when it has none.
    /// </summary>
    public IReadOnlyList<StartupFounderViewModel> Founders { get; init; } = [];

    /// <summary>
    /// The startup's active categories, sorted by id. Empty when it has none.
    /// </summary>
    public IReadOnlyList<CategoryItemViewModel> Categories { get; init; } = [];

    /// <summary>
    /// Gallery photos (not the cover or the logo), in display order. Empty when there are none.
    /// </summary>
    public IReadOnlyList<StartupMediaItemViewModel> Photos { get; init; } = [];

    /// <summary>
    /// Videos in display order. Empty when there are none.
    /// </summary>
    public IReadOnlyList<StartupMediaItemViewModel> Videos { get; init; } = [];

    /// <summary>
    /// Documents in display order. Empty when there are none.
    /// </summary>
    public IReadOnlyList<StartupDocumentViewModel> Documents { get; init; } = [];

    /// <summary>
    /// Links in display order. Empty when there are none.
    /// </summary>
    public IReadOnlyList<StartupLinkViewModel> Links { get; init; } = [];

    /// <summary>
    /// The startup checklist with this startup's progress, or null when the viewer isn't on the team or an admin
    /// (the checklist is private). Filled by the controller from the checklist service.
    /// </summary>
    public StartupChecklistViewModel? Checklist { get; set; }
}
