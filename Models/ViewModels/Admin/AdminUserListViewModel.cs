namespace StartupLab.Models.ViewModels.Admin;

/// <summary>
/// The admin users page: every account, with search and paging.
/// </summary>
public class AdminUserListViewModel
{
    public string? Search { get; init; }

    public int Page { get; init; }

    public int TotalPages { get; init; }

    /// <summary>
    /// The signed-in admin, so the page can block changes to their own account.
    /// </summary>
    public int ActorUserId { get; init; }

    public IReadOnlyList<AdminUserItemViewModel> Users { get; init; } = [];
}
