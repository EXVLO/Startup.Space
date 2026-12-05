using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using StartupLab.Models.ViewModels.Categories;

namespace StartupLab.Models.ViewModels.Startups;

/// <summary>
/// The form to create a startup on My Startups. The cover photo and documents are sent as files next to it.
/// </summary>
public class StartupCreateViewModel
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(StartupFormViewModel.MaxNameLength, ErrorMessage = "Name can be at most 100 characters.")]
    public string? Name { get; set; }

    [StringLength(StartupFormViewModel.MaxDescriptionLength, ErrorMessage = "Description can be at most 2000 characters.")]
    public string? Description { get; set; }

    /// <summary>
    /// The creator's own role in the startup, for example CEO. Optional.
    /// </summary>
    [StringLength(50, ErrorMessage = "Role can be at most 50 characters.")]
    public string? Role { get; set; }

    /// <summary>
    /// Ids of the chosen categories.
    /// </summary>
    public List<int> CategoryIds { get; set; } = [];

    /// <summary>
    /// Link addresses, one per row. Blank rows are skipped.
    /// </summary>
    public List<string?> LinkUrls { get; set; } = [];

    /// <summary>
    /// Link titles, matching <see cref="LinkUrls"/> by position.
    /// </summary>
    public List<string?> LinkTitles { get; set; } = [];

    /// <summary>
    /// Active categories to choose from, sorted by title.
    /// </summary>
    [BindNever]
    public IReadOnlyList<CategoryItemViewModel> Categories { get; set; } = [];

    /// <summary>
    /// Roles the form suggests.
    /// </summary>
    [BindNever]
    public IReadOnlyList<string> RoleSuggestions { get; set; } = [];

    /// <summary>
    /// A message about the uploaded files or links, shown above the form, or null.
    /// </summary>
    [BindNever]
    public string? Error { get; set; }
}
