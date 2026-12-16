using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;
using StartupLab.Models.Entities;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Account;
using StartupLab.Services.Email;
using StartupLab.Services.Email.Interfaces;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="AccountService"/>.
/// </summary>
public class AccountServiceTest
{
    // "tok" in the Base64Url form used in email links.
    private const string EncodedToken = "dG9r";

    private readonly UserManager<User> userManager;
    private readonly SignInManager<User> signInManager;
    private readonly IUserWriteRepository users = Substitute.For<IUserWriteRepository>();
    private readonly IEmailQueue emails = Substitute.For<IEmailQueue>();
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
        emails.Enqueue(Arg.Any<EmailMessage>()).Returns(true);
        service = new AccountService(
            userManager,
            signInManager,
            users,
            emails,
            Options.Create(new EmailOptions { LinkBaseUrl = "https://startup.test/" }),
            new MemoryCache(new MemoryCacheOptions()));
    }

    private static User Ada(bool isActive = true, bool emailConfirmed = true) => new()
    {
        Id = 4,
        Name = "Ada",
        Email = "ada@lab.dev",
        IsActive = isActive,
        EmailConfirmed = emailConfirmed,
        TwoFactorEnabled = true
    };

    [Fact]
    public async Task Register_RejectsABlankNameEmailOrPassword()
    {
        var result = await service.RegisterAsync("  ", null, "ada@lab.dev", "Secret1!", CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains("required", result.Errors[0]);
        await userManager.DidNotReceiveWithAnyArgs().CreateAsync(null!, null!);
    }

    [Fact]
    public async Task Register_CreatesTheAccountAndEmailsAConfirmationLinkWithoutSigningIn()
    {
        userManager.CreateAsync(Arg.Any<User>(), "Secret1!").Returns(IdentityResult.Success);
        userManager.GenerateEmailConfirmationTokenAsync(Arg.Any<User>()).Returns("tok");

        var result = await service.RegisterAsync(" Ada ", "  ", " ada@lab.dev ", "Secret1!", CancellationToken.None);

        Assert.True(result.Succeeded);
        await userManager.Received(1).CreateAsync(
            Arg.Is<User>(u => u.Name == "Ada" && u.Surname == null && u.Email == "ada@lab.dev" && u.UserName == "ada@lab.dev" && u.TwoFactorEnabled),
            "Secret1!");
        emails.Received(1).Enqueue(Arg.Is<EmailMessage>(m =>
            m.To == "ada@lab.dev" && m.TextBody.Contains($"https://startup.test/ConfirmEmail?userId=0&token={EncodedToken}")));
        await signInManager.DidNotReceiveWithAnyArgs().SignInAsync(null!, false);
    }

    [Fact]
    public async Task Register_ReturnsTheIdentityErrors()
    {
        userManager.CreateAsync(Arg.Any<User>(), "short").Returns(IdentityResult.Failed(new IdentityError { Description = "Password too short." }));

        var result = await service.RegisterAsync("Ada", "Lovelace", "ada@lab.dev", "short", CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Equal("Password too short.", Assert.Single(result.Errors));
        emails.DidNotReceiveWithAnyArgs().Enqueue(null!);
    }

    [Fact]
    public async Task Login_RejectsAWrongPassword()
    {
        userManager.FindByEmailAsync("ada@lab.dev").Returns(Ada());
        userManager.CheckPasswordAsync(Arg.Any<User>(), "nope").Returns(false);

        var result = await service.LoginAsync(" ada@lab.dev ", "nope", CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.False(result.CanActivate);
        await signInManager.DidNotReceiveWithAnyArgs().PasswordSignInAsync((User)null!, null!, false, false);
    }

    [Fact]
    public async Task Login_OffersActivationWhenTheAccountIsDeactivated()
    {
        userManager.FindByEmailAsync("ada@lab.dev").Returns(Ada(isActive: false));
        userManager.CheckPasswordAsync(Arg.Any<User>(), "Secret1!").Returns(true);

        var result = await service.LoginAsync("ada@lab.dev", "Secret1!", CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.True(result.CanActivate);
        Assert.Contains("deactivated", result.Errors[0]);
    }

    [Fact]
    public async Task Login_EmailsACodeWhenThePasswordMatches()
    {
        var user = Ada();
        userManager.FindByEmailAsync("ada@lab.dev").Returns(user);
        userManager.CheckPasswordAsync(user, "Secret1!").Returns(true);
        signInManager.PasswordSignInAsync(user, "Secret1!", false, false).Returns(SignInResult.TwoFactorRequired);
        userManager.GenerateTwoFactorTokenAsync(user, EmailCodeTokenProvider.ProviderName).Returns("123456");

        var result = await service.LoginAsync("ada@lab.dev", "Secret1!", CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.True(result.RequiresTwoFactor);
        emails.Received(1).Enqueue(Arg.Is<EmailMessage>(m => m.To == "ada@lab.dev" && m.Subject.Contains("123456")));
    }

    [Fact]
    public async Task Login_SignsInWithoutACodeOnARememberedDevice()
    {
        var user = Ada();
        userManager.FindByEmailAsync("ada@lab.dev").Returns(user);
        userManager.CheckPasswordAsync(user, "Secret1!").Returns(true);
        signInManager.PasswordSignInAsync(user, "Secret1!", false, false).Returns(SignInResult.Success);

        var result = await service.LoginAsync("ada@lab.dev", "Secret1!", CancellationToken.None);

        Assert.True(result.Succeeded);
        emails.DidNotReceiveWithAnyArgs().Enqueue(null!);
    }

    [Fact]
    public async Task Login_AsksToConfirmTheEmailFirst()
    {
        var user = Ada(emailConfirmed: false);
        userManager.FindByEmailAsync("ada@lab.dev").Returns(user);
        userManager.CheckPasswordAsync(user, "Secret1!").Returns(true);
        signInManager.PasswordSignInAsync(user, "Secret1!", false, false).Returns(SignInResult.NotAllowed);

        var result = await service.LoginAsync("ada@lab.dev", "Secret1!", CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.True(result.RequiresEmailConfirmation);
    }

    [Fact]
    public async Task Login_TurnsOnTwoFactorForAnOlderAccount()
    {
        var user = Ada();
        user.TwoFactorEnabled = false;
        userManager.FindByEmailAsync("ada@lab.dev").Returns(user);
        userManager.CheckPasswordAsync(user, "Secret1!").Returns(true);
        signInManager.PasswordSignInAsync(user, "Secret1!", false, false).Returns(SignInResult.TwoFactorRequired);

        await service.LoginAsync("ada@lab.dev", "Secret1!", CancellationToken.None);

        await userManager.Received(1).SetTwoFactorEnabledAsync(user, true);
    }

    [Fact]
    public async Task Activate_TurnsTheAccountBackOnAndLogsIn()
    {
        var user = Ada(isActive: false);
        userManager.FindByEmailAsync("ada@lab.dev").Returns(user);
        userManager.CheckPasswordAsync(user, "Secret1!").Returns(true);
        users.ActivateAsync(4, Arg.Any<CancellationToken>()).Returns(true);
        signInManager.PasswordSignInAsync(user, "Secret1!", false, false).Returns(SignInResult.TwoFactorRequired);

        var result = await service.ActivateAsync(" ada@lab.dev ", "Secret1!", CancellationToken.None);

        Assert.True(result.RequiresTwoFactor);
        await users.Received(1).ActivateAsync(4, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Activate_FailsWhenThePasswordIsWrong()
    {
        userManager.FindByEmailAsync("ada@lab.dev").Returns(Ada(isActive: false));
        userManager.CheckPasswordAsync(Arg.Any<User>(), "nope").Returns(false);

        var result = await service.ActivateAsync("ada@lab.dev", "nope", CancellationToken.None);

        Assert.False(result.Succeeded);
        await users.DidNotReceiveWithAnyArgs().ActivateAsync(0, CancellationToken.None);
    }

    [Fact]
    public async Task VerifyLoginCode_FailsWhenTheLoginTimedOut()
    {
        signInManager.GetTwoFactorAuthenticationUserAsync().Returns((User?)null);

        var result = await service.VerifyLoginCodeAsync("123456", false, CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains("timed out", result.Errors[0]);
    }

    [Fact]
    public async Task VerifyLoginCode_SignsInWithTheRightCode()
    {
        signInManager.GetTwoFactorAuthenticationUserAsync().Returns(Ada());
        signInManager.TwoFactorSignInAsync(EmailCodeTokenProvider.ProviderName, "123456", false, true).Returns(SignInResult.Success);

        var result = await service.VerifyLoginCodeAsync(" 123 456 ", rememberDevice: true, CancellationToken.None);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task VerifyLoginCode_RejectsAWrongCode()
    {
        signInManager.GetTwoFactorAuthenticationUserAsync().Returns(Ada());
        signInManager.TwoFactorSignInAsync(EmailCodeTokenProvider.ProviderName, "000000", false, false).Returns(SignInResult.Failed);

        var result = await service.VerifyLoginCodeAsync("000000", false, CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains("wrong or expired", result.Errors[0]);
    }

    [Fact]
    public async Task ResendLoginCode_SendsAtMostOneCodeAMinute()
    {
        var user = Ada();
        signInManager.GetTwoFactorAuthenticationUserAsync().Returns(user);
        userManager.GenerateTwoFactorTokenAsync(user, EmailCodeTokenProvider.ProviderName).Returns("123456");

        var first = await service.ResendLoginCodeAsync(CancellationToken.None);
        var second = await service.ResendLoginCodeAsync(CancellationToken.None);

        Assert.True(first.Succeeded);
        Assert.False(second.Succeeded);
        emails.Received(1).Enqueue(Arg.Any<EmailMessage>());
    }

    [Fact]
    public async Task ConfirmEmail_ConfirmsWithAValidLink()
    {
        var user = Ada(emailConfirmed: false);
        userManager.FindByIdAsync("4").Returns(user);
        userManager.ConfirmEmailAsync(user, "tok").Returns(IdentityResult.Success);

        Assert.True(await service.ConfirmEmailAsync(4, EncodedToken, CancellationToken.None));
    }

    [Fact]
    public async Task ConfirmEmail_RejectsAGarbledToken()
    {
        userManager.FindByIdAsync("4").Returns(Ada(emailConfirmed: false));

        Assert.False(await service.ConfirmEmailAsync(4, "%%%", CancellationToken.None));
        await userManager.DidNotReceiveWithAnyArgs().ConfirmEmailAsync(null!, null!);
    }

    [Fact]
    public async Task SendPasswordReset_DoesNothingForAnUnknownEmail()
    {
        userManager.FindByEmailAsync("nobody@lab.dev").Returns((User?)null);

        await service.SendPasswordResetAsync("nobody@lab.dev", CancellationToken.None);

        emails.DidNotReceiveWithAnyArgs().Enqueue(null!);
    }

    [Fact]
    public async Task SendPasswordReset_DoesNothingForADeactivatedAccount()
    {
        userManager.FindByEmailAsync("ada@lab.dev").Returns(Ada(isActive: false));

        await service.SendPasswordResetAsync("ada@lab.dev", CancellationToken.None);

        emails.DidNotReceiveWithAnyArgs().Enqueue(null!);
        await userManager.DidNotReceiveWithAnyArgs().GeneratePasswordResetTokenAsync(null!);
    }

    [Fact]
    public async Task SendPasswordReset_EmailsOneLinkAMinute()
    {
        var user = Ada();
        userManager.FindByEmailAsync("ada@lab.dev").Returns(user);
        userManager.GeneratePasswordResetTokenAsync(user).Returns("tok");

        await service.SendPasswordResetAsync(" ada@lab.dev ", CancellationToken.None);
        await service.SendPasswordResetAsync("ada@lab.dev", CancellationToken.None);

        emails.Received(1).Enqueue(Arg.Is<EmailMessage>(m =>
            m.To == "ada@lab.dev" && m.TextBody.Contains($"https://startup.test/ResetPassword?userId=4&token={EncodedToken}")));
    }

    [Fact]
    public async Task ResetPassword_RefusesADeactivatedAccount()
    {
        userManager.FindByIdAsync("4").Returns(Ada(isActive: false));

        var result = await service.ResetPasswordAsync(4, EncodedToken, "NewSecret1!", CancellationToken.None);

        Assert.False(result.Succeeded);
        await userManager.DidNotReceiveWithAnyArgs().ResetPasswordAsync(null!, null!, null!);
    }

    [Fact]
    public async Task ResetPassword_ExplainsAnExpiredLink()
    {
        var user = Ada();
        userManager.FindByIdAsync("4").Returns(user);
        userManager.ResetPasswordAsync(user, "tok", "NewSecret1!")
            .Returns(IdentityResult.Failed(new IdentityErrorDescriber().InvalidToken()));

        var result = await service.ResetPasswordAsync(4, EncodedToken, "NewSecret1!", CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains("expired", result.Errors[0]);
        emails.DidNotReceiveWithAnyArgs().Enqueue(null!);
    }

    [Fact]
    public async Task ResetPassword_SetsThePasswordAndSendsANotice()
    {
        var user = Ada();
        userManager.FindByIdAsync("4").Returns(user);
        userManager.ResetPasswordAsync(user, "tok", "NewSecret1!").Returns(IdentityResult.Success);

        var result = await service.ResetPasswordAsync(4, EncodedToken, "NewSecret1!", CancellationToken.None);

        Assert.True(result.Succeeded);
        emails.Received(1).Enqueue(Arg.Is<EmailMessage>(m => m.To == "ada@lab.dev" && m.Subject.Contains("password was changed")));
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

    private void GoogleSends(string email = "ada@lab.dev", string verified = "True", string? givenName = "Ada", string? familyName = "Lovelace")
    {
        var claims = new List<Claim> { new(ClaimTypes.Email, email), new(AccountService.GoogleEmailVerifiedClaim, verified) };
        if (givenName is not null)
        {
            claims.Add(new Claim(ClaimTypes.GivenName, givenName));
        }

        if (familyName is not null)
        {
            claims.Add(new Claim(ClaimTypes.Surname, familyName));
        }

        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "Google"));
        signInManager.GetExternalLoginInfoAsync().Returns(new ExternalLoginInfo(principal, "Google", "g-1", "Google"));
    }

    [Fact]
    public void GoogleEmailVerifiedClaim_IsReadFromGooglesTrueValue()
    {
        var actions = new Microsoft.AspNetCore.Authentication.OAuth.Claims.ClaimActionCollection();
        actions.MapJsonKey(AccountService.GoogleEmailVerifiedClaim, "email_verified");
        var identity = new ClaimsIdentity();
        using var json = JsonDocument.Parse("{\"email_verified\": true}");

        foreach (var action in actions)
        {
            action.Run(json.RootElement, identity, "Google");
        }

        Assert.Equal("true", identity.FindFirst(AccountService.GoogleEmailVerifiedClaim)!.Value, ignoreCase: true);
    }

    [Fact]
    public async Task Google_FailsWhenGoogleSentNothing()
    {
        signInManager.GetExternalLoginInfoAsync().Returns((ExternalLoginInfo?)null);

        var result = await service.SignInWithGoogleAsync(createAccount: false, CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains("didn't finish", result.Errors[0]);
    }

    [Fact]
    public async Task Google_SignsInALinkedUserWithoutACode()
    {
        GoogleSends();
        userManager.FindByLoginAsync("Google", "g-1").Returns(Ada());
        signInManager.ExternalLoginSignInAsync("Google", "g-1", false, true).Returns(SignInResult.Success);

        var result = await service.SignInWithGoogleAsync(createAccount: false, CancellationToken.None);

        Assert.True(result.Succeeded);
        emails.DidNotReceiveWithAnyArgs().Enqueue(null!);
    }

    [Fact]
    public async Task Google_AdminsStillGetACode()
    {
        GoogleSends();
        var admin = Ada();
        admin.IsAdmin = true;
        userManager.FindByLoginAsync("Google", "g-1").Returns(admin);
        signInManager.ExternalLoginSignInAsync("Google", "g-1", false, false).Returns(SignInResult.TwoFactorRequired);
        userManager.GenerateTwoFactorTokenAsync(admin, EmailCodeTokenProvider.ProviderName).Returns("654321");

        var result = await service.SignInWithGoogleAsync(createAccount: false, CancellationToken.None);

        Assert.True(result.RequiresTwoFactor);
        emails.Received(1).Enqueue(Arg.Is<EmailMessage>(m => m.Subject.Contains("654321")));
    }

    [Fact]
    public async Task Google_RefusesADeactivatedAccount()
    {
        GoogleSends();
        userManager.FindByLoginAsync("Google", "g-1").Returns(Ada(isActive: false));

        var result = await service.SignInWithGoogleAsync(createAccount: false, CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains("deactivated", result.Errors[0]);
        await signInManager.DidNotReceiveWithAnyArgs().ExternalLoginSignInAsync(null!, null!, false, false);
    }

    [Fact]
    public async Task Google_RefusesAnEmailGoogleDidNotCheck()
    {
        GoogleSends(verified: "False");

        var result = await service.SignInWithGoogleAsync(createAccount: false, CancellationToken.None);

        Assert.False(result.Succeeded);
        await userManager.DidNotReceiveWithAnyArgs().FindByEmailAsync(null!);
        await userManager.DidNotReceiveWithAnyArgs().CreateAsync(null!);
    }

    [Fact]
    public async Task Google_CreatesAConfirmedAccountForANewEmail()
    {
        GoogleSends();
        userManager.CreateAsync(Arg.Any<User>()).Returns(IdentityResult.Success);
        userManager.AddLoginAsync(Arg.Any<User>(), Arg.Any<UserLoginInfo>()).Returns(IdentityResult.Success);
        signInManager.ExternalLoginSignInAsync("Google", "g-1", false, true).Returns(SignInResult.Success);

        var result = await service.SignInWithGoogleAsync(createAccount: true, CancellationToken.None);

        Assert.True(result.Succeeded);
        await userManager.Received(1).CreateAsync(Arg.Is<User>(u =>
            u.Email == "ada@lab.dev" && u.UserName == "ada@lab.dev" && u.EmailConfirmed && u.TwoFactorEnabled && u.Name == "Ada" && u.Surname == "Lovelace"));
        await userManager.Received(1).AddLoginAsync(Arg.Any<User>(), Arg.Is<UserLoginInfo>(l => l.LoginProvider == "Google" && l.ProviderKey == "g-1"));
        emails.DidNotReceiveWithAnyArgs().Enqueue(null!);
    }

    [Fact]
    public async Task Google_UsesTheEmailNameWhenGoogleSendsNoName()
    {
        GoogleSends(givenName: null, familyName: null);
        userManager.CreateAsync(Arg.Any<User>()).Returns(IdentityResult.Success);
        userManager.AddLoginAsync(Arg.Any<User>(), Arg.Any<UserLoginInfo>()).Returns(IdentityResult.Success);
        signInManager.ExternalLoginSignInAsync("Google", "g-1", false, true).Returns(SignInResult.Success);

        await service.SignInWithGoogleAsync(createAccount: true, CancellationToken.None);

        await userManager.Received(1).CreateAsync(Arg.Is<User>(u => u.Name == "ada" && u.Surname == null));
    }

    [Fact]
    public async Task Google_AsksBeforeCreatingAnAccountFromTheLoginPage()
    {
        GoogleSends();

        var result = await service.SignInWithGoogleAsync(createAccount: false, CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.True(result.RequiresGoogleRegistration);
        await userManager.DidNotReceiveWithAnyArgs().CreateAsync(null!);
        await signInManager.DidNotReceiveWithAnyArgs().ExternalLoginSignInAsync(null!, null!, false, false);
    }

    [Fact]
    public async Task Google_PendingEmailIsOnlyAnEmailGoogleChecked()
    {
        GoogleSends();
        Assert.Equal("ada@lab.dev", await service.GetPendingGoogleEmailAsync(CancellationToken.None));

        GoogleSends(verified: "False");
        Assert.Null(await service.GetPendingGoogleEmailAsync(CancellationToken.None));

        signInManager.GetExternalLoginInfoAsync().Returns((ExternalLoginInfo?)null);
        Assert.Null(await service.GetPendingGoogleEmailAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Google_LinksAConfirmedAccountAndSendsANotice()
    {
        GoogleSends();
        var user = Ada();
        userManager.FindByEmailAsync("ada@lab.dev").Returns(user);
        userManager.AddLoginAsync(user, Arg.Any<UserLoginInfo>()).Returns(IdentityResult.Success);
        signInManager.ExternalLoginSignInAsync("Google", "g-1", false, true).Returns(SignInResult.Success);

        var result = await service.SignInWithGoogleAsync(createAccount: false, CancellationToken.None);

        Assert.True(result.Succeeded);
        await userManager.DidNotReceiveWithAnyArgs().RemovePasswordAsync(null!);
        emails.Received(1).Enqueue(Arg.Is<EmailMessage>(m => m.To == "ada@lab.dev" && m.Subject.Contains("Google sign-in was added")));
    }

    [Fact]
    public async Task Google_TakesOverAnUnconfirmedAccountAndRemovesItsPassword()
    {
        GoogleSends();
        var user = Ada(emailConfirmed: false);
        user.Name = "Someone else";
        userManager.FindByEmailAsync("ada@lab.dev").Returns(user);
        userManager.HasPasswordAsync(user).Returns(true);
        userManager.RemovePasswordAsync(user).Returns(IdentityResult.Success);
        userManager.GenerateEmailConfirmationTokenAsync(user).Returns("tok");
        userManager.ConfirmEmailAsync(user, "tok").Returns(IdentityResult.Success);
        userManager.AddLoginAsync(user, Arg.Any<UserLoginInfo>()).Returns(IdentityResult.Success);
        signInManager.ExternalLoginSignInAsync("Google", "g-1", false, true).Returns(SignInResult.Success);

        var result = await service.SignInWithGoogleAsync(createAccount: false, CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal("Ada", user.Name);
        await userManager.Received(1).RemovePasswordAsync(user);
        await userManager.Received(1).ConfirmEmailAsync(user, "tok");
        emails.DidNotReceiveWithAnyArgs().Enqueue(null!);
    }

    [Fact]
    public async Task Google_DoesNotLinkADeactivatedAccount()
    {
        GoogleSends();
        userManager.FindByEmailAsync("ada@lab.dev").Returns(Ada(isActive: false));

        var result = await service.SignInWithGoogleAsync(createAccount: false, CancellationToken.None);

        Assert.False(result.Succeeded);
        await userManager.DidNotReceiveWithAnyArgs().AddLoginAsync(null!, null!);
    }
}
