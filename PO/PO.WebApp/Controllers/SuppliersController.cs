using Microsoft.AspNetCore.Mvc;
using PO.Application.Service;

namespace PO.MVC.WEB.UI.Controllers;

public class SuppliersController : Controller
{
    private readonly SupplierServices _supplierService;

    public SuppliersController(SupplierServices supplierService)
    {
        _supplierService = supplierService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Supplier List!";

        var suppliers = await _supplierService.GetAllSuppliersAsync();

        if (suppliers.Count > 0)
        {
            return View(suppliers);
        }

        ViewData["ErrorMessage"] = "Supplier Data Not Found";
        return View();
    }
}