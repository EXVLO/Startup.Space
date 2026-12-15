using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StartupLab.Models.ViewModels.Account;
using StartupLab.Services.Account.Interfaces;

namespace StartupLab.Controllers.Account;

/// <summary>
/// Forgot password: ask for a link by email, then choose a new password from the link.
/// Routes: /ForgotPassword, /ForgotPassword/Sent, /ResetPassword, /ResetPassword/Done.
/// </summary>
public class PasswordResetController(IAccountService accountService) : Controller
{
    [HttpGet("/ForgotPassword")]
    public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

    [HttpPost("/ForgotPassword")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("account-email")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model, CancellationToken cancellationToken)
    {
        await accountService.SendPasswordResetAsync(model.Email ?? string.Empty, cancellationToken);

        // Always the same page, so it never shows whether the email has an account.
        return Redirect("/ForgotPassword/Sent");
    }

    [HttpGet("/ForgotPassword/Sent")]
    public IActionResult ForgotPasswordSent() => View("~/Views/Account/Message.cshtml", new AccountMessageViewModel
    {
        Title = "Check your email",
        Text = "If an account uses that email, we sent it a link to reset the password. The link works for 10 minutes.",
        LinkText = "Back to login",
        LinkUrl = "/Login"
    });

    [HttpGet("/ResetPassword")]
    public async Task<IActionResult> ResetPassword(int userId, string? token, CancellationToken cancellationToken)
    {
        // The token is in the address, so don't send it to other sites as the referrer.
        Response.Headers.Append("Referrer-Policy", "no-referrer");
        if (!await accountService.IsPasswordResetLinkValidAsync(userId, token, cancellationToken))
        {
            return View("~/Views/Account/Message.cshtml", InvalidLinkMessage());
        }

        return View(new ResetPasswordViewModel { UserId = userId, Token = token! });
    }

    [HttpPost("/ResetPassword")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("account-code")]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model, CancellationToken cancellationToken)
    {
        Response.Headers.Append("Referrer-Policy", "no-referrer");
        if (model.Password != model.RepeatPassword)
        {
            model.Password = string.Empty;
            model.RepeatPassword = string.Empty;
            model.Errors = ["The passwords do not match."];
            return View(model);
        }

        var result = await accountService.ResetPasswordAsync(model.UserId, model.Token, model.Password ?? string.Empty, cancellationToken);
        if (!result.Succeeded)
        {
            model.Password = string.Empty;
            model.RepeatPassword = string.Empty;
            model.Errors = result.Errors;
            return View(model);
        }

        return Redirect("/ResetPassword/Done");
    }

    [HttpGet("/ResetPassword/Done")]
    public IActionResult ResetPasswordDone() => View("~/Views/Account/Message.cshtml", new AccountMessageViewModel
    {
        Title = "Password changed",
        Text = "Your new password is set, and every device was logged out. Log in with the new password.",
        LinkText = "Go to login",
        LinkUrl = "/Login"
    });

    private static AccountMessageViewModel InvalidLinkMessage() => new()
    {
        Title = "This link doesn't work",
        Text = "The link is wrong, expired, or already used. Reset links work for 10 minutes and only once.",
        LinkText = "Ask for a new link",
        LinkUrl = "/ForgotPassword"
    };
}
