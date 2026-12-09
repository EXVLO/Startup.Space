namespace StartupLab.Models.ViewModels.Admin;

/// <summary>
/// The admin startups page: every startup, active and archived, with search and paging.
/// </summary>
public class AdminStartupListViewModel
{
    public string? Search { get; init; }

    public int Page { get; init; }

    public int TotalPages { get; init; }

    public IReadOnlyList<AdminStartupItemViewModel> Startups { get; init; } = [];
}
