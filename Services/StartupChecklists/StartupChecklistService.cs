using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.Startups;
using StartupLab.Repositories.StartupChecklists.Interfaces;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.StartupChecklists.Interfaces;
using StartupLab.Services.Startups;

namespace StartupLab.Services.StartupChecklists;

/// <summary>
/// Implementation of <see cref="IStartupChecklistService"/>.
/// </summary>
public class StartupChecklistService(IStartupChecklistReadRepository checklistReadRepository, IStartupChecklistWriteRepository checklistWriteRepository, IStartupReadRepository startupReadRepository, IUserReadRepository userReadRepository) : IStartupChecklistService
{
    private const int MaxItems = 100;

    public async Task<StartupChecklistViewModel?> GetChecklistAsync(int userId, int startupId, CancellationToken cancellationToken)
    {
        var startup = await startupReadRepository.GetByIdAsync(startupId, cancellationToken);
        if (startup is null || !await MayChangeAsync(userId, startupId, cancellationToken))
        {
            return null;
        }

        var items = await checklistReadRepository.GetItemsAsync(MaxItems, cancellationToken);
        var progress = (await checklistReadRepository.GetProgressAsync(startupId, cancellationToken))
            .Where(sp => sp.IsCompleted)
            .ToDictionary(sp => sp.StartupChecklistId);

        var itemModels = items
            .Select(c => ToItem(c, progress.GetValueOrDefault(c.Id)))
            .ToList();

        return new StartupChecklistViewModel
        {
            StartupId = startup.Id,
            StartupName = startup.Name,
            Items = itemModels,
            CompletedCount = itemModels.Count(c => c.IsCompleted)
        };
    }

    public async Task<StartupChange> SetProgressAsync(int userId, int startupId, int startupChecklistId, bool isCompleted, CancellationToken cancellationToken)
    {
        if (await startupReadRepository.GetByIdAsync(startupId, cancellationToken) is null)
        {
            return StartupChange.NotFound;
        }

        if (!await MayChangeAsync(userId, startupId, cancellationToken))
        {
            return StartupChange.NotAllowed;
        }

        // The repository accepts inactive items too, but a hidden item must not be changed from the page.
        var items = await checklistReadRepository.GetItemsAsync(MaxItems, cancellationToken);
        if (!items.Any(c => c.Id == startupChecklistId))
        {
            return StartupChange.NotFound;
        }

        return await checklistWriteRepository.SetProgressAsync(startupId, startupChecklistId, isCompleted, cancellationToken)
            ? StartupChange.Saved
            : StartupChange.NotFound;
    }

    public async Task<IReadOnlyList<StartupChecklistItemViewModel>> GetAllItemsAsync(CancellationToken cancellationToken)
    {
        var items = await checklistReadRepository.GetAllItemsAsync(MaxItems, cancellationToken);
        return items.Select(c => ToItem(c, null)).ToList();
    }

    public async Task<StartupChecklistItemViewModel> AddItemAsync(string label, int displayOrder, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);

        var item = await checklistWriteRepository.AddItemAsync(label.Trim(), displayOrder, cancellationToken);
        return ToItem(item, null);
    }

    public async Task<bool> UpdateItemAsync(int startupChecklistId, string label, int displayOrder, bool isActive, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);

        return await checklistWriteRepository.UpdateItemAsync(startupChecklistId, label.Trim(), displayOrder, isActive, cancellationToken);
    }

    /// <summary>
    /// Checks that the user is active and either one of the startup's active founders or an admin,
    /// the same rule <c>StartupService</c> uses for editing (overview §7.4).
    /// </summary>
    private async Task<bool> MayChangeAsync(int userId, int startupId, CancellationToken cancellationToken)
    {
        var user = await userReadRepository.GetByIdAsync(userId, cancellationToken);
        if (user is not { IsActive: true })
        {
            return false;
        }

        return user.IsAdmin || await startupReadRepository.IsFounderAsync(startupId, userId, cancellationToken);
    }

    private static StartupChecklistItemViewModel ToItem(StartupChecklist item, StartupChecklistProgress? progress) =>
        new()
        {
            Id = item.Id,
            Label = item.Label,
            DisplayOrder = item.DisplayOrder,
            IsActive = item.IsActive,
            IsCompleted = progress is not null,
            DateCompleted = progress?.DateCompleted
        };
}
