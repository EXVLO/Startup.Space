using System.ComponentModel.DataAnnotations;

namespace StartupLab.Models.ViewModels.Admin;

/// <summary>
/// A category or a tag an admin adds or edits.
/// </summary>
public class TaxonomyFormViewModel
{
    public const int MaxTitleLength = 200;
    public const int MaxDescriptionLength = 2000;

    public int Id { get; set; }

    [Required(ErrorMessage = "The title is required.")]
    [StringLength(MaxTitleLength, ErrorMessage = "The title can be at most 200 characters.")]
    public string? Title { get; set; }

    [StringLength(MaxDescriptionLength)]
    public string? Description { get; set; }
}
