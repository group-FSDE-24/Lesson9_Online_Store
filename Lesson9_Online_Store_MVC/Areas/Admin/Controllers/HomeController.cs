using Microsoft.AspNetCore.Mvc;

namespace Lesson9_Online_Store_MVC.Areas.Admin.Controllers;

[Area("Admin")]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
