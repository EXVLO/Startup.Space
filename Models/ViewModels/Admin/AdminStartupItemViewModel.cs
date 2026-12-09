namespace StartupLab.Models.ViewModels.Admin;

/// <summary>
/// One startup on the admin startups page.
/// </summary>
public class AdminStartupItemViewModel
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public bool IsActive { get; init; }
}
