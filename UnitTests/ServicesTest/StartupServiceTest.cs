using Microsoft.Extensions.Options;
using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Repositories.Categories.Interfaces;
using StartupLab.Repositories.StartupDocuments.Interfaces;
using StartupLab.Repositories.StartupLinks.Interfaces;
using StartupLab.Repositories.StartupPhotos.Interfaces;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Repositories.StartupVideos.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Admin;
using StartupLab.Services.FileStorage;
using StartupLab.Services.FileStorage.Interfaces;
using StartupLab.Services.Startups;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="StartupService"/>.
/// </summary>
public class StartupServiceTest
{
    private readonly IStartupReadRepository startupRead = Substitute.For<IStartupReadRepository>();
    private readonly IStartupWriteRepository startupWrite = Substitute.For<IStartupWriteRepository>();
    private readonly IStartupPhotoReadRepository photoRead = Substitute.For<IStartupPhotoReadRepository>();
    private readonly IStartupPhotoWriteRepository photoWrite = Substitute.For<IStartupPhotoWriteRepository>();
    private readonly IStartupDocumentReadRepository documentRead = Substitute.For<IStartupDocumentReadRepository>();
    private readonly IStartupDocumentWriteRepository documentWrite = Substitute.For<IStartupDocumentWriteRepository>();
    private readonly IStartupLinkWriteRepository linkWrite = Substitute.For<IStartupLinkWriteRepository>();
    private readonly IStartupVideoReadRepository videoRead = Substitute.For<IStartupVideoReadRepository>();
    private readonly IStartupVideoWriteRepository videoWrite = Substitute.For<IStartupVideoWriteRepository>();
    private readonly ICategoryReadRepository categories = Substitute.For<ICategoryReadRepository>();
    private readonly IUserReadRepository users = Substitute.For<IUserReadRepository>();
    private readonly IFileStorageService files = Substitute.For<IFileStorageService>();
    private readonly StartupService service;

    public StartupServiceTest()
    {
        service = new StartupService(startupRead, startupWrite, photoRead, photoWrite, documentRead, documentWrite, linkWrite, videoRead, videoWrite, categories, users, files, Options.Create(new AdminOptions()));
        categories.GetCategoriesAsync(true, 0, 200, Arg.Any<CancellationToken>()).Returns([]);
    }

    [Fact]
    public async Task GetStartupsPage_DropsAnUnknownCategoryAndAnInactiveFounder()
    {
        users.GetByIdAsync(4, Arg.Any<CancellationToken>()).Returns(new User { Id = 4, Name = "Ada", IsActive = false });
        startupRead.CountStartupsAsync(true, "lab", null, null, null, Arg.Any<CancellationToken>()).Returns(0);
        startupRead.GetStartupsAsync(true, "lab", null, null, null, 0, 12, Arg.Any<CancellationToken>()).Returns([]);

        var page = await service.GetStartupsPageAsync("  lab  ", null, 99, 4, 0, CancellationToken.None);

        Assert.Equal("lab", page.Search);
        Assert.Null(page.SelectedCategoryId);
        Assert.Null(page.SelectedFounderId);
        Assert.Null(page.SelectedFounderName);
        Assert.Equal(1, page.Page);
        Assert.Empty(page.Items);
    }

    [Fact]
    public async Task GetStartupsPage_NamesAnActiveFounderAndClampsThePage()
    {
        categories.GetCategoriesAsync(true, 0, 200, Arg.Any<CancellationToken>()).Returns([new Category { Id = 2, Title = "Fintech", IsActive = true }]);
        users.GetByIdAsync(4, Arg.Any<CancellationToken>()).Returns(new User { Id = 4, Name = "Ada", Surname = "Lovelace", IsActive = true });
        startupRead.CountStartupsAsync(true, null, 2, 4, null, Arg.Any<CancellationToken>()).Returns(13);
        startupRead.GetStartupsAsync(true, null, 2, 4, null, 12, 12, Arg.Any<CancellationToken>()).Returns(
        [
            new Startup { Id = 8, Name = "Lab", Photos = [], StartupCategories = [] }
        ]);

        var page = await service.GetStartupsPageAsync("   ", null, 2, 4, 99, CancellationToken.None);

        Assert.Null(page.Search);
        Assert.Equal(2, page.SelectedCategoryId);
        Assert.Equal("Ada Lovelace", page.SelectedFounderName);
        Assert.Equal(2, page.Page);
        Assert.Equal("Lab", Assert.Single(page.Items).Name);
    }

    [Fact]
    public async Task GetDetails_ReturnsNullWhenTheStartupIsMissing()
    {
        startupRead.GetDetailsAsync(8, Arg.Any<CancellationToken>()).Returns((Startup?)null);

        Assert.Null(await service.GetDetailsAsync(8, 1, CancellationToken.None));
    }

    [Fact]
    public async Task GetDetails_LetsAFounderEditAndMarksTheCreator()
    {
        var startup = TeamStartup();
        startupRead.GetDetailsAsync(8, Arg.Any<CancellationToken>()).Returns(startup);
        AllowEdit(1, isFounder: true);

        var details = await service.GetDetailsAsync(8, 1, CancellationToken.None);

        Assert.NotNull(details);
        Assert.True(details.CanEdit);
        Assert.Equal("/Startups/8/Cover", details.CoverUrl);
        Assert.True(Assert.Single(details.Founders).IsCreator);
        Assert.Equal("CEO", details.Founders[0].Role);
        Assert.Equal("Fintech", Assert.Single(details.Categories).Title);
        Assert.Equal("/Startups/8/Documents/3", Assert.Single(details.Documents).Url);
    }

    [Fact]
    public async Task GetMyStartups_FiltersByNameAndMarksStartupsTheUserManages()
    {
        startupRead.GetByFounderAsync(1, 100, Arg.Any<CancellationToken>()).Returns(
        [
            new Startup { Id = 8, Name = "Alpha", CreatorId = 1, Photos = [], StartupCategories = [] },
            new Startup { Id = 9, Name = "Beta", CreatorId = 2, Photos = [], StartupCategories = [] }
        ]);
        users.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new User { Id = 1, IsActive = true });

        var page = await service.GetMyStartupsAsync(1, " alp ", null, CancellationToken.None);

        Assert.Equal("alp", page.Search);
        Assert.Equal(8, Assert.Single(page.Items).Id);
        Assert.Equal([8], page.ManagedStartupIds);
    }

    [Fact]
    public async Task GetCreateForm_IncludesTheRoleSuggestions()
    {
        var form = await service.GetCreateFormAsync(CancellationToken.None);

        Assert.Contains("CEO", form.RoleSuggestions);
        Assert.Empty(form.Categories);
    }

    [Fact]
    public async Task GetEdit_ReturnsNullWhenTheUserMayNotEdit()
    {
        startupRead.GetByIdAsync(8, Arg.Any<CancellationToken>()).Returns(new Startup { Id = 8, CreatorId = 2 });
        users.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new User { Id = 1, IsActive = true });
        startupRead.IsFounderAsync(8, 1, Arg.Any<CancellationToken>()).Returns(false);

        Assert.Null(await service.GetEditAsync(1, 8, CancellationToken.None));
    }

    [Fact]
    public async Task CanEdit_IsTrueForAnAdmin()
    {
        startupRead.GetByIdAsync(8, Arg.Any<CancellationToken>()).Returns(new Startup { Id = 8, CreatorId = 2 });
        users.GetByIdAsync(9, Arg.Any<CancellationToken>()).Returns(new User { Id = 9, IsActive = true, IsAdmin = true });

        Assert.True(await service.CanEditAsync(8, 9, CancellationToken.None));
    }

    [Fact]
    public async Task Create_RejectsAnInactiveUserAndDoesNotSave()
    {
        users.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new User { Id = 1, IsActive = false });

        var result = await service.CreateAsync(1, Blank("Lab"), CancellationToken.None);

        Assert.Null(result.StartupId);
        Assert.Contains("inactive", result.Error);
        await startupWrite.DidNotReceiveWithAnyArgs().CreateAsync(0, null!, null, null, CancellationToken.None);
    }

    [Fact]
    public async Task Create_RejectsARoleThatIsTooLong()
    {
        users.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(ActiveUser(1));

        var result = await service.CreateAsync(1, Blank("Lab") with { Role = new string('a', 51) }, CancellationToken.None);

        Assert.Null(result.StartupId);
        Assert.Contains("50", result.Error);
    }

    [Fact]
    public async Task Create_RejectsALinkThatIsNotHttp()
    {
        users.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(ActiveUser(1));

        var result = await service.CreateAsync(1, Blank("Lab") with { Links = [("javascript:alert(1)", null)] }, CancellationToken.None);

        Assert.Null(result.StartupId);
        Assert.Contains("http://", result.Error);
        await startupWrite.DidNotReceiveWithAnyArgs().CreateAsync(0, null!, null, null, CancellationToken.None);
    }

    [Fact]
    public async Task Create_SavesTheStartupAndSkipsInactiveCategories()
    {
        users.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(ActiveUser(1));
        categories.GetCategoriesAsync(true, 0, 200, Arg.Any<CancellationToken>()).Returns([new Category { Id = 2, Title = "Fintech", IsActive = true }]);
        startupWrite.CreateAsync(1, "Lab", null, "CEO", Arg.Any<CancellationToken>()).Returns(new Startup { Id = 8 });

        var result = await service.CreateAsync(1, new NewStartup(" Lab ", "  ", " CEO ", [2, 99], null, [], []), CancellationToken.None);

        Assert.Equal(8, result.StartupId);
        Assert.Null(result.Error);
        await startupWrite.Received(1).SetCategoriesAsync(8, Arg.Is<IReadOnlyCollection<int>>(ids => ids.SequenceEqual(new[] { 2 })), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_RemovesTheStartupWhenALaterStepFails()
    {
        users.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(ActiveUser(1));
        startupWrite.CreateAsync(1, "Lab", null, null, Arg.Any<CancellationToken>()).Returns(new Startup { Id = 8 });
        linkWrite.AddAsync(8, "https://lab.dev", null, null, 1, Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromException<StartupLink>(new InvalidOperationException("disk")));
        startupWrite.DeleteAsync(8, CancellationToken.None).Returns(["startups/8/cover/a.jpg"]);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(1, Blank("Lab") with { Links = [("https://lab.dev", null)] }, CancellationToken.None));

        await startupWrite.Received(1).DeleteAsync(8, CancellationToken.None);
        files.Received(1).Delete("startups/8/cover/a.jpg");
    }

    [Fact]
    public async Task UpdateInfo_SavesForAFounderAndRefusesAStranger()
    {
        AllowEdit(1, isFounder: false);
        Assert.Equal(StartupChange.NotAllowed, await service.UpdateInfoAsync(1, 8, "Lab", null, [], CancellationToken.None));

        AllowEdit(1, isFounder: true);
        var result = await service.UpdateInfoAsync(1, 8, " Lab ", "  ", [2], CancellationToken.None);

        Assert.Equal(StartupChange.Saved, result);
        await startupWrite.Received(1).UpdateAsync(8, "Lab", null, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Deactivate_IsOnlyAllowedForTheCreatorOrAnAdmin()
    {
        AllowManage(1, creatorId: 2, isFounder: true, isAdmin: false);
        Assert.Equal(StartupChange.NotAllowed, await service.DeactivateAsync(1, 8, CancellationToken.None));

        AllowManage(1, creatorId: 1, isFounder: true, isAdmin: false);
        startupWrite.DeactivateAsync(8, Arg.Any<CancellationToken>()).Returns(true);

        Assert.Equal(StartupChange.Saved, await service.DeactivateAsync(1, 8, CancellationToken.None));
    }

    [Fact]
    public async Task Activate_ReturnsNotFoundWhenTheRowWasNotUpdated()
    {
        AllowManage(1, creatorId: 1, isFounder: true, isAdmin: false);
        startupWrite.ActivateAsync(8, Arg.Any<CancellationToken>()).Returns(false);

        Assert.Equal(StartupChange.NotFound, await service.ActivateAsync(1, 8, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_IsOnlyAllowedForAnAdminAndDeletesTheFiles()
    {
        AllowManage(1, creatorId: 1, isFounder: true, isAdmin: false);
        Assert.Equal(StartupChange.NotAllowed, await service.DeleteAsync(1, 8, CancellationToken.None));

        AllowManage(9, creatorId: 1, isFounder: false, isAdmin: true);
        startupWrite.DeleteAsync(8, Arg.Any<CancellationToken>()).Returns(["startups/8/cover/a.jpg"]);

        Assert.Equal(StartupChange.Saved, await service.DeleteAsync(9, 8, CancellationToken.None));
        files.Received(1).Delete("startups/8/cover/a.jpg");
    }

    [Fact]
    public async Task AddLink_RejectsABadUrlAndAFullList()
    {
        AllowEdit(1, isFounder: true);
        Assert.Equal(StartupChange.InvalidLink, await service.AddLinkAsync(1, 8, "javascript:alert(1)", null, CancellationToken.None));

        startupRead.GetDetailsAsync(8, Arg.Any<CancellationToken>()).Returns(new Startup
        {
            Id = 8,
            Links = Enumerable.Range(1, StartupLimits.MaxLinks).Select(id => new StartupLink { Id = id, Link = "https://lab.dev" }).ToList()
        });

        Assert.Equal(StartupChange.LimitReached, await service.AddLinkAsync(1, 8, " https://lab.dev/more ", " More ", CancellationToken.None));
    }

    [Fact]
    public async Task DeleteLink_ReturnsNotFoundWhenTheLinkIsMissing()
    {
        AllowEdit(1, isFounder: true);
        linkWrite.DeleteAsync(8, 4, Arg.Any<CancellationToken>()).Returns(false);

        Assert.Equal(StartupChange.NotFound, await service.DeleteLinkAsync(1, 8, 4, CancellationToken.None));
    }

    [Fact]
    public async Task AddMember_ReportsAMissingUserAnExistingMemberAndASavedMember()
    {
        AllowManage(1, creatorId: 1, isFounder: true, isAdmin: false);
        Assert.Equal(StartupChange.InvalidRole, await service.AddMemberAsync(1, 8, "ada@lab.dev", new string('a', 51), CancellationToken.None));
        Assert.Equal(StartupChange.UserNotFound, await service.AddMemberAsync(1, 8, "  ", null, CancellationToken.None));

        users.GetByEmailAsync("ada@lab.dev", Arg.Any<CancellationToken>()).Returns(new User { Id = 2, IsActive = true });
        startupRead.IsFounderAsync(8, 2, Arg.Any<CancellationToken>()).Returns(true);
        Assert.Equal(StartupChange.AlreadyMember, await service.AddMemberAsync(1, 8, "ada@lab.dev", " CTO ", CancellationToken.None));

        startupRead.IsFounderAsync(8, 2, Arg.Any<CancellationToken>()).Returns(false);
        startupRead.CountFoundersAsync(8, Arg.Any<CancellationToken>()).Returns(1);
        startupWrite.AddFounderAsync(8, 2, "CTO", Arg.Any<CancellationToken>()).Returns(true);
        Assert.Equal(StartupChange.Saved, await service.AddMemberAsync(1, 8, "ada@lab.dev", " CTO ", CancellationToken.None));
    }

    [Fact]
    public async Task AddMember_StopsAtTheMemberLimit()
    {
        AllowManage(1, creatorId: 1, isFounder: true, isAdmin: false);
        users.GetByEmailAsync("ada@lab.dev", Arg.Any<CancellationToken>()).Returns(new User { Id = 2, IsActive = true });
        startupRead.IsFounderAsync(8, 2, Arg.Any<CancellationToken>()).Returns(false);
        startupRead.CountFoundersAsync(8, Arg.Any<CancellationToken>()).Returns(StartupLimits.MaxMembers);

        Assert.Equal(StartupChange.LimitReached, await service.AddMemberAsync(1, 8, "ada@lab.dev", null, CancellationToken.None));
    }

    [Fact]
    public async Task SetMemberRole_ReturnsNotFoundWhenThePersonIsNotOnTheTeam()
    {
        AllowManage(1, creatorId: 1, isFounder: true, isAdmin: false);
        startupWrite.SetFounderRoleAsync(8, 2, "CTO", Arg.Any<CancellationToken>()).Returns(false);

        Assert.Equal(StartupChange.NotFound, await service.SetMemberRoleAsync(1, 8, 2, " CTO ", CancellationToken.None));
    }

    [Fact]
    public async Task RemoveMember_MakesTheCreatorTransferFirstAndLetsAnotherMemberLeave()
    {
        AllowManage(1, creatorId: 1, isFounder: true, isAdmin: false);
        Assert.Equal(StartupChange.CreatorMustTransferFirst, await service.RemoveMemberAsync(1, 8, 1, CancellationToken.None));

        AllowManage(2, creatorId: 1, isFounder: true, isAdmin: false);
        startupWrite.RemoveFounderAsync(8, 2, Arg.Any<CancellationToken>()).Returns(true);
        Assert.Equal(StartupChange.Saved, await service.RemoveMemberAsync(2, 8, 2, CancellationToken.None));

        AllowManage(3, creatorId: 1, isFounder: false, isAdmin: false);
        Assert.Equal(StartupChange.NotAllowed, await service.RemoveMemberAsync(3, 8, 2, CancellationToken.None));
    }

    [Fact]
    public async Task TransferCreator_RequiresTheNewCreatorToBeAFounder()
    {
        AllowManage(1, creatorId: 1, isFounder: true, isAdmin: false);
        startupRead.IsFounderAsync(8, 2, Arg.Any<CancellationToken>()).Returns(false);
        Assert.Equal(StartupChange.NotFound, await service.TransferCreatorAsync(1, 8, 2, CancellationToken.None));

        startupRead.IsFounderAsync(8, 2, Arg.Any<CancellationToken>()).Returns(true);
        startupWrite.SetCreatorAsync(8, 2, Arg.Any<CancellationToken>()).Returns(true);
        Assert.Equal(StartupChange.Saved, await service.TransferCreatorAsync(1, 8, 2, CancellationToken.None));
    }

    [Fact]
    public async Task SetCover_RejectsAFileThatIsNotAnImage()
    {
        AllowEdit(1, isFounder: true);
        var upload = new FileUpload("notes.txt", 4, () => new MemoryStream("text"u8.ToArray()));

        Assert.Equal(StartupChange.InvalidFile, await service.SetCoverAsync(1, 8, upload, null, CancellationToken.None));
    }

    [Fact]
    public async Task SetCover_SavesTheCoverAndTheLogoAndRemovesTheOldOnes()
    {
        AllowEdit(1, isFounder: true);
        photoRead.GetByStartupIdAsync(8, Arg.Any<CancellationToken>()).Returns(
        [
            new StartupPhoto { Id = 1, StartupId = 8, IsPrimary = true, Title = "Cover", AddressKey = "startups/8/cover/old.jpg" },
            new StartupPhoto { Id = 2, StartupId = 8, Title = "Logo", AddressKey = "startups/8/logo/old.jpg" },
            new StartupPhoto { Id = 3, StartupId = 8, AddressKey = "startups/8/photos/keep.jpg" }
        ]);
        files.SaveAsync(Arg.Any<byte[]>(), "startups/8/cover", ".jpg", Arg.Any<CancellationToken>()).Returns("startups/8/cover/new.jpg");
        files.SaveAsync(Arg.Any<byte[]>(), "startups/8/logo", ".jpg", Arg.Any<CancellationToken>()).Returns("startups/8/logo/new.jpg");
        photoWrite.AddAsync(8, "startups/8/cover/new.jpg", "Cover", null, 0, Arg.Any<CancellationToken>()).Returns(new StartupPhoto { Id = 10, StartupId = 8 });
        photoWrite.AddAsync(8, "startups/8/logo/new.jpg", "Logo", null, 0, Arg.Any<CancellationToken>()).Returns(new StartupPhoto { Id = 11, StartupId = 8 });
        photoWrite.DeleteAsync(8, 1, Arg.Any<CancellationToken>()).Returns("startups/8/cover/old.jpg");
        photoWrite.DeleteAsync(8, 2, Arg.Any<CancellationToken>()).Returns("startups/8/logo/old.jpg");

        var result = await service.SetCoverAsync(1, 8, TestImages.Png("cover.png", 800, 450), new ImageCrop(0.1, 0.1, 0.4), CancellationToken.None);

        Assert.Equal(StartupChange.Saved, result);
        await photoWrite.Received(1).SetPrimaryAsync(8, 10, Arg.Any<CancellationToken>());
        files.Received(1).Delete("startups/8/cover/old.jpg");
        files.Received(1).Delete("startups/8/logo/old.jpg");
        await photoWrite.DidNotReceive().DeleteAsync(8, 3, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddPhoto_RejectsAFullGalleryAndSavesAnImage()
    {
        AllowEdit(1, isFounder: true);
        photoRead.GetByStartupIdAsync(8, Arg.Any<CancellationToken>()).Returns(
            Enumerable.Range(1, StartupLimits.MaxPhotos).Select(i => new StartupPhoto { Id = i, StartupId = 8, DisplayOrder = i }).ToList());
        Assert.Equal(StartupChange.LimitReached, await service.AddPhotoAsync(1, 8, TestImages.Png("a.png", 50, 50), CancellationToken.None));

        photoRead.GetByStartupIdAsync(8, Arg.Any<CancellationToken>()).Returns(
            [new StartupPhoto { Id = 1, StartupId = 8, IsPrimary = true, Title = "Cover", DisplayOrder = 0 }, new StartupPhoto { Id = 2, StartupId = 8, DisplayOrder = 4 }]);
        files.SaveAsync(Arg.Any<byte[]>(), "startups/8/photos", ".jpg", Arg.Any<CancellationToken>()).Returns("startups/8/photos/new.jpg");

        Assert.Equal(StartupChange.Saved, await service.AddPhotoAsync(1, 8, TestImages.Png("a.png", 50, 50), CancellationToken.None));
        await photoWrite.Received(1).AddAsync(8, "startups/8/photos/new.jpg", null, null, 5, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RemovePhoto_RefusesTheCoverAndTheLogo()
    {
        AllowEdit(1, isFounder: true);
        photoRead.GetByIdAsync(8, 1, Arg.Any<CancellationToken>()).Returns(new StartupPhoto { Id = 1, StartupId = 8, IsPrimary = true, Title = "Cover" });
        photoRead.GetByIdAsync(8, 2, Arg.Any<CancellationToken>()).Returns(new StartupPhoto { Id = 2, StartupId = 8, Title = "Logo" });
        photoRead.GetByIdAsync(8, 3, Arg.Any<CancellationToken>()).Returns(new StartupPhoto { Id = 3, StartupId = 8 });
        photoWrite.DeleteAsync(8, 3, Arg.Any<CancellationToken>()).Returns("startups/8/photos/3.jpg");

        Assert.Equal(StartupChange.NotFound, await service.RemovePhotoAsync(1, 8, 1, CancellationToken.None));
        Assert.Equal(StartupChange.NotFound, await service.RemovePhotoAsync(1, 8, 2, CancellationToken.None));
        Assert.Equal(StartupChange.Saved, await service.RemovePhotoAsync(1, 8, 3, CancellationToken.None));
        files.Received(1).Delete("startups/8/photos/3.jpg");
    }

    [Fact]
    public async Task AddVideo_AcceptsAnMp4AndRejectsOtherFilesAndAFullList()
    {
        AllowEdit(1, isFounder: true);
        videoRead.GetByStartupIdAsync(8, Arg.Any<CancellationToken>()).Returns([]);
        files.SaveAsync(Arg.Any<Stream>(), "startups/8/videos", ".mp4", Arg.Any<CancellationToken>()).Returns("startups/8/videos/a.mp4");
        byte[] mp4 = [0, 0, 0, 24, .. "ftypisom"u8.ToArray(), 0, 0, 0, 0];
        var video = new FileUpload("demo.mp4", mp4.Length, () => new MemoryStream(mp4));
        var fake = new FileUpload("demo.mp4", 4, () => new MemoryStream("text"u8.ToArray()));

        Assert.Equal(StartupChange.Saved, await service.AddVideoAsync(1, 8, video, CancellationToken.None));
        await videoWrite.Received(1).AddAsync(8, "startups/8/videos/a.mp4", null, null, 1, Arg.Any<CancellationToken>());
        Assert.Equal(StartupChange.InvalidFile, await service.AddVideoAsync(1, 8, fake, CancellationToken.None));

        videoRead.GetByStartupIdAsync(8, Arg.Any<CancellationToken>()).Returns(
            Enumerable.Range(1, StartupLimits.MaxVideos).Select(i => new StartupVideo { Id = i, StartupId = 8 }).ToList());
        Assert.Equal(StartupChange.LimitReached, await service.AddVideoAsync(1, 8, video, CancellationToken.None));
    }

    [Fact]
    public async Task GetCover_ReturnsNullWhenThereIsNoCoverFile()
    {
        photoRead.GetByStartupIdAsync(8, Arg.Any<CancellationToken>()).Returns([]);

        Assert.Null(await service.GetCoverAsync(8, CancellationToken.None));
    }

    [Fact]
    public async Task AddDocument_RejectsABadFileAndAFullList()
    {
        AllowEdit(1, isFounder: true);
        var upload = new FileUpload("notes.txt", 4, () => new MemoryStream("text"u8.ToArray()));
        Assert.Equal(StartupChange.InvalidFile, await service.AddDocumentAsync(1, 8, upload, null, CancellationToken.None));

        var pdf = new FileUpload("deck.pdf", 8, () => new MemoryStream("%PDF-1.4"u8.ToArray()));
        documentRead.GetByStartupIdAsync(8, Arg.Any<CancellationToken>()).Returns(
            Enumerable.Range(1, StartupLimits.MaxDocuments).Select(id => new StartupDocument { Id = id }).ToList());

        Assert.Equal(StartupChange.LimitReached, await service.AddDocumentAsync(1, 8, pdf, "Deck", CancellationToken.None));
    }

    [Fact]
    public async Task DeleteDocument_DeletesTheStoredFile()
    {
        AllowEdit(1, isFounder: true);
        documentWrite.DeleteAsync(8, 3, Arg.Any<CancellationToken>()).Returns("startups/8/documents/deck.pdf");

        Assert.Equal(StartupChange.Saved, await service.DeleteDocumentAsync(1, 8, 3, CancellationToken.None));
        files.Received(1).Delete("startups/8/documents/deck.pdf");
    }

    [Fact]
    public async Task GetDocument_BuildsADownloadName()
    {
        documentRead.GetByIdAsync(8, 3, Arg.Any<CancellationToken>()).Returns(new StartupDocument { Id = 3, AddressKey = "startups/8/documents/deck.pdf", Title = "Deck" });
        files.OpenRead("startups/8/documents/deck.pdf").Returns(new MemoryStream("%PDF"u8.ToArray()));

        var file = await service.GetDocumentAsync(8, 3, CancellationToken.None);

        Assert.NotNull(file);
        Assert.Equal("Deck.pdf", file.DownloadName);
        Assert.Equal("application/pdf", file.ContentType);
    }

    private void AllowEdit(int userId, bool isFounder)
    {
        startupRead.GetByIdAsync(8, Arg.Any<CancellationToken>()).Returns(new Startup { Id = 8, CreatorId = 1 });
        users.GetByIdAsync(userId, Arg.Any<CancellationToken>()).Returns(new User { Id = userId, IsActive = true });
        startupRead.IsFounderAsync(8, userId, Arg.Any<CancellationToken>()).Returns(isFounder);
    }

    private void AllowManage(int userId, int creatorId, bool isFounder, bool isAdmin)
    {
        startupRead.GetByIdAsync(8, Arg.Any<CancellationToken>()).Returns(new Startup { Id = 8, CreatorId = creatorId });
        users.GetByIdAsync(userId, Arg.Any<CancellationToken>()).Returns(new User { Id = userId, IsActive = true, IsAdmin = isAdmin });
        startupRead.IsFounderAsync(8, userId, Arg.Any<CancellationToken>()).Returns(isFounder);
    }

    private static NewStartup Blank(string name) =>
        new(name, null, null, [], null, [], []);

    private static User ActiveUser(int userId) =>
        new() { Id = userId, IsActive = true, Name = "Ada" };

    private static Startup TeamStartup() =>
        new()
        {
            Id = 8,
            Name = "Lab",
            CreatorId = 1,
            IsActive = true,
            DateCreated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            Photos = [new StartupPhoto { IsPrimary = true, AddressKey = "startups/8/cover/a.jpg" }],
            Videos = [],
            Documents = [new StartupDocument { Id = 3, Title = null, AddressKey = "startups/8/documents/deck.pdf" }],
            Links = [],
            StartupCategories =
            [
                new StartupCategory { CategoryId = 2, Category = new Category { Id = 2, Title = "Fintech", IsActive = true } }
            ],
            UserStartups =
            [
                new UserStartup { UserId = 1, Role = "CEO", User = new User { Id = 1, Name = "Ada", Surname = "Lovelace" } }
            ]
        };
}
