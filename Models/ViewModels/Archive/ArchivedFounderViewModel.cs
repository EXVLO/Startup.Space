namespace StartupLab.Models.ViewModels.Archive;

/// <summary>
/// One inactive founder in the Archive. Only the name is shown, because the account was deactivated (team decision for Q-AR-1).
/// </summary>
public class ArchivedFounderViewModel
{
    public string Name { get; init; } = string.Empty;

    public string Surname { get; init; } = string.Empty;
}
