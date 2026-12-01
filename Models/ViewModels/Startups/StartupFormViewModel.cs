using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using StartupLab.Models.ViewModels.Categories;

namespace StartupLab.Models.ViewModels.Startups;

/// <summary>
/// The form to create or edit a startup on My Startups.
/// </summary>
public class StartupFormViewModel
{
    public const int MaxNameLength = 100;
    public const int MaxDescriptionLength = 2000;

    /// <summary>
    /// The startup being edited, or null when creating a new one.
    /// </summary>
    [BindNever]
    public int? StartupId { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(MaxNameLength, ErrorMessage = "Name can be at most 100 characters.")]
    public string? Name { get; set; }

    [StringLength(MaxDescriptionLength, ErrorMessage = "Description can be at most 2000 characters.")]
    public string? Description { get; set; }

    /// <summary>
    /// Ids of the chosen categories.
    /// </summary>
    public List<int> CategoryIds { get; set; } = [];

    /// <summary>
    /// False when the startup is inactive. Always true for a new startup.
    /// </summary>
    [BindNever]
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Active categories to choose from, sorted by title.
    /// </summary>
    [BindNever]
    public IReadOnlyList<CategoryItemViewModel> Categories { get; set; } = [];
}
