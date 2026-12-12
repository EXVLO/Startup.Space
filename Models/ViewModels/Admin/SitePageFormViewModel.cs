using System.ComponentModel.DataAnnotations;

namespace StartupLab.Models.ViewModels.Admin;

/// <summary>
/// The Privacy Policy or FAQ text an admin edits. The content is Markdown.
/// </summary>
public class SitePageFormViewModel
{
    public const int MaxTitleLength = 200;

    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "The title is required.")]
    [StringLength(MaxTitleLength, ErrorMessage = "The title can be at most 200 characters.")]
    public string? Title { get; set; }

    public string? Content { get; set; }
}
