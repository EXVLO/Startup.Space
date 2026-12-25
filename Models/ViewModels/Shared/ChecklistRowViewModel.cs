namespace StartupLab.Models.ViewModels.Shared;

/// <summary>
/// One row of a <see cref="ChecklistViewModel"/>: done or not, the label, and when it was done (UTC).
/// </summary>
public sealed record ChecklistRowViewModel(int Id, string Label, bool IsCompleted, DateTime? DateCompleted);
