namespace StartupLab.Models.Entities;

/// <summary>
/// A startup that its founders publish on the site.
/// </summary>
public class Startup
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime DateCreated { get; set; }

    public DateTime? DateModified { get; set; }

    /// <summary>
    /// False when the startup is inactive. Inactive startups are shown in the Archive.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// True when an admin chose this startup for the community hero. At most five are shown.
    /// </summary>
    public bool IsHighlighted { get; set; }

    /// <summary>
    /// A short status shown next to the category on the home page card, for example "Live" or "Cohort 1". Null for none.
    /// </summary>
    public string? StatusLabel { get; set; }

    /// <summary>
    /// The user who created the startup, or who received the creator role later. Only the creator (and admins)
    /// manage the team, roles and archiving. Null when that user was deleted.
    /// </summary>
    public int? CreatorId { get; set; }

    public User? Creator { get; set; }

    public ICollection<StartupPhoto> Photos { get; set; } = [];

    public ICollection<StartupVideo> Videos { get; set; } = [];

    public ICollection<StartupDocument> Documents { get; set; } = [];

    public ICollection<StartupLink> Links { get; set; } = [];

    public ICollection<StartupCategory> StartupCategories { get; set; } = [];

    public ICollection<UserStartup> UserStartups { get; set; } = [];

    public ICollection<StartupChecklistProgress> ChecklistProgress { get; set; } = [];
}
