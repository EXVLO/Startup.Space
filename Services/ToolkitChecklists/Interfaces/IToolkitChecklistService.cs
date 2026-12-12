using StartupLab.Models.ViewModels.Toolkit;

namespace StartupLab.Services.ToolkitChecklists.Interfaces;

/// <summary>
/// The founder checklist in the Founders Toolkit and each user's progress on it.
/// Items are only soft deleted, through the <c>isActive</c> value of <see cref="UpdateItemAsync"/>.
/// </summary>
public interface IToolkitChecklistService
{
    /// <summary>
    /// Gets the active checklist items in display order. When <paramref name="userId"/> is given, each item shows
    /// whether that user has done it. The list is empty when there are no items.
    /// </summary>
    Task<ToolkitChecklistViewModel> GetChecklistAsync(int? userId, CancellationToken cancellationToken);

    /// <summary>
    /// Marks an item as done or not done for the user. Returns false if the item doesn't exist or is inactive.
    /// </summary>
    Task<bool> SetProgressAsync(int userId, int toolkitChecklistId, bool isCompleted, CancellationToken cancellationToken);

    /// <summary>
    /// Gets every checklist item, including hidden ones, in display order. The caller must check that the user is an admin.
    /// </summary>
    Task<IReadOnlyList<ToolkitChecklistItemViewModel>> GetAllItemsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Adds an item to the checklist and returns it with its new id.
    /// </summary>
    Task<ToolkitChecklistItemViewModel> AddItemAsync(string label, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Changes an item's label and position, and shows or hides it. Returns false if the item doesn't exist.
    /// </summary>
    Task<bool> UpdateItemAsync(int toolkitChecklistId, string label, int displayOrder, bool isActive, CancellationToken cancellationToken);
}
