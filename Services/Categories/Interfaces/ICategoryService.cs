using StartupLab.Models.ViewModels.Categories;

namespace StartupLab.Services.Categories.Interfaces;

/// <summary>
/// Startup categories and news tags: lists for filters, and create, edit and soft delete.
/// Both are only soft deleted, because they have <c>is_active</c>. Assigning them to a startup or a news item
/// stays in the startup and news services.
/// </summary>
public interface ICategoryService
{
    /// <summary>
    /// Gets active or inactive categories, sorted by title. The list is empty when there are none.
    /// </summary>
    Task<IReadOnlyList<CategoryItemViewModel>> GetCategoriesAsync(bool isActive, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a category by id, or null if not found.
    /// </summary>
    Task<CategoryItemViewModel?> GetCategoryAsync(int categoryId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a category and returns it with its new id.
    /// </summary>
    Task<CategoryItemViewModel> CreateCategoryAsync(string title, string? description, CancellationToken cancellationToken);

    /// <summary>
    /// Changes a category's title and description. Returns false if the category doesn't exist.
    /// </summary>
    Task<bool> UpdateCategoryAsync(int categoryId, string title, string? description, CancellationToken cancellationToken);

    /// <summary>
    /// Makes an inactive category active again. Returns false if the category doesn't exist.
    /// </summary>
    Task<bool> ActivateCategoryAsync(int categoryId, CancellationToken cancellationToken);

    /// <summary>
    /// Makes a category inactive (soft delete), which hides it from filters. Returns false if the category doesn't exist.
    /// </summary>
    Task<bool> DeactivateCategoryAsync(int categoryId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets active or inactive tags, sorted by title. The list is empty when there are none.
    /// </summary>
    Task<IReadOnlyList<TagItemViewModel>> GetTagsAsync(bool isActive, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a tag by id, or null if not found.
    /// </summary>
    Task<TagItemViewModel?> GetTagAsync(int tagId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a tag and returns it with its new id.
    /// </summary>
    Task<TagItemViewModel> CreateTagAsync(string title, string? description, CancellationToken cancellationToken);

    /// <summary>
    /// Changes a tag's title and description. Returns false if the tag doesn't exist.
    /// </summary>
    Task<bool> UpdateTagAsync(int tagId, string title, string? description, CancellationToken cancellationToken);

    /// <summary>
    /// Makes an inactive tag active again. Returns false if the tag doesn't exist.
    /// </summary>
    Task<bool> ActivateTagAsync(int tagId, CancellationToken cancellationToken);

    /// <summary>
    /// Makes a tag inactive (soft delete), which hides it from filters. Returns false if the tag doesn't exist.
    /// </summary>
    Task<bool> DeactivateTagAsync(int tagId, CancellationToken cancellationToken);
}
