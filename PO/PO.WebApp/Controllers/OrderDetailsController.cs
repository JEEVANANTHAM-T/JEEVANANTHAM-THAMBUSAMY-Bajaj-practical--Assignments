using Microsoft.AspNetCore.Mvc;
using PO.Application.Service;

namespace PO.MVC.WEB.UI.Controllers;

public class OrderDetailsController : Controller
{
    private readonly OrderDetailServices _orderDetailService;

    public OrderDetailsController(OrderDetailServices orderDetailService)
    {
        _orderDetailService = orderDetailService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Order Details List!";

        var orderDetails = await _orderDetailService.GetAllOrderDetailsAsync();

        if (orderDetails.Count > 0)
        {
            return View(orderDetails);
        }

        ViewData["ErrorMessage"] = "Order Details Data Not Found";
        return View();
    }
}