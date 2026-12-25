using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StartupLab.Models;
using StartupLab.Models.ViewModels.SitePages;
using StartupLab.Services.Landing.Interfaces;
using StartupLab.Services.SitePages.Interfaces;

namespace StartupLab.Controllers.Home;

public class HomeController(ISitePageService sitePageService, ILandingService landingService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await landingService.GetLandingAsync(cancellationToken));

    [HttpGet("/PP")]
    [HttpGet("/Home/Privacy")]
    public async Task<IActionResult> Privacy(CancellationToken cancellationToken) =>
        View(await PageAsync("privacy", "Privacy Policy", cancellationToken));

    [HttpGet("/FAQ")]
    public async Task<IActionResult> Faq(CancellationToken cancellationToken) =>
        View(await PageAsync("faq", "FAQ", cancellationToken));

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private async Task<SitePageViewModel> PageAsync(string slug, string title, CancellationToken cancellationToken)
    {
        var page = await sitePageService.GetAsync(slug, cancellationToken);
        return page ?? new SitePageViewModel { Slug = slug, Title = title };
    }
}
