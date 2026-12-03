using Microsoft.AspNetCore.Mvc;
using PO.Application.Service;

namespace PO.MVC.WEB.UI.Controllers;

public class CategoriesController : Controller
{
    private readonly CategoryServices _categoryService;

    public CategoriesController(CategoryServices categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Category List!";

        var categories = await _categoryService.GetAllCategoriesAsync();

        if (categories.Count > 0)
        {
            return View(categories);
        }

        ViewData["ErrorMessage"] = "Category Data Not Found";
        return View();
    }
}