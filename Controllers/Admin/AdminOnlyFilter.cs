using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StartupLab.Controllers.Users;
using StartupLab.Services.Admin.Interfaces;

namespace StartupLab.Controllers.Admin;

/// <summary>
/// Sends anonymous visitors to login, and everyone who isn't an active admin to a 404.
/// The admin role is read from the database, so removing it takes effect on the next request.
/// </summary>
public class AdminOnlyFilter(IAdminService adminService) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (CurrentUser.Id(context.HttpContext.User) is not int userId)
        {
            context.Result = new RedirectResult("/Login");
            return;
        }

        if (!await adminService.IsActiveAdminAsync(userId, context.HttpContext.RequestAborted))
        {
            context.Result = new NotFoundResult();
            return;
        }

        await next();
    }
}
