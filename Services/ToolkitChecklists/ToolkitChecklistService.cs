using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.Toolkit;
using StartupLab.Repositories.ToolkitChecklists.Interfaces;
using StartupLab.Services.ToolkitChecklists.Interfaces;

namespace StartupLab.Services.ToolkitChecklists;

/// <summary>
/// Implementation of <see cref="IToolkitChecklistService"/>.
/// </summary>
public class ToolkitChecklistService(IToolkitChecklistReadRepository checklistReadRepository, IToolkitChecklistWriteRepository checklistWriteRepository) : IToolkitChecklistService
{
    private const int MaxItems = 100;

    public async Task<ToolkitChecklistViewModel> GetChecklistAsync(int? userId, CancellationToken cancellationToken)
    {
        var items = await checklistReadRepository.GetItemsAsync(MaxItems, cancellationToken);

        var completedIds = new HashSet<int>();
        if (userId is int id)
        {
            var progress = await checklistReadRepository.GetProgressAsync(id, cancellationToken);
            completedIds = progress
                .Where(tp => tp.IsCompleted)
                .Select(tp => tp.ToolkitChecklistId)
                .ToHashSet();
        }

        var itemModels = items
            .Select(c => ToItem(c, completedIds.Contains(c.Id)))
            .ToList();

        return new ToolkitChecklistViewModel
        {
            Items = itemModels,
            IsSignedIn = userId is not null,
            CompletedCount = itemModels.Count(c => c.IsCompleted)
        };
    }

    public async Task<IReadOnlyList<ToolkitChecklistItemViewModel>> GetAllItemsAsync(CancellationToken cancellationToken)
    {
        var items = await checklistReadRepository.GetAllItemsAsync(MaxItems, cancellationToken);
        return items.Select(c => ToItem(c, false)).ToList();
    }

    public async Task<bool> SetProgressAsync(int userId, int toolkitChecklistId, bool isCompleted, CancellationToken cancellationToken)
    {
        // The repository accepts inactive items too, but a hidden item must not be changed from the page.
        var items = await checklistReadRepository.GetItemsAsync(MaxItems, cancellationToken);
        if (!items.Any(c => c.Id == toolkitChecklistId))
        {
            return false;
        }

        return await checklistWriteRepository.SetProgressAsync(userId, toolkitChecklistId, isCompleted, cancellationToken);
    }

    public async Task<ToolkitChecklistItemViewModel> AddItemAsync(string label, int displayOrder, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);

        var item = await checklistWriteRepository.AddItemAsync(label.Trim(), displayOrder, cancellationToken);
        return ToItem(item, false);
    }

    public async Task<bool> UpdateItemAsync(int toolkitChecklistId, string label, int displayOrder, bool isActive, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);

        return await checklistWriteRepository.UpdateItemAsync(toolkitChecklistId, label.Trim(), displayOrder, isActive, cancellationToken);
    }

    private static ToolkitChecklistItemViewModel ToItem(ToolkitChecklist item, bool isCompleted) =>
        new()
        {
            Id = item.Id,
            Label = item.Label,
            DisplayOrder = item.DisplayOrder,
            IsActive = item.IsActive,
            IsCompleted = isCompleted
        };
}
