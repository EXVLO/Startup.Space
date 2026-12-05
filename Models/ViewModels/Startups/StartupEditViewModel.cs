namespace StartupLab.Models.ViewModels.Startups;

/// <summary>
/// Data for the edit page (<c>/MyStartups/{id}/Edit</c>). Each section saves on its own.
/// </summary>
public class StartupEditViewModel
{
    public int StartupId { get; init; }

    /// <summary>
    /// Name, description and categories, with the categories to choose from.
    /// </summary>
    public StartupFormViewModel Info { get; set; } = new();

    /// <summary>
    /// False when the startup is archived.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Where the current cover photo is shown from, or null when there is none.
    /// </summary>
    public string? CoverUrl { get; init; }

    public IReadOnlyList<StartupDocumentViewModel> Documents { get; init; } = [];

    public IReadOnlyList<StartupLinkViewModel> Links { get; init; } = [];

    /// <summary>
    /// Active team members with their roles, sorted by user id.
    /// </summary>
    public IReadOnlyList<StartupFounderViewModel> Team { get; init; } = [];

    /// <summary>
    /// The signed-in user's id, to show the Leave button on their own row.
    /// </summary>
    public int CurrentUserId { get; init; }

    /// <summary>
    /// True when the signed-in user is the creator or an admin: they manage the team, roles, archiving and the creator role.
    /// </summary>
    public bool CanManageTeam { get; init; }

    /// <summary>
    /// Roles the team form suggests.
    /// </summary>
    public IReadOnlyList<string> RoleSuggestions { get; init; } = [];

    /// <summary>
    /// The startup checklist with this startup's progress. Filled by the controller from the checklist service.
    /// </summary>
    public StartupChecklistViewModel? Checklist { get; set; }
}
