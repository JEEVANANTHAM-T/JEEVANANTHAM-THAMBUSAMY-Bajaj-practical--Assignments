using Microsoft.AspNetCore.Mvc;
using PO.Application.Service;


namespace PO.MVC.WEB.UI.Controllers;

public class ProductsController : Controller
{

    private readonly ProductServices _productService;

    public ProductsController(ProductServices productService)
    {
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Product List!";

        var products = await _productService.GetAllProductsAsync();

        if (products.Count > 0)
        {
            return View(products);
        }

        ViewData["ErrorMessage"] = "Product Data Not Found";
        return View();
    }
}