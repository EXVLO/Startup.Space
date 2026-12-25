namespace StartupLab.Models.Entities;

/// <summary>
/// One step of "Your path into the residency" on the home page, for example "Apply".
/// </summary>
public class ResidencyStep
{
    public int Id { get; set; }

    /// <summary>
    /// Position in the timeline. Lower numbers come first.
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// The date as shown, for example "Nov 17 – Dec 7".
    /// </summary>
    public string DateLabel { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
