namespace StartupLab.Models.ViewModels.Shared;

/// <summary>
/// A checklist with a progress bar, drawn the same way for the startup checklist and the founder pathway.
/// </summary>
/// <param name="Action">Where a tick is posted, for example <c>/Toolkit/Pathway</c>.</param>
/// <param name="ItemFieldName">The form field that carries the item id, for example <c>toolkitChecklistId</c>.</param>
/// <param name="CanTick">False for visitors, who see the items without progress.</param>
public sealed record ChecklistViewModel(string Action, string ItemFieldName, IReadOnlyList<ChecklistRowViewModel> Items, bool CanTick)
{
    public int CompletedCount => Items.Count(i => i.IsCompleted);
}
