using Microsoft.Extensions.Options;
using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.Admin;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Admin.Interfaces;
using StartupLab.Services.FileStorage.Interfaces;

namespace StartupLab.Services.Admin;

/// <summary>
/// Implementation of <see cref="IAdminService"/>.
/// </summary>
public class AdminService(IUserReadRepository userReadRepository, IUserWriteRepository userWriteRepository, IStartupReadRepository startupReadRepository, IFileStorageService fileStorage, IOptions<AdminOptions> adminOptions) : IAdminService
{
    private const int PageSize = 12;

    private readonly string? bootstrapEmail = adminOptions.Value.NormalizedBootstrapEmail;

    public async Task<bool> IsActiveAdminAsync(int userId, CancellationToken cancellationToken)
    {
        var user = await userReadRepository.GetByIdAsync(userId, cancellationToken);
        return user is { IsActive: true, IsAdmin: true };
    }

    public async Task EnsureBootstrapAdminAsync(string? email, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return;
        }

        email = email.Trim();
        if (await userReadRepository.CountAdminsAsync(cancellationToken) > 0)
        {
            return;
        }

        var user = await userReadRepository.GetByEmailAsync(email, cancellationToken);
        if (user is null || user.IsAdmin)
        {
            return;
        }

        await userWriteRepository.SetAdminAsync(user.Id, true, cancellationToken);
    }

    public async Task<AdminUserListViewModel> GetUsersAsync(int actorUserId, string? search, int page, CancellationToken cancellationToken)
    {
        var total = await userReadRepository.CountForAdminAsync(search, cancellationToken);
        var totalPages = Math.Max(1, (total + PageSize - 1) / PageSize);
        page = Math.Clamp(page < 1 ? 1 : page, 1, totalPages);

        var users = await userReadRepository.GetForAdminAsync(search, (page - 1) * PageSize, PageSize, cancellationToken);
        return new AdminUserListViewModel
        {
            Search = search,
            Page = page,
            TotalPages = totalPages,
            ActorUserId = actorUserId,
            Users = users.Select(ToUser).ToList()
        };
    }

    public async Task<AdminStartupListViewModel> GetStartupsAsync(string? search, int page, CancellationToken cancellationToken)
    {
        var total = await startupReadRepository.CountForAdminAsync(search, cancellationToken);
        var totalPages = Math.Max(1, (total + PageSize - 1) / PageSize);
        page = Math.Clamp(page < 1 ? 1 : page, 1, totalPages);

        var startups = await startupReadRepository.GetForAdminAsync(search, (page - 1) * PageSize, PageSize, cancellationToken);
        return new AdminStartupListViewModel
        {
            Search = search,
            Page = page,
            TotalPages = totalPages,
            Startups = startups.Select(st => new AdminStartupItemViewModel { Id = st.Id, Name = st.Name, IsActive = st.IsActive }).ToList()
        };
    }

    public async Task<AdminResult> SetMentorAsync(int userId, bool isMentor, CancellationToken cancellationToken) =>
        await userWriteRepository.SetMentorAsync(userId, isMentor, cancellationToken) ? AdminResult.Saved : AdminResult.NotFound;

    public async Task<AdminResult> SetInvestorAsync(int userId, bool isInvestor, CancellationToken cancellationToken) =>
        await userWriteRepository.SetInvestorAsync(userId, isInvestor, cancellationToken) ? AdminResult.Saved : AdminResult.NotFound;

    public async Task<AdminResult> SetUserAsync(int userId, bool isUser, CancellationToken cancellationToken) =>
        await userWriteRepository.SetUserAsync(userId, isUser, cancellationToken) ? AdminResult.Saved : AdminResult.NotFound;

    public async Task<AdminResult> SetAdminAsync(int actorUserId, int userId, bool isAdmin, CancellationToken cancellationToken)
    {
        var user = await userReadRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return AdminResult.NotFound;
        }

        if (!isAdmin && (actorUserId == userId || await IsLastActiveAdminAsync(user, cancellationToken)))
        {
            return AdminResult.NotAllowed;
        }

        return await userWriteRepository.SetAdminAsync(userId, isAdmin, cancellationToken) ? AdminResult.Saved : AdminResult.NotFound;
    }

    public async Task<AdminResult> ActivateAsync(int userId, CancellationToken cancellationToken) =>
        await userWriteRepository.ActivateAsync(userId, cancellationToken) ? AdminResult.Saved : AdminResult.NotFound;

    public async Task<AdminResult> DeactivateAsync(int actorUserId, int userId, CancellationToken cancellationToken)
    {
        var blocked = await BlockRemovingAsync(actorUserId, userId, cancellationToken);
        if (blocked is not null)
        {
            return blocked.Value;
        }

        return await userWriteRepository.DeactivateAsync(userId, cancellationToken) ? AdminResult.Saved : AdminResult.NotFound;
    }

    public async Task<AdminResult> DeleteAsync(int actorUserId, int userId, CancellationToken cancellationToken)
    {
        var blocked = await BlockRemovingAsync(actorUserId, userId, cancellationToken);
        if (blocked is not null)
        {
            return blocked.Value;
        }

        var addressKeys = await userWriteRepository.DeleteAsync(userId, cancellationToken);
        if (addressKeys is null)
        {
            return AdminResult.NotFound;
        }

        foreach (var addressKey in addressKeys)
        {
            fileStorage.Delete(addressKey);
        }

        return AdminResult.Saved;
    }

    /// <summary>
    /// Stops an admin from removing their own account, the last active admin, or the bootstrap admin.
    /// </summary>
    private async Task<AdminResult?> BlockRemovingAsync(int actorUserId, int userId, CancellationToken cancellationToken)
    {
        if (actorUserId == userId)
        {
            return AdminResult.NotAllowed;
        }

        var user = await userReadRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return AdminResult.NotFound;
        }

        if (IsBootstrapAdmin(user) || await IsLastActiveAdminAsync(user, cancellationToken))
        {
            return AdminResult.NotAllowed;
        }

        return null;
    }

    private async Task<bool> IsLastActiveAdminAsync(User user, CancellationToken cancellationToken) =>
        user.IsAdmin && user.IsActive && await userReadRepository.CountActiveAdminsAsync(cancellationToken) <= 1;

    private bool IsBootstrapAdmin(User user) =>
        bootstrapEmail is not null && user.NormalizedEmail == bootstrapEmail;

    private AdminUserItemViewModel ToUser(User user) =>
        new()
        {
            Id = user.Id,
            Name = user.Name,
            Surname = user.Surname,
            Email = user.Email,
            IsActive = user.IsActive,
            IsMentor = user.IsMentor,
            IsInvestor = user.IsInvestor,
            IsAdmin = user.IsAdmin,
            IsUser = user.IsUser,
            IsBootstrapAdmin = IsBootstrapAdmin(user)
        };
}
