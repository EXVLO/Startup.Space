using StartupLab.Models.ViewModels.Startups;
using StartupLab.Services.Startups;

namespace StartupLab.Services.StartupChecklists.Interfaces;

/// <summary>
/// The startup checklist: one shared list of items, with each startup's own progress. Only the startup's active
/// founders and admins may see and mark it (team decision for Q-SU-16). Items are only soft deleted, through the
/// <c>isActive</c> value of <see cref="UpdateItemAsync"/>.
/// </summary>
public interface IStartupChecklistService
{
    /// <summary>
    /// Gets the active checklist items with the startup's progress. Returns null if the startup doesn't exist
    /// or the user isn't one of its active founders or an admin.
    /// </summary>
    Task<StartupChecklistViewModel?> GetChecklistAsync(int userId, int startupId, CancellationToken cancellationToken);

    /// <summary>
    /// Marks an item as done or not done for the startup. Returns <see cref="StartupChange.NotFound"/> if the startup
    /// or the item doesn't exist, or the item is inactive.
    /// </summary>
    Task<StartupChange> SetProgressAsync(int userId, int startupId, int startupChecklistId, bool isCompleted, CancellationToken cancellationToken);

    /// <summary>
    /// Gets every checklist item, including hidden ones, in display order. The caller must check that the user is an admin.
    /// </summary>
    Task<IReadOnlyList<StartupChecklistItemViewModel>> GetAllItemsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Adds an item to the checklist and returns it with its new id. Every startup sees it as not done.
    /// The caller must check that the user is an admin.
    /// </summary>
    Task<StartupChecklistItemViewModel> AddItemAsync(string label, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Changes an item's label and position, and shows or hides it. Returns false if the item doesn't exist.
    /// The caller must check that the user is an admin.
    /// </summary>
    Task<bool> UpdateItemAsync(int startupChecklistId, string label, int displayOrder, bool isActive, CancellationToken cancellationToken);
}
