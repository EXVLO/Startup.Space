using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Repositories.StartupChecklists.Interfaces;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.StartupChecklists;
using StartupLab.Services.Startups;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="StartupChecklistService"/>.
/// </summary>
public class StartupChecklistServiceTest
{
    private readonly IStartupChecklistReadRepository checklistRead = Substitute.For<IStartupChecklistReadRepository>();
    private readonly IStartupChecklistWriteRepository checklistWrite = Substitute.For<IStartupChecklistWriteRepository>();
    private readonly IStartupReadRepository startups = Substitute.For<IStartupReadRepository>();
    private readonly IUserReadRepository users = Substitute.For<IUserReadRepository>();
    private readonly StartupChecklistService service;

    public StartupChecklistServiceTest()
    {
        service = new StartupChecklistService(checklistRead, checklistWrite, startups, users);
    }

    [Fact]
    public async Task GetChecklist_ReturnsNullWhenTheStartupIsMissingOrTheUserMayNotChangeIt()
    {
        startups.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns((Startup?)null);
        Assert.Null(await service.GetChecklistAsync(1, 5, CancellationToken.None));

        startups.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns(new Startup { Id = 5, Name = "Lab" });
        users.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new User { Id = 1, IsActive = true });
        startups.IsFounderAsync(5, 1, Arg.Any<CancellationToken>()).Returns(false);

        Assert.Null(await service.GetChecklistAsync(1, 5, CancellationToken.None));
    }

    [Fact]
    public async Task GetChecklist_ShowsCompletedDatesForAFounder()
    {
        var completedOn = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
        startups.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns(new Startup { Id = 5, Name = "Lab" });
        users.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new User { Id = 1, IsActive = true });
        startups.IsFounderAsync(5, 1, Arg.Any<CancellationToken>()).Returns(true);
        checklistRead.GetItemsAsync(100, Arg.Any<CancellationToken>()).Returns(
        [
            new StartupChecklist { Id = 2, Label = "Register the name", DisplayOrder = 1 }
        ]);
        checklistRead.GetProgressAsync(5, Arg.Any<CancellationToken>()).Returns(
        [
            new StartupChecklistProgress { StartupChecklistId = 2, IsCompleted = true, DateCompleted = completedOn }
        ]);

        var page = await service.GetChecklistAsync(1, 5, CancellationToken.None);

        Assert.NotNull(page);
        Assert.Equal("Lab", page.StartupName);
        Assert.Equal(1, page.CompletedCount);
        Assert.Equal(completedOn, Assert.Single(page.Items).DateCompleted);
    }

    [Fact]
    public async Task GetChecklist_AllowsAnAdminWhoIsNotAFounder()
    {
        startups.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns(new Startup { Id = 5, Name = "Lab" });
        users.GetByIdAsync(9, Arg.Any<CancellationToken>()).Returns(new User { Id = 9, IsActive = true, IsAdmin = true });
        checklistRead.GetItemsAsync(100, Arg.Any<CancellationToken>()).Returns([]);
        checklistRead.GetProgressAsync(5, Arg.Any<CancellationToken>()).Returns([]);

        var page = await service.GetChecklistAsync(9, 5, CancellationToken.None);

        Assert.NotNull(page);
        await startups.DidNotReceive().IsFounderAsync(5, 9, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetProgress_ReturnsNotFoundWhenTheStartupOrItemIsMissing()
    {
        startups.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns((Startup?)null);

        Assert.Equal(StartupChange.NotFound, await service.SetProgressAsync(1, 5, 2, true, CancellationToken.None));
    }

    [Fact]
    public async Task SetProgress_ReturnsNotAllowedForAStranger()
    {
        startups.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns(new Startup { Id = 5 });
        users.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new User { Id = 1, IsActive = false });

        Assert.Equal(StartupChange.NotAllowed, await service.SetProgressAsync(1, 5, 2, true, CancellationToken.None));
        await checklistWrite.DidNotReceiveWithAnyArgs().SetProgressAsync(0, 0, false, CancellationToken.None);
    }

    [Fact]
    public async Task SetProgress_SavesAVisibleItemForAFounder()
    {
        startups.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns(new Startup { Id = 5 });
        users.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new User { Id = 1, IsActive = true });
        startups.IsFounderAsync(5, 1, Arg.Any<CancellationToken>()).Returns(true);
        checklistRead.GetItemsAsync(100, Arg.Any<CancellationToken>()).Returns([new StartupChecklist { Id = 2, Label = "Register" }]);
        checklistWrite.SetProgressAsync(5, 2, true, Arg.Any<CancellationToken>()).Returns(true);

        Assert.Equal(StartupChange.Saved, await service.SetProgressAsync(1, 5, 2, true, CancellationToken.None));
    }

    [Fact]
    public async Task SetProgress_ReturnsNotFoundForAHiddenItem()
    {
        startups.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns(new Startup { Id = 5 });
        users.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new User { Id = 1, IsActive = true });
        startups.IsFounderAsync(5, 1, Arg.Any<CancellationToken>()).Returns(true);
        checklistRead.GetItemsAsync(100, Arg.Any<CancellationToken>()).Returns([]);

        Assert.Equal(StartupChange.NotFound, await service.SetProgressAsync(1, 5, 2, true, CancellationToken.None));
    }

    [Fact]
    public async Task AddItem_TrimsTheLabelAndUpdateRejectsABlankOne()
    {
        checklistWrite.AddItemAsync("Register", 1, Arg.Any<CancellationToken>())
            .Returns(new StartupChecklist { Id = 2, Label = "Register", DisplayOrder = 1 });

        var item = await service.AddItemAsync(" Register ", 1, CancellationToken.None);

        Assert.Equal(2, item.Id);
        Assert.False(item.IsCompleted);
        await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateItemAsync(2, " ", 1, true, CancellationToken.None));
    }
}
