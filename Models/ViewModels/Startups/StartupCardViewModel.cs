using StartupLab.Models.ViewModels.Categories;

namespace StartupLab.Models.ViewModels.Startups;

/// <summary>
/// One startup in the Startups grid.
/// </summary>
public class StartupCardViewModel
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    /// <summary>
    /// False when the startup is inactive. Inactive startups are shown in the Archive.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Key of the primary photo's stored file, or null if the startup has no primary photo.
    /// </summary>
    public string? PrimaryPhotoAddressKey { get; init; }

    /// <summary>
    /// The startup's active categories, sorted by id. Empty when it has none.
    /// </summary>
    public IReadOnlyList<CategoryItemViewModel> Categories { get; init; } = [];

    public int? CreatorId { get; init; }

    /// <summary>
    /// The creator's name and surname, or null when the startup has no creator.
    /// </summary>
    public string? CreatorName { get; init; }

    /// <summary>
    /// True when the creator's founder profile is public, so the name links to it.
    /// </summary>
    public bool IsCreatorPublic { get; init; }
}
