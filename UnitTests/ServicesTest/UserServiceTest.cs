using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Repositories.UserContacts.Interfaces;
using StartupLab.Repositories.UserPhotos.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.FileStorage;
using StartupLab.Services.FileStorage.Interfaces;
using StartupLab.Services.Users;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="UserService"/>.
/// </summary>
public class UserServiceTest
{
    private readonly IUserReadRepository userRead = Substitute.For<IUserReadRepository>();
    private readonly IUserWriteRepository userWrite = Substitute.For<IUserWriteRepository>();
    private readonly IUserPhotoWriteRepository photos = Substitute.For<IUserPhotoWriteRepository>();
    private readonly IUserContactWriteRepository contacts = Substitute.For<IUserContactWriteRepository>();
    private readonly IFileStorageService files = Substitute.For<IFileStorageService>();
    private readonly UserService service;

    public UserServiceTest()
    {
        service = new UserService(userRead, userWrite, photos, contacts, files);
    }

    [Fact]
    public async Task GetProfile_ReturnsTheRepositoryRow()
    {
        var user = new User { Id = 1, Name = "Ada" };
        userRead.GetProfileAsync(1, Arg.Any<CancellationToken>()).Returns(user);

        Assert.Same(user, await service.GetProfileAsync(1, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateProfile_RejectsABlankNameAndClearsABlankSurname()
    {
        Assert.False(await service.UpdateProfileAsync(1, "   ", null, null, CancellationToken.None));
        await userWrite.DidNotReceiveWithAnyArgs().UpdateProfileAsync(0, null!, null, null, CancellationToken.None);

        userWrite.UpdateProfileAsync(1, "Ada", null, null, Arg.Any<CancellationToken>()).Returns(true);

        Assert.True(await service.UpdateProfileAsync(1, " Ada ", "  ", "  ", CancellationToken.None));
    }

    [Fact]
    public async Task UploadPhoto_FailsForAFileThatIsNotAnImageOrAMissingUser()
    {
        userRead.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new User { Id = 1 });
        userRead.GetByIdAsync(2, Arg.Any<CancellationToken>()).Returns((User?)null);
        var text = new FileUpload("notes.txt", 4, () => new MemoryStream("text"u8.ToArray()));

        Assert.False((await service.UploadPhotoAsync(1, text, null, null, CancellationToken.None)).Saved);
        Assert.False((await service.UploadPhotoAsync(2, TestImages.Png("me.png", 300, 200), null, null, CancellationToken.None)).Saved);
        await photos.DidNotReceiveWithAnyArgs().SetByUserIdAsync(0, null!, null!, CancellationToken.None);
    }

    [Fact]
    public async Task UploadPhoto_SavesTheRoundAndCardPicturesAndDeletesThePreviousFiles()
    {
        userRead.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new User { Id = 1 });
        var saved = new List<byte[]>();
        files.SaveAsync(Arg.Do<byte[]>(saved.Add), "users/1/photo", ".jpg", Arg.Any<CancellationToken>()).Returns("users/1/photo/round.jpg", "users/1/photo/card.jpg");
        photos.SetByUserIdAsync(1, "users/1/photo/round.jpg", "users/1/photo/card.jpg", Arg.Any<CancellationToken>()).Returns(["users/1/photo/old.jpg", "users/1/photo/old-card.jpg"]);

        var change = await service.UploadPhotoAsync(1, TestImages.Png("me.png", 600, 300), new ImageCrop(0.25, 0, 0.5), new ImageCrop(0, 0, 0.6), CancellationToken.None);

        Assert.True(change.Saved);
        files.Received(1).Delete("users/1/photo/old.jpg");
        files.Received(1).Delete("users/1/photo/old-card.jpg");
        Assert.Equal(2, saved.Count);
        Assert.Equal((PhotoImage.SquareSize, PhotoImage.SquareSize), TestImages.Size(saved[0]));
        Assert.Equal((PhotoImage.CardWidth, PhotoImage.CardHeight), TestImages.Size(saved[1]));
    }

    [Fact]
    public async Task DeletePhoto_DeletesBothFiles()
    {
        photos.DeleteByUserIdAsync(1, Arg.Any<CancellationToken>()).Returns(["users/1.jpg", "users/1-card.jpg"]);
        photos.DeleteByUserIdAsync(2, Arg.Any<CancellationToken>()).Returns([]);

        Assert.True(await service.DeletePhotoAsync(1, CancellationToken.None));
        Assert.False(await service.DeletePhotoAsync(2, CancellationToken.None));
        files.Received(1).Delete("users/1.jpg");
        files.Received(1).Delete("users/1-card.jpg");
    }

    [Fact]
    public async Task AddContact_RejectsABlankValueOrAMissingUser()
    {
        userRead.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns((User?)null);

        Assert.Null(await service.AddContactAsync(1, "  ", CancellationToken.None));
        Assert.Null(await service.AddContactAsync(1, "ada@lab.dev", CancellationToken.None));
        await contacts.DidNotReceiveWithAnyArgs().AddAsync(0, null!, CancellationToken.None);
    }

    [Fact]
    public async Task AddContact_TrimsTheValue()
    {
        userRead.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new User { Id = 1 });
        var contact = new UserContact { Id = 6, ContactInfo = "ada@lab.dev" };
        contacts.AddAsync(1, "ada@lab.dev", Arg.Any<CancellationToken>()).Returns(contact);

        Assert.Same(contact, await service.AddContactAsync(1, " ada@lab.dev ", CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAndDeleteContact_PassThrough()
    {
        contacts.UpdateAsync(1, 6, "ada@lab.dev", Arg.Any<CancellationToken>()).Returns(true);
        contacts.DeleteAsync(1, 6, Arg.Any<CancellationToken>()).Returns(true);

        Assert.False(await service.UpdateContactAsync(1, 6, "  ", CancellationToken.None));
        Assert.True(await service.UpdateContactAsync(1, 6, " ada@lab.dev ", CancellationToken.None));
        Assert.True(await service.DeleteContactAsync(1, 6, CancellationToken.None));
    }

    [Fact]
    public async Task AddExperience_ReturnsNullWhenTheUserIsMissingAndClearsBlankText()
    {
        userRead.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns((User?)null);
        userRead.GetByIdAsync(2, Arg.Any<CancellationToken>()).Returns(new User { Id = 2 });
        var experience = new UserExperience { Id = 3 };
        userWrite.AddExperienceAsync(2, null, "Notes", Arg.Any<CancellationToken>()).Returns(experience);

        Assert.Null(await service.AddExperienceAsync(1, "Job", null, CancellationToken.None));
        Assert.Same(experience, await service.AddExperienceAsync(2, "  ", " Notes ", CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAndDeleteExperience_PassThrough()
    {
        userWrite.UpdateExperienceAsync(1, 3, "Job", null, Arg.Any<CancellationToken>()).Returns(true);
        userWrite.DeleteExperienceAsync(1, 3, Arg.Any<CancellationToken>()).Returns(false);

        Assert.True(await service.UpdateExperienceAsync(1, 3, " Job ", "  ", CancellationToken.None));
        Assert.False(await service.DeleteExperienceAsync(1, 3, CancellationToken.None));
    }

    [Fact]
    public async Task ActivateDeactivateAndDelete_PassThrough()
    {
        userWrite.ActivateAsync(1, Arg.Any<CancellationToken>()).Returns(true);
        userWrite.DeactivateAsync(1, Arg.Any<CancellationToken>()).Returns(false);
        userWrite.DeleteAsync(1, Arg.Any<CancellationToken>()).Returns(["users/1.jpg"]);

        Assert.True(await service.ActivateAsync(1, CancellationToken.None));
        Assert.False(await service.DeactivateAsync(1, CancellationToken.None));
        Assert.Equal(["users/1.jpg"], await service.DeleteAsync(1, CancellationToken.None));
    }
}
