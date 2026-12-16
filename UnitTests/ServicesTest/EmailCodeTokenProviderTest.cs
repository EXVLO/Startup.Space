using Microsoft.AspNetCore.Identity;
using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Services.Account;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="EmailCodeTokenProvider"/>.
/// </summary>
public class EmailCodeTokenProviderTest
{
    private const string Purpose = "TwoFactor";

    private readonly UserManager<User> userManager;
    private readonly Dictionary<string, string> storedTokens = [];
    private readonly ClockStub clock = new();
    private readonly EmailCodeTokenProvider provider;
    private readonly User user = new() { Id = 4, Email = "ada@lab.dev" };

    public EmailCodeTokenProviderTest()
    {
        userManager = Substitute.For<UserManager<User>>(Substitute.For<IUserStore<User>>(), null, null, null, null, null, null, null, null);
        userManager.SetAuthenticationTokenAsync(user, Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string?>())
            .Returns(call =>
            {
                storedTokens[call.ArgAt<string>(2)] = call.ArgAt<string>(3);
                return IdentityResult.Success;
            });
        userManager.GetAuthenticationTokenAsync(user, Arg.Any<string>(), Arg.Any<string>())
            .Returns(call => storedTokens.GetValueOrDefault(call.ArgAt<string>(2)));
        userManager.RemoveAuthenticationTokenAsync(user, Arg.Any<string>(), Arg.Any<string>())
            .Returns(call =>
            {
                storedTokens.Remove(call.ArgAt<string>(2));
                return IdentityResult.Success;
            });
        provider = new EmailCodeTokenProvider(clock);
    }

    [Fact]
    public async Task Generate_MakesASixDigitCodeAndStoresOnlyItsHash()
    {
        var code = await provider.GenerateAsync(Purpose, userManager, user);

        Assert.Matches("^[0-9]{6}$", code);
        Assert.DoesNotContain(code, Assert.Single(storedTokens).Value);
    }

    [Fact]
    public async Task Validate_AcceptsTheCodeOnlyOnce()
    {
        var code = await provider.GenerateAsync(Purpose, userManager, user);

        Assert.True(await provider.ValidateAsync(Purpose, code, userManager, user));
        Assert.False(await provider.ValidateAsync(Purpose, code, userManager, user));
    }

    [Fact]
    public async Task Validate_KeepsTheCodeAfterAWrongGuess()
    {
        var code = await provider.GenerateAsync(Purpose, userManager, user);
        var wrong = code == "000000" ? "111111" : "000000";

        Assert.False(await provider.ValidateAsync(Purpose, wrong, userManager, user));
        Assert.True(await provider.ValidateAsync(Purpose, code, userManager, user));
    }

    [Fact]
    public async Task Validate_RejectsTheCodeAfterFiveMinutes()
    {
        var code = await provider.GenerateAsync(Purpose, userManager, user);
        clock.Now += EmailCodeTokenProvider.CodeLifetime + TimeSpan.FromSeconds(1);

        Assert.False(await provider.ValidateAsync(Purpose, code, userManager, user));
    }

    [Fact]
    public async Task Validate_RejectsAnOlderCodeOnceANewOneIsSent()
    {
        var first = await provider.GenerateAsync(Purpose, userManager, user);
        string second;
        do
        {
            second = await provider.GenerateAsync(Purpose, userManager, user);
        }
        while (second == first);

        Assert.False(await provider.ValidateAsync(Purpose, first, userManager, user));
        Assert.True(await provider.ValidateAsync(Purpose, second, userManager, user));
    }

    [Fact]
    public async Task Validate_RejectsACodeMadeForAnotherPurpose()
    {
        var code = await provider.GenerateAsync("Other", userManager, user);

        Assert.False(await provider.ValidateAsync(Purpose, code, userManager, user));
    }

    [Fact]
    public async Task CanGenerate_OnlyForAConfirmedEmail()
    {
        userManager.IsEmailConfirmedAsync(user).Returns(false);

        Assert.False(await provider.CanGenerateTwoFactorTokenAsync(userManager, user));
    }

    private sealed class ClockStub : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => Now;
    }
}
