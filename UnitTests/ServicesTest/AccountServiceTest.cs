using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Account;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="AccountService"/>.
/// </summary>
public class AccountServiceTest
{
    private readonly UserManager<User> userManager;
    private readonly SignInManager<User> signInManager;
    private readonly IUserWriteRepository users = Substitute.For<IUserWriteRepository>();
    private readonly AccountService service;

    public AccountServiceTest()
    {
        var store = Substitute.For<IUserStore<User>>();
        userManager = Substitute.For<UserManager<User>>(store, null, null, null, null, null, null, null, null);
        signInManager = Substitute.For<SignInManager<User>>(
            userManager,
            Substitute.For<IHttpContextAccessor>(),
            Substitute.For<IUserClaimsPrincipalFactory<User>>(),
            Options.Create(new IdentityOptions()),
            Substitute.For<ILogger<SignInManager<User>>>(),
            Substitute.For<IAuthenticationSchemeProvider>(),
            Substitute.For<IUserConfirmation<User>>());
        service = new AccountService(userManager, signInManager, users);
    }

    [Fact]
    public async Task Register_RejectsABlankNameEmailOrPassword()
    {
        var result = await service.RegisterAsync("  ", null, "ada@lab.dev", "Secret1!", CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains("required", result.Errors[0]);
        await userManager.DidNotReceiveWithAnyArgs().CreateAsync(null!, null!);
    }

    [Fact]
    public async Task Register_CreatesTheAccountAndSignsIn()
    {
        userManager.CreateAsync(Arg.Any<User>(), "Secret1!").Returns(IdentityResult.Success);

        var result = await service.RegisterAsync(" Ada ", "  ", " ada@lab.dev ", "Secret1!", CancellationToken.None);

        Assert.True(result.Succeeded);
        await userManager.Received(1).CreateAsync(
            Arg.Is<User>(u => u.Name == "Ada" && u.Surname == null && u.Email == "ada@lab.dev" && u.UserName == "ada@lab.dev"),
            "Secret1!");
        await signInManager.Received(1).SignInAsync(Arg.Any<User>(), false);
    }

    [Fact]
    public async Task Register_ReturnsTheIdentityErrors()
    {
        userManager.CreateAsync(Arg.Any<User>(), "short").Returns(IdentityResult.Failed(new IdentityError { Description = "Password too short." }));

        var result = await service.RegisterAsync("Ada", "Lovelace", "ada@lab.dev", "short", CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Equal("Password too short.", Assert.Single(result.Errors));
        await signInManager.DidNotReceiveWithAnyArgs().SignInAsync(null!, false);
    }

    [Fact]
    public async Task Login_RejectsAWrongPassword()
    {
        userManager.FindByEmailAsync("ada@lab.dev").Returns(new User { Email = "ada@lab.dev", IsActive = true });
        userManager.CheckPasswordAsync(Arg.Any<User>(), "nope").Returns(false);

        var result = await service.LoginAsync(" ada@lab.dev ", "nope", CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.False(result.CanActivate);
        await signInManager.DidNotReceive().PasswordSignInAsync(Arg.Any<User>(), Arg.Any<string>(), false, false);
    }

    [Fact]
    public async Task Login_OffersActivationWhenTheAccountIsDeactivated()
    {
        userManager.FindByEmailAsync("ada@lab.dev").Returns(new User { Email = "ada@lab.dev", IsActive = false });
        userManager.CheckPasswordAsync(Arg.Any<User>(), "Secret1!").Returns(true);

        var result = await service.LoginAsync("ada@lab.dev", "Secret1!", CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.True(result.CanActivate);
        Assert.Contains("deactivated", result.Errors[0]);
    }

    [Fact]
    public async Task Login_SignsInWhenThePasswordMatches()
    {
        userManager.FindByEmailAsync("ada@lab.dev").Returns(new User { Email = "ada@lab.dev", IsActive = true });
        userManager.CheckPasswordAsync(Arg.Any<User>(), "Secret1!").Returns(true);
        signInManager.PasswordSignInAsync(Arg.Any<User>(), "Secret1!", false, false).Returns(SignInResult.Success);

        var result = await service.LoginAsync("ada@lab.dev", "Secret1!", CancellationToken.None);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task Activate_TurnsTheAccountBackOnAndSignsIn()
    {
        var user = new User { Id = 4, Email = "ada@lab.dev", IsActive = false };
        userManager.FindByEmailAsync("ada@lab.dev").Returns(user);
        userManager.CheckPasswordAsync(user, "Secret1!").Returns(true);
        users.ActivateAsync(4, Arg.Any<CancellationToken>()).Returns(true);
        signInManager.PasswordSignInAsync(user, "Secret1!", false, false).Returns(SignInResult.Success);

        var result = await service.ActivateAsync(" ada@lab.dev ", "Secret1!", CancellationToken.None);

        Assert.True(result.Succeeded);
        await users.Received(1).ActivateAsync(4, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Activate_FailsWhenThePasswordIsWrong()
    {
        userManager.FindByEmailAsync("ada@lab.dev").Returns(new User { IsActive = false });
        userManager.CheckPasswordAsync(Arg.Any<User>(), "nope").Returns(false);

        var result = await service.ActivateAsync("ada@lab.dev", "nope", CancellationToken.None);

        Assert.False(result.Succeeded);
        await users.DidNotReceiveWithAnyArgs().ActivateAsync(0, CancellationToken.None);
    }

    [Fact]
    public async Task Logout_SignsOut()
    {
        await service.LogoutAsync(CancellationToken.None);

        await signInManager.Received(1).SignOutAsync();
    }

    [Fact]
    public async Task Register_StopsWhenTheRequestIsCancelled()
    {
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.RegisterAsync("Ada", null, "ada@lab.dev", "Secret1!", cancelled.Token));
    }
}
