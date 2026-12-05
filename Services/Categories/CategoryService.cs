using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.Categories;
using StartupLab.Repositories.Categories.Interfaces;
using StartupLab.Repositories.Tags.Interfaces;
using StartupLab.Services.Categories.Interfaces;

namespace StartupLab.Services.Categories;

/// <summary>
/// Implementation of <see cref="ICategoryService"/>.
/// </summary>
public class CategoryService(ICategoryReadRepository categoryReadRepository, ICategoryWriteRepository categoryWriteRepository, ITagReadRepository tagReadRepository, ITagWriteRepository tagWriteRepository) : ICategoryService
{
    private const int MaxItems = 200;

    public async Task<IReadOnlyList<CategoryItemViewModel>> GetCategoriesAsync(bool isActive, CancellationToken cancellationToken)
    {
        var categories = await categoryReadRepository.GetCategoriesAsync(isActive, 0, MaxItems, cancellationToken);
        return categories.Select(ToItem).ToList();
    }

    public async Task<CategoryItemViewModel?> GetCategoryAsync(int categoryId, CancellationToken cancellationToken)
    {
        var category = await categoryReadRepository.GetByIdAsync(categoryId, cancellationToken);
        return category is null ? null : ToItem(category);
    }

    public async Task<CategoryItemViewModel> CreateCategoryAsync(string title, string? description, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        var category = await categoryWriteRepository.CreateAsync(title.Trim(), Clean(description), cancellationToken);
        return ToItem(category);
    }

    public async Task<bool> UpdateCategoryAsync(int categoryId, string title, string? description, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        return await categoryWriteRepository.UpdateAsync(categoryId, title.Trim(), Clean(description), cancellationToken);
    }

    public async Task<bool> ActivateCategoryAsync(int categoryId, CancellationToken cancellationToken) =>
        await categoryWriteRepository.ActivateAsync(categoryId, cancellationToken);

    public async Task<bool> DeactivateCategoryAsync(int categoryId, CancellationToken cancellationToken) =>
        await categoryWriteRepository.DeactivateAsync(categoryId, cancellationToken);

    public async Task<IReadOnlyList<TagItemViewModel>> GetTagsAsync(bool isActive, CancellationToken cancellationToken)
    {
        var tags = await tagReadRepository.GetTagsAsync(isActive, 0, MaxItems, cancellationToken);
        return tags.Select(ToItem).ToList();
    }

    public async Task<TagItemViewModel?> GetTagAsync(int tagId, CancellationToken cancellationToken)
    {
        var tag = await tagReadRepository.GetByIdAsync(tagId, cancellationToken);
        return tag is null ? null : ToItem(tag);
    }

    public async Task<TagItemViewModel> CreateTagAsync(string title, string? description, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        var tag = await tagWriteRepository.CreateAsync(title.Trim(), Clean(description), cancellationToken);
        return ToItem(tag);
    }

    public async Task<bool> UpdateTagAsync(int tagId, string title, string? description, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        return await tagWriteRepository.UpdateAsync(tagId, title.Trim(), Clean(description), cancellationToken);
    }

    public async Task<bool> ActivateTagAsync(int tagId, CancellationToken cancellationToken) =>
        await tagWriteRepository.ActivateAsync(tagId, cancellationToken);

    public async Task<bool> DeactivateTagAsync(int tagId, CancellationToken cancellationToken) =>
        await tagWriteRepository.DeactivateAsync(tagId, cancellationToken);

    /// <summary>
    /// Trims a text value and turns a blank one into null.
    /// </summary>
    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static CategoryItemViewModel ToItem(Category category) =>
        new()
        {
            Id = category.Id,
            Title = category.Title,
            Description = category.Description,
            IsActive = category.IsActive
        };

    private static TagItemViewModel ToItem(Tag tag) =>
        new()
        {
            Id = tag.Id,
            Title = tag.Title,
            Description = tag.Description,
            IsActive = tag.IsActive
        };
}
