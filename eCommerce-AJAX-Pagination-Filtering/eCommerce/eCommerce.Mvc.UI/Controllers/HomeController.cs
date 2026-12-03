
using eCommerce.Application.Services;
using eCommerce.Mvc.UI.Filter;
using eCommerce.Mvc.UI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace eCommerce.Mvc.UI.Controllers;

[BajajController]

public class HomeController : Controller
{

    private readonly ProductsService _productsService;
    private readonly CategorysService _categorysService;

    public HomeController(  
        ProductsService productsService,
        CategorysService categorysService)
    {
        _productsService = productsService;
        _categorysService = categorysService;
    }

    public IActionResult TestException()
    {
        throw new Exception("This is a test exception!");
    }

    [BajajActionMethod]

    public async Task<IActionResult> Index()
    {

        HttpContext.Session.SetString("Initialized","true");
        // Get all categories from database
        var categories =
            await _categorysService.GetAllCategorysAsync();

        // Get all products from database
        var products =
            await _productsService.GetAllProductsAsync();

        // Pass data to View
        ViewBag.Categories = categories;

        // Display only available products, maximum 4
        ViewBag.FeaturedProducts = products
            .Where(p => p.Quantity > 0)
            .Take(4)
            .ToList();

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId =
                Activity.Current?.Id ??
                HttpContext.TraceIdentifier
        });
    }
}
