using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StartupLab.Models.ViewModels.Account;
using StartupLab.Services.Account.Interfaces;

namespace StartupLab.Controllers.Account;

/// <summary>
/// Confirming the email address from the link sent at registration, and asking for a new link.
/// Routes: /ConfirmEmail, /ConfirmEmail/Resend, /ConfirmEmail/Sent.
/// </summary>
public class EmailConfirmationController(IAccountService accountService) : Controller
{
    [HttpGet("/ConfirmEmail")]
    [EnableRateLimiting("account-code")]
    public async Task<IActionResult> ConfirmEmail(int userId, string? token, CancellationToken cancellationToken)
    {
        Response.Headers.Append("Referrer-Policy", "no-referrer");
        var confirmed = await accountService.ConfirmEmailAsync(userId, token, cancellationToken);
        return View("~/Views/Account/Message.cshtml", confirmed
            ? new AccountMessageViewModel
            {
                Title = "Email confirmed",
                Text = "Your email is confirmed. You can log in now.",
                LinkText = "Go to login",
                LinkUrl = "/Login"
            }
            : new AccountMessageViewModel
            {
                Title = "This link doesn't work",
                Text = "The link is wrong or expired. Confirmation links work for 24 hours. Log in to get a new one.",
                LinkText = "Go to login",
                LinkUrl = "/Login"
            });
    }

    [HttpPost("/ConfirmEmail/Resend")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("account-email")]
    public async Task<IActionResult> Resend(string? email, CancellationToken cancellationToken)
    {
        await accountService.ResendEmailConfirmationAsync(email ?? string.Empty, cancellationToken);
        return Redirect("/ConfirmEmail/Sent");
    }

    [HttpGet("/ConfirmEmail/Sent")]
    public IActionResult Sent() => View("~/Views/Account/Message.cshtml", new AccountMessageViewModel
    {
        Title = "Check your email",
        Text = "If that account still needs to confirm its email, we sent a new link. It works for 24 hours.",
        LinkText = "Back to login",
        LinkUrl = "/Login"
    });
}
