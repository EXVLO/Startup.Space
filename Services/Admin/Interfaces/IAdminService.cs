using StartupLab.Models.ViewModels.Admin;

namespace StartupLab.Services.Admin.Interfaces;

/// <summary>
/// Checks who is an admin, and changes user roles and accounts. Startup, news and toolkit changes stay in their own services.
/// </summary>
public interface IAdminService
{
    /// <summary>
    /// True when the user exists, is active, and has the admin role.
    /// </summary>
    Task<bool> IsActiveAdminAsync(int userId, CancellationToken cancellationToken);

    /// <summary>
    /// Gives the admin role to the account in the <c>Admin:BootstrapEmail</c> setting, but only when no admin exists yet.
    /// Does nothing when the email is blank or no account has it.
    /// </summary>
    Task EnsureBootstrapAdminAsync(string? email, CancellationToken cancellationToken);

    /// <summary>
    /// Gets one page of users, active and inactive. A page number outside the range shows the nearest page.
    /// </summary>
    Task<AdminUserListViewModel> GetUsersAsync(int actorUserId, string? search, int page, CancellationToken cancellationToken);

    /// <summary>
    /// Gets one page of startups, active and archived. A page number outside the range shows the nearest page.
    /// </summary>
    Task<AdminStartupListViewModel> GetStartupsAsync(string? search, int page, CancellationToken cancellationToken);

    /// <summary>
    /// Gives or removes the mentor role. Returns <see cref="AdminResult.NotFound"/> if the user doesn't exist.
    /// </summary>
    Task<AdminResult> SetMentorAsync(int userId, bool isMentor, CancellationToken cancellationToken);

    /// <summary>
    /// Gives or removes the investor role. Returns <see cref="AdminResult.NotFound"/> if the user doesn't exist.
    /// </summary>
    Task<AdminResult> SetInvestorAsync(int userId, bool isInvestor, CancellationToken cancellationToken);

    /// <summary>
    /// Marks or unmarks the account as a user. Only users are shown as founders. Returns <see cref="AdminResult.NotFound"/> if the user doesn't exist.
    /// </summary>
    Task<AdminResult> SetUserAsync(int userId, bool isUser, CancellationToken cancellationToken);

    /// <summary>
    /// Gives or removes the admin role. An admin can't remove their own role, and the last active admin can't be removed.
    /// </summary>
    Task<AdminResult> SetAdminAsync(int actorUserId, int userId, bool isAdmin, CancellationToken cancellationToken);

    /// <summary>
    /// Makes an inactive user active again. Returns <see cref="AdminResult.NotFound"/> if the user doesn't exist.
    /// </summary>
    Task<AdminResult> ActivateAsync(int userId, CancellationToken cancellationToken);

    /// <summary>
    /// Makes the user inactive. An admin can't deactivate themselves, the last active admin, or the bootstrap admin.
    /// </summary>
    Task<AdminResult> DeactivateAsync(int actorUserId, int userId, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes the user for good, and their stored photo. An admin can't delete themselves, the last active admin, or the bootstrap admin.
    /// </summary>
    Task<AdminResult> DeleteAsync(int actorUserId, int userId, CancellationToken cancellationToken);
}
