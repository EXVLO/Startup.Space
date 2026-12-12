using Microsoft.AspNetCore.Mvc;
using StartupLab.Models.ViewModels.AboutUs;
using StartupLab.Services.Mentors.Interfaces;
using StartupLab.Services.SitePages.Interfaces;

namespace StartupLab.Controllers.AboutUs;

/// <summary>
/// About Us (<c>/AboutUs</c>): info about the site and the first mentors, and the Team page (<c>/AboutUs/Team</c>) with all mentors.
/// The intro text is edited by an admin.
/// </summary>
[Route("AboutUs")]
public class AboutUsController(IMentorService mentorService, ISitePageService sitePageService) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var mentors = await mentorService.GetAboutUsAsync(cancellationToken);
        var page = await sitePageService.GetAsync("about", cancellationToken);
        return View(new AboutUsViewModel
        {
            Title = page?.Title ?? "About Us",
            ContentHtml = page?.ContentHtml ?? string.Empty,
            Mentors = mentors.Mentors,
            HasMoreMentors = mentors.HasMoreMentors
        });
    }

    [HttpGet("Team")]
    public async Task<IActionResult> Team(CancellationToken cancellationToken)
    {
        var model = await mentorService.GetMentorsAsync(cancellationToken);
        return View(model);
    }
}
