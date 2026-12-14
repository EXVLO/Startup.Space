using Microsoft.AspNetCore.Mvc;
using StartupLab.Controllers.Users;
using StartupLab.Services.Admin.Interfaces;

namespace StartupLab.ViewComponents;

/// <summary>
/// Shows the Admin link in the navigation bar, only for an active admin.
/// </summary>
public class AdminLinkViewComponent(IAdminService adminService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (CurrentUser.Id(HttpContext.User) is not int userId)
        {
            return View(false);
        }

        var isAdmin = await adminService.IsActiveAdminAsync(userId, HttpContext.RequestAborted);
        return View(isAdmin);
    }
}
