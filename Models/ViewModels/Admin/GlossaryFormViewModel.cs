using System.ComponentModel.DataAnnotations;

namespace StartupLab.Models.ViewModels.Admin;

/// <summary>
/// A glossary entry an admin adds or edits. The definition is Markdown.
/// </summary>
public class GlossaryFormViewModel
{
    public const int MaxTermLength = 200;
    public const int MaxDefinitionLength = 20000;

    public int Id { get; set; }

    [Required(ErrorMessage = "The term is required.")]
    [StringLength(MaxTermLength, ErrorMessage = "The term can be at most 200 characters.")]
    public string? Term { get; set; }

    [Required(ErrorMessage = "The definition is required.")]
    [StringLength(MaxDefinitionLength, ErrorMessage = "The definition is too long.")]
    public string? Definition { get; set; }

    public int DisplayOrder { get; set; }
}
