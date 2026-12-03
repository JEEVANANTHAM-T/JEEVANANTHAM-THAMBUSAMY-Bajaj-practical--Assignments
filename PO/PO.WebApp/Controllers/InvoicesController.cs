using Microsoft.AspNetCore.Mvc;
using PO.Application.Service;

namespace PO.MVC.WEB.UI.Controllers;

public class InvoicesController : Controller
{
    private readonly InvoiceServices _invoiceService;

    public InvoicesController(InvoiceServices invoiceService)
    {
        _invoiceService = invoiceService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Invoice List!";

        var invoices = await _invoiceService.GetAllInvoicesAsync();

        if (invoices.Count > 0)
        {
            return View(invoices);
        }

        ViewData["ErrorMessage"] = "Invoice Data Not Found";
        return View();
    }
}