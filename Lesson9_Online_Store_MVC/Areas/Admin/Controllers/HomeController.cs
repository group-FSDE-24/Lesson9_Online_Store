using Lesson9_Online_Store_DataAccess.Repositories.Abstracts;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using X.PagedList.Extensions;

namespace Lesson9_Online_Store_MVC.Areas.Admin.Controllers;

[Area("Admin")]
public class HomeController : Controller
{
    private readonly ICategoryRepository _categoryRepository;

    public HomeController(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _categoryRepository.GetAllAsync();
        
        return View(categories);
    }

    public async Task<IActionResult> IndexWithPagination(int page = 1)
    {
        var categories = (await _categoryRepository.GetAllAsync()).ToPagedList(page, 4);

        // Custom mentiq, Nuget den de goture bilerik

        return View(categories);
    }
}
