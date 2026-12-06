using Microsoft.AspNetCore.Mvc;
using StartupLab.Services.Mentors.Interfaces;

namespace StartupLab.Controllers.AboutUs;

/// <summary>
/// About Us (<c>/AboutUs</c>): info about the site and the first mentors, and the Team page (<c>/AboutUs/Team</c>) with all mentors.
/// </summary>
[Route("AboutUs")]
public class AboutUsController(IMentorService mentorService) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = await mentorService.GetAboutUsAsync(cancellationToken);
        return View(model);
    }

    [HttpGet("Team")]
    public async Task<IActionResult> Team(CancellationToken cancellationToken)
    {
        var model = await mentorService.GetMentorsAsync(cancellationToken);
        return View(model);
    }
}
