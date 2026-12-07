using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Repositories.ToolkitChecklists.Interfaces;
using StartupLab.Services.ToolkitChecklists;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="ToolkitChecklistService"/>.
/// </summary>
public class ToolkitChecklistServiceTest
{
    private readonly IToolkitChecklistReadRepository checklistRead = Substitute.For<IToolkitChecklistReadRepository>();
    private readonly IToolkitChecklistWriteRepository checklistWrite = Substitute.For<IToolkitChecklistWriteRepository>();
    private readonly ToolkitChecklistService service;

    public ToolkitChecklistServiceTest()
    {
        service = new ToolkitChecklistService(checklistRead, checklistWrite);
    }

    [Fact]
    public async Task GetChecklist_ShowsItemsWithoutProgressForAVisitor()
    {
        checklistRead.GetItemsAsync(100, Arg.Any<CancellationToken>()).Returns(
        [
            new ToolkitChecklist { Id = 1, Label = "Write a pitch", DisplayOrder = 1 }
        ]);

        var page = await service.GetChecklistAsync(null, CancellationToken.None);

        Assert.False(page.IsSignedIn);
        Assert.Equal(0, page.CompletedCount);
        Assert.False(Assert.Single(page.Items).IsCompleted);
        await checklistRead.DidNotReceiveWithAnyArgs().GetProgressAsync(0, CancellationToken.None);
    }

    [Fact]
    public async Task GetChecklist_MarksTheSignedInUsersCompletedItems()
    {
        checklistRead.GetItemsAsync(100, Arg.Any<CancellationToken>()).Returns(
        [
            new ToolkitChecklist { Id = 1, Label = "Write a pitch", DisplayOrder = 1 },
            new ToolkitChecklist { Id = 2, Label = "Find a mentor", DisplayOrder = 2 }
        ]);
        checklistRead.GetProgressAsync(7, Arg.Any<CancellationToken>()).Returns(
        [
            new ToolkitChecklistProgress { ToolkitChecklistId = 2, IsCompleted = true },
            new ToolkitChecklistProgress { ToolkitChecklistId = 1, IsCompleted = false }
        ]);

        var page = await service.GetChecklistAsync(7, CancellationToken.None);

        Assert.True(page.IsSignedIn);
        Assert.Equal(1, page.CompletedCount);
        Assert.False(page.Items[0].IsCompleted);
        Assert.True(page.Items[1].IsCompleted);
    }

    [Fact]
    public async Task SetProgress_DoesNotSaveAHiddenItem()
    {
        checklistRead.GetItemsAsync(100, Arg.Any<CancellationToken>()).Returns([new ToolkitChecklist { Id = 1, Label = "Shown" }]);

        Assert.False(await service.SetProgressAsync(7, 99, true, CancellationToken.None));
        await checklistWrite.DidNotReceiveWithAnyArgs().SetProgressAsync(0, 0, false, CancellationToken.None);
    }

    [Fact]
    public async Task SetProgress_SavesAVisibleItem()
    {
        checklistRead.GetItemsAsync(100, Arg.Any<CancellationToken>()).Returns([new ToolkitChecklist { Id = 1, Label = "Shown" }]);
        checklistWrite.SetProgressAsync(7, 1, true, Arg.Any<CancellationToken>()).Returns(true);

        Assert.True(await service.SetProgressAsync(7, 1, true, CancellationToken.None));
    }

    [Fact]
    public async Task AddItem_TrimsTheLabel()
    {
        checklistWrite.AddItemAsync("Write a pitch", 2, Arg.Any<CancellationToken>())
            .Returns(new ToolkitChecklist { Id = 4, Label = "Write a pitch", DisplayOrder = 2 });

        var item = await service.AddItemAsync("  Write a pitch  ", 2, CancellationToken.None);

        Assert.Equal(4, item.Id);
        Assert.False(item.IsCompleted);
    }

    [Fact]
    public async Task UpdateItem_RejectsABlankLabel()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateItemAsync(1, "  ", 1, true, CancellationToken.None));
        await checklistWrite.DidNotReceiveWithAnyArgs().UpdateItemAsync(0, null!, 0, false, CancellationToken.None);
    }
}
