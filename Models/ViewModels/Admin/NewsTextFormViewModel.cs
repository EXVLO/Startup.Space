using System.ComponentModel.DataAnnotations;

namespace StartupLab.Models.ViewModels.Admin;

/// <summary>
/// The form for a news item's title and description.
/// </summary>
public class NewsTextFormViewModel
{
    public const int MaxTitleLength = 200;
    public const int MaxDescriptionLength = 20000;

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(MaxTitleLength, ErrorMessage = "Title can be at most 200 characters.")]
    public string? Title { get; set; }

    [StringLength(MaxDescriptionLength, ErrorMessage = "Description is too long.")]
    public string? Description { get; set; }
}
