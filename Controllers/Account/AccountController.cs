using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StartupLab.Models.ViewModels.Account;
using StartupLab.Services.Account;
using StartupLab.Services.Account.Interfaces;

namespace StartupLab.Controllers.Account;

/// <summary>
/// Register, login with the emailed code or Google, logout, and activating an inactive account from the login page.
/// Routes: /Register, /Register/CheckEmail, /Login, /Login/Activate, /Login/Code, /Login/Code/Resend,
/// /Login/Google, /Login/Google/Callback, /Login/Google/Register, /Login/Google/Cancel, /Logout.
/// </summary>
public class AccountController(IAccountService accountService) : Controller
{
    [HttpGet("/Login")]
    public async Task<IActionResult> Login(string? google, CancellationToken cancellationToken)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return Redirect("/Profile");
        }

        var model = new LoginViewModel { GoogleSignInEnabled = await accountService.IsGoogleSignInEnabledAsync(cancellationToken) };
        if (google == "failed")
        {
            model.Errors = ["Google sign-in was cancelled or didn't work. Try again."];
        }
        else if (google == "expired")
        {
            model.Errors = ["The Google sign-in timed out. Continue with Google again."];
        }

        return View(model);
    }

    [HttpPost("/Login")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("account-code")]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
    {
        var result = await accountService.LoginAsync(model.Email ?? string.Empty, model.Password ?? string.Empty, cancellationToken);
        return await LoginResultAsync(result, model, cancellationToken);
    }

    [HttpPost("/Login/Activate")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("account-code")]
    public async Task<IActionResult> Activate(LoginViewModel model, CancellationToken cancellationToken)
    {
        var result = await accountService.ActivateAsync(
            model.Email ?? string.Empty,
            model.Password ?? string.Empty,
            cancellationToken);
        return await LoginResultAsync(result, model, cancellationToken);
    }

    [HttpPost("/Login/Google")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("account-code")]
    public async Task<IActionResult> LoginWithGoogle(bool register, CancellationToken cancellationToken)
    {
        if (!await accountService.IsGoogleSignInEnabledAsync(cancellationToken))
        {
            return Redirect("/Login");
        }

        // From the Register page a new account is made right away. From Login the user is asked first.
        var properties = accountService.GetGoogleSignInProperties(register ? "/Login/Google/Callback?register=true" : "/Login/Google/Callback");
        return Challenge(properties, GoogleDefaults.AuthenticationScheme);
    }

    [HttpGet("/Login/Google/Callback")]
    [EnableRateLimiting("account-code")]
    public async Task<IActionResult> LoginWithGoogleCallback(bool register, CancellationToken cancellationToken)
    {
        var result = await accountService.SignInWithGoogleAsync(createAccount: register, cancellationToken);
        return await GoogleResultAsync(result, cancellationToken);
    }

    [HttpGet("/Login/Google/Register")]
    public async Task<IActionResult> GoogleRegister(CancellationToken cancellationToken)
    {
        var email = await accountService.GetPendingGoogleEmailAsync(cancellationToken);
        return email is null ? Redirect("/Login?google=expired") : View(new GoogleRegisterViewModel { Email = email });
    }

    [HttpPost("/Login/Google/Register")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("account-code")]
    public async Task<IActionResult> GoogleRegister(GoogleRegisterViewModel model, CancellationToken cancellationToken)
    {
        if (!model.AgreeToPrivacyPolicy)
        {
            var email = await accountService.GetPendingGoogleEmailAsync(cancellationToken);
            if (email is null)
            {
                return Redirect("/Login?google=expired");
            }

            model.Email = email;
            model.Errors = ["Agree to the Privacy Policy to create an account."];
            return View(model);
        }

        if (await accountService.GetPendingGoogleEmailAsync(cancellationToken) is null)
        {
            return Redirect("/Login?google=expired");
        }

        var result = await accountService.SignInWithGoogleAsync(createAccount: true, cancellationToken);
        return await GoogleResultAsync(result, cancellationToken);
    }

    [HttpPost("/Login/Google/Cancel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelGoogleRegister()
    {
        await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
        return Redirect("/Login");
    }

    [HttpGet("/Login/Code")]
    public async Task<IActionResult> LoginCode(CancellationToken cancellationToken)
    {
        if (!await accountService.HasPendingLoginCodeAsync(cancellationToken))
        {
            return Redirect("/Login");
        }

        return View(new LoginCodeViewModel());
    }

    [HttpPost("/Login/Code")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("account-code")]
    public async Task<IActionResult> LoginCode(LoginCodeViewModel model, CancellationToken cancellationToken)
    {
        var result = await accountService.VerifyLoginCodeAsync(model.Code ?? string.Empty, model.RememberDevice, cancellationToken);
        if (!result.Succeeded)
        {
            model.Code = string.Empty;
            model.Errors = result.Errors;
            return View(model);
        }

        return Redirect("/Profile");
    }

    [HttpPost("/Login/Code/Resend")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("account-email")]
    public async Task<IActionResult> ResendLoginCode(CancellationToken cancellationToken)
    {
        var result = await accountService.ResendLoginCodeAsync(cancellationToken);
        var model = new LoginCodeViewModel();
        if (result.Succeeded)
        {
            model.Message = "We sent a new code. Codes from earlier emails no longer work.";
        }
        else
        {
            model.Errors = result.Errors;
        }

        return View(nameof(LoginCode), model);
    }

    [HttpGet("/Register")]
    public async Task<IActionResult> Register(CancellationToken cancellationToken)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return Redirect("/Profile");
        }

        return View(new RegisterViewModel { GoogleSignInEnabled = await accountService.IsGoogleSignInEnabledAsync(cancellationToken) });
    }

    [HttpPost("/Register")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("account-email")]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
    {
        if (!model.AgreeToPrivacyPolicy)
        {
            model.Password = string.Empty;
            model.RepeatPassword = string.Empty;
            model.Errors = ["Agree to the Privacy Policy to create an account."];
            model.GoogleSignInEnabled = await accountService.IsGoogleSignInEnabledAsync(cancellationToken);
            return View(model);
        }

        if (model.Password != model.RepeatPassword)
        {
            model.Password = string.Empty;
            model.RepeatPassword = string.Empty;
            model.Errors = ["The passwords do not match."];
            model.GoogleSignInEnabled = await accountService.IsGoogleSignInEnabledAsync(cancellationToken);
            return View(model);
        }

        var result = await accountService.RegisterAsync(
            model.Name ?? string.Empty,
            model.Surname ?? string.Empty,
            model.Email ?? string.Empty,
            model.Password ?? string.Empty,
            cancellationToken);
        if (!result.Succeeded)
        {
            model.Password = string.Empty;
            model.RepeatPassword = string.Empty;
            model.Errors = result.Errors;
            model.GoogleSignInEnabled = await accountService.IsGoogleSignInEnabledAsync(cancellationToken);
            return View(model);
        }

        return Redirect("/Register/CheckEmail");
    }

    [HttpGet("/Register/CheckEmail")]
    public IActionResult RegisterCheckEmail() => View("Message", new AccountMessageViewModel
    {
        Title = "Check your email",
        Text = "We sent you a link to confirm your email address. Open it, then log in. The link works for 24 hours.",
        LinkText = "Go to login",
        LinkUrl = "/Login"
    });

    [HttpPost("/Logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        await accountService.LogoutAsync(cancellationToken);
        return Redirect("/");
    }

    private async Task<IActionResult> GoogleResultAsync(AccountResult result, CancellationToken cancellationToken)
    {
        if (result.RequiresGoogleRegistration)
        {
            return Redirect("/Login/Google/Register");
        }

        if (!result.Succeeded && !result.RequiresTwoFactor)
        {
            // Forget what Google sent, so a retry starts clean.
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
        }

        return await LoginResultAsync(result, new LoginViewModel(), cancellationToken);
    }

    private async Task<IActionResult> LoginResultAsync(AccountResult result, LoginViewModel model, CancellationToken cancellationToken)
    {
        if (result.Succeeded)
        {
            return Redirect("/Profile");
        }

        if (result.RequiresTwoFactor)
        {
            return Redirect("/Login/Code");
        }

        model.CanActivate = result.CanActivate;
        model.RequiresEmailConfirmation = result.RequiresEmailConfirmation;
        model.Password = result.CanActivate ? model.Password ?? string.Empty : string.Empty;
        model.Errors = result.Errors;
        model.GoogleSignInEnabled = await accountService.IsGoogleSignInEnabledAsync(cancellationToken);
        return View("Login", model);
    }
}
