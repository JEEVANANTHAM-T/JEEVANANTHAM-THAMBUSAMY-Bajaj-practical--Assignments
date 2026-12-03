using eCommerce.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;


namespace eCommerce.Mvc.UI.Areas.Category.Controllers;



[Area("Category")]

public class HomeController : Controller
{


    private readonly CategorysService _categoryServices;
    private readonly IMemoryCache _memoryCache;


    public HomeController(CategorysService categoryServices, IMemoryCache memoryCache)
    {
        _categoryServices = categoryServices;
        _memoryCache = memoryCache;
    }
  

    // GET
    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Bajaj Categories List";
        IEnumerable<Domain.Category> categories = _memoryCache.Get("CategoriesCache") as IEnumerable<Domain.Category>;

        if (categories == null)
        {
            var cats = await _categoryServices.GetAllCategorysAsync();
            MemoryCacheEntryOptions options = new MemoryCacheEntryOptions()
            {
                AbsoluteExpiration = DateTime.Now.AddMinutes(45),
                SlidingExpiration = new TimeSpan(0, 5, 0)

            };

            _memoryCache.Set("CategoriesCache", cats, options);
            categories = cats;

        }

        return View(categories);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(Domain.Category category)
    {
        if (ModelState.IsValid)
        {
            int result = await _categoryServices.RegisterCategoryAsync(category);
            if (result > 0)
            {
                _memoryCache.Remove("CategoriesCache");
                return RedirectToAction("Index");
            }
        }
        return View();
    }

}