using Microsoft.AspNetCore.Mvc;

namespace StartupLab.Controllers.Admin;

/// <summary>
/// The admin dashboard (<c>/Admin</c>).
/// </summary>
[Route("Admin")]
public class AdminHomeController : AdminController
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Admin/Index.cshtml");
}
