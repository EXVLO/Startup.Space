namespace StartupLab.Models.ViewModels.Admin;

/// <summary>
/// One user on the admin users page.
/// </summary>
public class AdminUserItemViewModel
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Surname { get; init; }

    public string? Email { get; init; }

    public bool IsActive { get; init; }

    public bool IsMentor { get; init; }

    public bool IsInvestor { get; init; }

    public bool IsAdmin { get; init; }

    /// <summary>
    /// True when the account is marked as a user, so it is shown as a founder.
    /// </summary>
    public bool IsUser { get; init; }

    /// <summary>
    /// True for the account in <c>Admin:BootstrapEmail</c>. No admin can deactivate or delete it.
    /// </summary>
    public bool IsBootstrapAdmin { get; init; }
}
