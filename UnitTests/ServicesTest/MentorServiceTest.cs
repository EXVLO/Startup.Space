using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Mentors;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="MentorService"/>.
/// </summary>
public class MentorServiceTest
{
    private readonly IUserReadRepository users = Substitute.For<IUserReadRepository>();
    private readonly MentorService service;

    public MentorServiceTest()
    {
        service = new MentorService(users);
    }

    [Fact]
    public async Task GetAboutUs_ShowsThreeMentorsAndKnowsWhenThereAreMore()
    {
        users.GetMentorsAsync(4, Arg.Any<CancellationToken>()).Returns(Mentors(4));

        var page = await service.GetAboutUsAsync(CancellationToken.None);

        Assert.Equal(3, page.Mentors.Count);
        Assert.True(page.HasMoreMentors);
        Assert.Equal("Mentor 1", page.Mentors[0].Name);
        Assert.Equal("mentors/1.jpg", page.Mentors[0].PhotoAddressKey);
    }

    [Fact]
    public async Task GetAboutUs_HasNoMoreLinkWhenThereAreThreeOrFewer()
    {
        users.GetMentorsAsync(4, Arg.Any<CancellationToken>()).Returns(Mentors(2));

        var page = await service.GetAboutUsAsync(CancellationToken.None);

        Assert.Equal(2, page.Mentors.Count);
        Assert.False(page.HasMoreMentors);
    }

    [Fact]
    public async Task GetMentors_MapsEveryReturnedMentor()
    {
        users.GetMentorsAsync(100, Arg.Any<CancellationToken>()).Returns(Mentors(2));

        var mentors = await service.GetMentorsAsync(CancellationToken.None);

        Assert.Equal([1, 2], mentors.Select(m => m.UserId));
        Assert.Equal("One", mentors[0].Surname);
    }

    private static List<User> Mentors(int count) =>
        Enumerable.Range(1, count)
            .Select(id => new User
            {
                Id = id,
                Name = $"Mentor {id}",
                Surname = "One",
                Description = "Helps founders",
                Photo = new UserPhoto { AddressKey = $"mentors/{id}.jpg" }
            })
            .ToList();
}
