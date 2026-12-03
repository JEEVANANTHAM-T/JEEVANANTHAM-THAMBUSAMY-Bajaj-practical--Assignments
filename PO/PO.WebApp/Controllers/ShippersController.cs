using Microsoft.AspNetCore.Mvc;
using PO.Application.Service;

namespace PO.MVC.WEB.UI.Controllers;

public class ShippersController : Controller
{
    private readonly ShipperServices _shipperService;

    public ShippersController(ShipperServices shipperService)
    {
        _shipperService = shipperService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Shipper List!";

        var shippers = await _shipperService.GetAllShippersAsync();

        if (shippers.Count > 0)
        {
            return View(shippers);
        }

        ViewData["ErrorMessage"] = "Shipper Data Not Found";
        return View();
    }
}