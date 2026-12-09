using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using StartupLab.Models.ViewModels.Categories;
using StartupLab.Models.ViewModels.News;

namespace StartupLab.Models.ViewModels.Admin;

/// <summary>
/// The admin page for one news item: its text, tags, photos and video links.
/// </summary>
public class AdminNewsEditViewModel
{
    public const int MaxTitleLength = 200;
    public const int MaxDescriptionLength = 20000;

    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(MaxTitleLength, ErrorMessage = "Title can be at most 200 characters.")]
    public string? Title { get; set; }

    [StringLength(MaxDescriptionLength, ErrorMessage = "Description is too long.")]
    public string? Description { get; set; }

    /// <summary>
    /// The description turned into HTML, for the preview.
    /// </summary>
    [BindNever]
    public string DescriptionHtml { get; set; } = string.Empty;

    public bool IsPrimary { get; set; }

    public List<int> TagIds { get; set; } = [];

    [BindNever]
    public IReadOnlyList<TagItemViewModel> Tags { get; set; } = [];

    [BindNever]
    public IReadOnlyList<NewsMediaItemViewModel> Photos { get; set; } = [];

    [BindNever]
    public IReadOnlyList<NewsMediaItemViewModel> Videos { get; set; } = [];
}
