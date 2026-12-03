using eCommerce.Application.Services;
using eCommerce.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace eCommerce.Mvc.UI.Areas.Products.Controllers;

[Area("Products")]
public class HomeController : Controller
{
    private readonly ProductsService _productService;
    private readonly CategorysService _categoryService;
    private readonly IMemoryCache _memoryCache;

    public HomeController(
        ProductsService productService,
        CategorysService categoryService,
        IMemoryCache memoryCache)
    {
        _productService = productService;
        _categoryService = categoryService;
        _memoryCache = memoryCache;
    }

    // Displays the page shell. Products are loaded through Fetch API.
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Product List!";
        ViewBag.Categories = await _categoryService.GetAllCategorysAsync();
        return View();
    }

    // AJAX endpoint: filtering and pagination are performed on the server.
    [HttpGet]
    public async Task<IActionResult> GetProducts(
        string? searchTerm,
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice,
        string? sortOrder,
        int page = 1,
        int pageSize = 8)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 40);

        var products = _memoryCache.Get<List<Product>>("ProductsCache");
        if (products == null)
        {
            products = await _productService.GetAllProductsAsync();
            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(45),
                SlidingExpiration = TimeSpan.FromMinutes(5)
            };
            _memoryCache.Set("ProductsCache", products, options);
        }

        IEnumerable<Product> query = products;

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(p =>
                p.ProductName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.Description.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (categoryId.HasValue && categoryId.Value > 0)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (minPrice.HasValue)
            query = query.Where(p => (decimal)p.UnitPrice >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => (decimal)p.UnitPrice <= maxPrice.Value);

        query = sortOrder switch
        {
            "price_asc" => query.OrderBy(p => p.UnitPrice),
            "price_desc" => query.OrderByDescending(p => p.UnitPrice),
            "name_asc" => query.OrderBy(p => p.ProductName),
            _ => query.OrderBy(p => p.ProductId)
        };

        var totalCount = query.Count();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        if (totalPages > 0 && page > totalPages)
            page = totalPages;

        var pageProducts = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new
            {
                p.ProductId,
                p.ProductName,
                p.Description,
                p.UnitPrice,
                p.Discount,
                p.Picture,
                ImageUrl = string.IsNullOrWhiteSpace(p.Picture)
                    ? ""
                    : Url.Content("~/" + p.Picture.TrimStart('~', '/'))
            })
            .ToList();

        return Json(new
        {
            products = pageProducts,
            currentPage = page,
            pageSize,
            totalCount,
            totalPages
        });
    }

    // Existing category-wise URL is retained for compatibility.
    public async Task<IActionResult> CatWiseProducts(int id)
    {
        ViewData["PageTitle"] = "Product List!";
        ViewBag.Categories = await _categoryService.GetAllCategorysAsync();
        ViewBag.SelectedCategoryId = id;
        return View("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetProductDetailsAsync(id);
        if (product == null)
            return NotFound();

        return View(product);
    }
}
