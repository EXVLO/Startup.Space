using Microsoft.Extensions.Options;
using NSubstitute;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Admin;
using StartupLab.Services.Community;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="HeroService"/>.
/// </summary>
public class HeroServiceTest
{
    private readonly IStartupWriteRepository startups = Substitute.For<IStartupWriteRepository>();
    private readonly IUserWriteRepository users = Substitute.For<IUserWriteRepository>();
    private readonly HeroService service;

    public HeroServiceTest()
    {
        service = new HeroService(
            Substitute.For<IStartupReadRepository>(),
            startups,
            Substitute.For<IUserReadRepository>(),
            users,
            Options.Create(new AdminOptions()));
    }

    [Fact]
    public async Task SetStartups_RejectsMoreThanFive()
    {
        var saved = await service.SetStartupsAsync([1, 2, 3, 4, 5, 6], CancellationToken.None);

        Assert.False(saved);
        await startups.DidNotReceiveWithAnyArgs().SetHighlightedAsync(null!, CancellationToken.None);
    }

    [Fact]
    public async Task SetFounders_SavesFiveDistinctPeople()
    {
        var saved = await service.SetFoundersAsync([1, 1, 2, 3, 4, 5], CancellationToken.None);

        Assert.True(saved);
        await users.Received(1).SetHighlightedAsync(
            Arg.Is<IReadOnlyCollection<int>>(ids => ids.Count == 5 && ids.Distinct().Count() == 5),
            Arg.Any<CancellationToken>());
    }
}
