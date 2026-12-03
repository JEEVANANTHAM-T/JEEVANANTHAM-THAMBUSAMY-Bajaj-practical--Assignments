using Microsoft.AspNetCore.Mvc;
using PO.Application.Service;

namespace PO.MVC.WEB.UI.Controllers;

public class OrdersController : Controller
{
    private readonly OrderServices _orderService;

    public OrdersController(OrderServices orderService)
    {
        _orderService = orderService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Order List!";

        var orders = await _orderService.GetAllOrdersAsync();

        if (orders.Count > 0)
        {
            return View(orders);
        }

        ViewData["ErrorMessage"] = "Order Data Not Found";
        return View();
    }
}