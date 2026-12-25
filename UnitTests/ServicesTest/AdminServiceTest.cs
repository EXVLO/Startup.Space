using Microsoft.Extensions.Options;
using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Admin;
using StartupLab.Services.FileStorage.Interfaces;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="AdminService"/>.
/// </summary>
public class AdminServiceTest
{
    private readonly IUserReadRepository users = Substitute.For<IUserReadRepository>();
    private readonly IUserWriteRepository userWrite = Substitute.For<IUserWriteRepository>();
    private readonly IStartupReadRepository startups = Substitute.For<IStartupReadRepository>();
    private readonly IFileStorageService files = Substitute.For<IFileStorageService>();
    private readonly AdminService service;

    public AdminServiceTest()
    {
        service = new AdminService(users, userWrite, startups, files, Options.Create(new AdminOptions { BootstrapEmail = "root@lab.dev" }));
    }

    [Fact]
    public async Task IsActiveAdmin_RequiresAnActiveAdmin()
    {
        users.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new User { Id = 1, IsAdmin = true, IsActive = true });
        users.GetByIdAsync(2, Arg.Any<CancellationToken>()).Returns(new User { Id = 2, IsAdmin = true, IsActive = false });

        Assert.True(await service.IsActiveAdminAsync(1, CancellationToken.None));
        Assert.False(await service.IsActiveAdminAsync(2, CancellationToken.None));
    }

    [Fact]
    public async Task EnsureBootstrapAdmin_DoesNothingWhenAnAdminAlreadyExists()
    {
        users.CountAdminsAsync(Arg.Any<CancellationToken>()).Returns(1);

        await service.EnsureBootstrapAdminAsync("ada@lab.dev", CancellationToken.None);

        await userWrite.DidNotReceiveWithAnyArgs().SetAdminAsync(0, false, CancellationToken.None);
    }

    [Fact]
    public async Task EnsureBootstrapAdmin_PromotesTheConfiguredAccountWhenNoneExists()
    {
        users.CountAdminsAsync(Arg.Any<CancellationToken>()).Returns(0);
        users.GetByEmailAsync("ada@lab.dev", Arg.Any<CancellationToken>()).Returns(new User { Id = 4, Email = "ada@lab.dev" });

        await service.EnsureBootstrapAdminAsync(" ada@lab.dev ", CancellationToken.None);

        await userWrite.Received(1).SetAdminAsync(4, true, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetAdmin_RefusesToRemoveYourOwnRoleOrTheLastActiveAdmin()
    {
        users.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new User { Id = 1, IsAdmin = true, IsActive = true });
        users.CountActiveAdminsAsync(Arg.Any<CancellationToken>()).Returns(1);

        Assert.Equal(AdminResult.NotAllowed, await service.SetAdminAsync(1, 1, false, CancellationToken.None));
        await userWrite.DidNotReceiveWithAnyArgs().SetAdminAsync(0, false, CancellationToken.None);
    }

    [Fact]
    public async Task SetMentor_ReturnsNotFoundWhenTheUserDoesNotExist()
    {
        userWrite.SetMentorAsync(9, true, Arg.Any<CancellationToken>()).Returns(false);

        Assert.Equal(AdminResult.NotFound, await service.SetMentorAsync(9, true, CancellationToken.None));
    }

    [Fact]
    public async Task Deactivate_RefusesTheActingAdmin()
    {
        Assert.Equal(AdminResult.NotAllowed, await service.DeactivateAsync(1, 1, CancellationToken.None));
        await userWrite.DidNotReceiveWithAnyArgs().DeactivateAsync(0, CancellationToken.None);
    }

    [Fact]
    public async Task Delete_RemovesThePhotoAndRefusesTheLastActiveAdmin()
    {
        users.GetByIdAsync(2, Arg.Any<CancellationToken>()).Returns(new User { Id = 2, IsAdmin = false, IsActive = true });
        userWrite.DeleteAsync(2, Arg.Any<CancellationToken>()).Returns(new List<string> { "users/2.jpg" });

        Assert.Equal(AdminResult.Saved, await service.DeleteAsync(1, 2, CancellationToken.None));
        files.Received(1).Delete("users/2.jpg");

        users.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(new User { Id = 3, IsAdmin = true, IsActive = true });
        users.CountActiveAdminsAsync(Arg.Any<CancellationToken>()).Returns(1);
        Assert.Equal(AdminResult.NotAllowed, await service.DeleteAsync(1, 3, CancellationToken.None));
    }

    [Fact]
    public async Task DeactivateAndDelete_RefuseTheBootstrapAdminEvenWhenOtherAdminsExist()
    {
        users.GetByIdAsync(4, Arg.Any<CancellationToken>()).Returns(new User { Id = 4, IsAdmin = true, IsActive = true, NormalizedEmail = "ROOT@LAB.DEV" });
        users.CountActiveAdminsAsync(Arg.Any<CancellationToken>()).Returns(3);

        Assert.Equal(AdminResult.NotAllowed, await service.DeactivateAsync(1, 4, CancellationToken.None));
        Assert.Equal(AdminResult.NotAllowed, await service.DeleteAsync(1, 4, CancellationToken.None));
        await userWrite.DidNotReceiveWithAnyArgs().DeactivateAsync(0, CancellationToken.None);
        await userWrite.DidNotReceiveWithAnyArgs().DeleteAsync(0, CancellationToken.None);
    }

    [Fact]
    public async Task Deactivate_AllowsAnotherAdminWhenMoreThanOneIsActive()
    {
        users.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns(new User { Id = 5, IsAdmin = true, IsActive = true, NormalizedEmail = "SECOND@LAB.DEV" });
        users.CountActiveAdminsAsync(Arg.Any<CancellationToken>()).Returns(2);
        userWrite.DeactivateAsync(5, Arg.Any<CancellationToken>()).Returns(true);

        Assert.Equal(AdminResult.Saved, await service.DeactivateAsync(1, 5, CancellationToken.None));
    }

    [Fact]
    public async Task GetUsers_MarksTheBootstrapAdmin()
    {
        users.CountForAdminAsync(null, Arg.Any<CancellationToken>()).Returns(2);
        users.GetForAdminAsync(null, 0, 12, Arg.Any<CancellationToken>()).Returns(
        [
            new User { Id = 4, Name = "Root", NormalizedEmail = "ROOT@LAB.DEV", IsAdmin = true, IsUser = false },
            new User { Id = 5, Name = "Ada", NormalizedEmail = "ADA@LAB.DEV" }
        ]);

        var page = await service.GetUsersAsync(1, null, 1, CancellationToken.None);

        Assert.True(page.Users[0].IsBootstrapAdmin);
        Assert.False(page.Users[0].IsUser);
        Assert.False(page.Users[1].IsBootstrapAdmin);
        Assert.True(page.Users[1].IsUser);
    }
}
