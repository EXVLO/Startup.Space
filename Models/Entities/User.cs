using Microsoft.AspNetCore.Identity;

namespace StartupLab.Models.Entities;

/// <summary>
/// A person with an account. Every user is a founder, and an admin can also make them a mentor.
/// Login data such as email and password hash comes from <see cref="IdentityUser{TKey}"/>.
/// </summary>
public class User : IdentityUser<int>
{
    public string Name { get; set; } = string.Empty;

    public string? Surname { get; set; }

    public DateTime DateCreated { get; set; }

    public DateTime? DateModified { get; set; }

    public string? Description { get; set; }

    /// <summary>
    /// True if an admin gave this user the mentor role.
    /// </summary>
    public bool IsMentor { get; set; } = false;

    /// <summary>
    /// True if an admin marked this user as an investor.
    /// </summary>
    public bool IsInvestor { get; set; } = false;

    /// <summary>
    /// True if this user can manage other users, for example give the mentor role.
    /// </summary>
    public bool IsAdmin { get; set; } = false;

    /// <summary>
    /// True when this person is shown as a founder on the public pages. An admin can unmark an admin-only account.
    /// </summary>
    public bool IsUser { get; set; } = true;

    /// <summary>
    /// False when the account is deactivated.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// True when an admin chose this person for the community hero. At most five are shown.
    /// </summary>
    public bool IsHighlighted { get; set; }

    /// <summary>
    /// The profile photo, or null if the user has none.
    /// </summary>
    public UserPhoto? Photo { get; set; }

    public ICollection<UserContact> Contacts { get; set; } = [];

    public ICollection<UserExperience> Experiences { get; set; } = [];

    public ICollection<UserStartup> UserStartups { get; set; } = [];

    public ICollection<ToolkitChecklistProgress> ToolkitChecklistProgress { get; set; } = [];
}
