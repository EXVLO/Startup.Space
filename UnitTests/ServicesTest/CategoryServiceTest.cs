using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Repositories.Categories.Interfaces;
using StartupLab.Repositories.Tags.Interfaces;
using StartupLab.Services.Categories;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="CategoryService"/>.
/// </summary>
public class CategoryServiceTest
{
    private readonly ICategoryReadRepository categoryRead = Substitute.For<ICategoryReadRepository>();
    private readonly ICategoryWriteRepository categoryWrite = Substitute.For<ICategoryWriteRepository>();
    private readonly ITagReadRepository tagRead = Substitute.For<ITagReadRepository>();
    private readonly ITagWriteRepository tagWrite = Substitute.For<ITagWriteRepository>();
    private readonly CategoryService service;

    public CategoryServiceTest()
    {
        service = new CategoryService(categoryRead, categoryWrite, tagRead, tagWrite);
    }

    [Fact]
    public async Task GetCategories_MapsTheRows()
    {
        categoryRead.GetCategoriesAsync(true, 0, 200, Arg.Any<CancellationToken>()).Returns(
        [
            new Category { Id = 1, Title = "Fintech", Description = "Money", IsActive = true }
        ]);

        var categories = await service.GetCategoriesAsync(true, CancellationToken.None);

        Assert.Equal("Fintech", Assert.Single(categories).Title);
    }

    [Fact]
    public async Task GetCategory_ReturnsNullWhenItDoesNotExist()
    {
        categoryRead.GetByIdAsync(4, Arg.Any<CancellationToken>()).Returns((Category?)null);

        Assert.Null(await service.GetCategoryAsync(4, CancellationToken.None));
    }

    [Fact]
    public async Task CreateCategory_TrimsTheTitleAndDropsABlankDescription()
    {
        categoryWrite.CreateAsync("Fintech", null, Arg.Any<CancellationToken>())
            .Returns(new Category { Id = 2, Title = "Fintech", IsActive = true });

        var category = await service.CreateCategoryAsync("  Fintech  ", "   ", CancellationToken.None);

        Assert.Equal(2, category.Id);
        Assert.Null(category.Description);
    }

    [Fact]
    public async Task CreateCategory_RejectsABlankTitle()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateCategoryAsync("  ", null, CancellationToken.None));
        await categoryWrite.DidNotReceiveWithAnyArgs().CreateAsync(null!, null, CancellationToken.None);
    }

    [Fact]
    public async Task UpdateCategory_ReturnsWhetherTheRowWasSaved()
    {
        categoryWrite.UpdateAsync(2, "Health", "Care", Arg.Any<CancellationToken>()).Returns(true);

        Assert.True(await service.UpdateCategoryAsync(2, " Health ", " Care ", CancellationToken.None));
    }

    [Fact]
    public async Task ActivateAndDeactivateCategory_PassTheIdThrough()
    {
        categoryWrite.ActivateAsync(2, Arg.Any<CancellationToken>()).Returns(true);
        categoryWrite.DeactivateAsync(2, Arg.Any<CancellationToken>()).Returns(false);

        Assert.True(await service.ActivateCategoryAsync(2, CancellationToken.None));
        Assert.False(await service.DeactivateCategoryAsync(2, CancellationToken.None));
    }

    [Fact]
    public async Task GetTag_ReturnsNullWhenItDoesNotExist()
    {
        tagRead.GetByIdAsync(8, Arg.Any<CancellationToken>()).Returns((Tag?)null);

        Assert.Null(await service.GetTagAsync(8, CancellationToken.None));
    }

    [Fact]
    public async Task CreateTag_TrimsTheTitle()
    {
        tagRead.GetTagsAsync(false, 0, 200, Arg.Any<CancellationToken>()).Returns([]);
        tagWrite.CreateAsync("Launch", "Day", Arg.Any<CancellationToken>())
            .Returns(new Tag { Id = 5, Title = "Launch", Description = "Day", IsActive = true });

        var tags = await service.GetTagsAsync(false, CancellationToken.None);
        var tag = await service.CreateTagAsync(" Launch ", " Day ", CancellationToken.None);

        Assert.Empty(tags);
        Assert.Equal(5, tag.Id);
        Assert.Equal("Day", tag.Description);
    }

    [Fact]
    public async Task UpdateActivateAndDeactivateTag_PassThrough()
    {
        tagWrite.UpdateAsync(5, "Launch", null, Arg.Any<CancellationToken>()).Returns(true);
        tagWrite.ActivateAsync(5, Arg.Any<CancellationToken>()).Returns(true);
        tagWrite.DeactivateAsync(5, Arg.Any<CancellationToken>()).Returns(false);

        Assert.True(await service.UpdateTagAsync(5, "Launch", "  ", CancellationToken.None));
        Assert.True(await service.ActivateTagAsync(5, CancellationToken.None));
        Assert.False(await service.DeactivateTagAsync(5, CancellationToken.None));
    }
}
