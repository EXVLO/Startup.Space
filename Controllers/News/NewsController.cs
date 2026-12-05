using Microsoft.AspNetCore.Mvc;
using StartupLab.Services.NewsItems.Interfaces;

namespace StartupLab.Controllers.News;

/// <summary>
/// The News page (<c>/News</c>): the featured item, a paged grid of news and a tag filter.
/// There is no news detail page yet (Q-NEWS-5).
/// </summary>
public class NewsController(INewsService newsService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? tagId, int page, CancellationToken cancellationToken)
    {
        var model = await newsService.GetNewsPageAsync(tagId, page, cancellationToken);
        return View(model);
    }
}
