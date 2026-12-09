using System.ComponentModel.DataAnnotations;

namespace StartupLab.Models.ViewModels.Admin;

/// <summary>
/// A checklist item an admin adds or edits.
/// </summary>
public class ChecklistItemFormViewModel
{
    public const int MaxLabelLength = 500;

    public int Id { get; set; }

    [Required(ErrorMessage = "The label is required.")]
    [StringLength(MaxLabelLength, ErrorMessage = "The label can be at most 500 characters.")]
    public string? Label { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
