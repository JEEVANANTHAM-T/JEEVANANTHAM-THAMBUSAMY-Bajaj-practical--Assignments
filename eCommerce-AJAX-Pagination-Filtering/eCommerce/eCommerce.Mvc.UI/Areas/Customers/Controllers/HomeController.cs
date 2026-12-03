using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.Mvc.UI.Areas.Customers.Controllers;

[Area("Customers")]
public class HomeController : Controller
{
    [Authorize(Roles ="Admin")]
    public IActionResult Index()
    {
        return View();
    }
}
