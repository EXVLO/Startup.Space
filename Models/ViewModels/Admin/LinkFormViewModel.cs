using System.ComponentModel.DataAnnotations;

namespace StartupLab.Models.ViewModels.Admin;

/// <summary>
/// A link an admin adds or edits: a toolkit video, a toolkit document, or a news video.
/// </summary>
public class LinkFormViewModel
{
    public const int MaxUrlLength = 2000;
    public const int MaxTitleLength = 200;
    public const int MaxDescriptionLength = 2000;

    public int Id { get; set; }

    [Required(ErrorMessage = "The link is required.")]
    [StringLength(MaxUrlLength, ErrorMessage = "The link can be at most 2000 characters.")]
    public string? Url { get; set; }

    [StringLength(MaxTitleLength)]
    public string? Title { get; set; }

    [StringLength(MaxDescriptionLength)]
    public string? Description { get; set; }

    public int DisplayOrder { get; set; }
}
