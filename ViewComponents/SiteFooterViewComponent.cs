using Microsoft.AspNetCore.Mvc;
using StartupLab.Models.ViewModels.Landing;
using StartupLab.Repositories.SiteTexts.Interfaces;
using StartupLab.Services.Landing;

namespace StartupLab.ViewComponents;

/// <summary>
/// The purple footer on every page. Its texts come from <c>site_text</c>, like the home page's.
/// </summary>
public class SiteFooterViewComponent(ISiteTextReadRepository siteTextReadRepository) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var texts = await siteTextReadRepository.GetAsync(["footer."], HttpContext.RequestAborted);
        return View(new LandingViewModel { Texts = texts });
    }
}
