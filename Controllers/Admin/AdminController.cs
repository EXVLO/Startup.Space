using Microsoft.AspNetCore.Mvc;
using StartupLab.Services.Admin;

namespace StartupLab.Controllers.Admin;

/// <summary>
/// Base for the admin pages. Every action is limited to an active admin.
/// </summary>
[ServiceFilter(typeof(AdminOnlyFilter))]
public abstract class AdminController : Controller
{
    protected void SetResult(AdminResult result, string savedMessage)
    {
        if (result == AdminResult.Saved)
        {
            TempData["Message"] = savedMessage;
            return;
        }

        TempData["Error"] = result == AdminResult.NotAllowed
            ? "That change isn't allowed. You can't remove yourself, the last admin, or the first admin."
            : "That account wasn't found.";
    }
}
