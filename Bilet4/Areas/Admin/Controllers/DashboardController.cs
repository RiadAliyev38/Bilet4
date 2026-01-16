using Microsoft.AspNetCore.Mvc;

namespace Bilet4.Areas.Admin.Controllers;

public class DashboardController : Controller
{
    [Area("Admin")]
    public IActionResult Index()
    {
        return View();
    }
}
