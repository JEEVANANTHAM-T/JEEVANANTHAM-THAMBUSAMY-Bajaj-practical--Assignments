
using eCommerce.Application.Payments;
using eCommerce.Domain.ViewModels;
using Microsoft.AspNetCore.Mvc;
using eCommerce.Mvc.UI.Services;

namespace eCommerce.Mvc.UI.Areas.Cart.Controllers;

[Area("Carts")]
public class CheckoutController(
    ICheckoutPaymentService checkoutPaymentService,
    InvoicePdfService invoicePdfService) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        var cartId = HttpContext.Session.GetInt32("CartId");

        if (cartId == null || cartId <= 0)
        {
            TempData["ErrorMessage"] = "Your cart is empty.";
            return RedirectToAction(
                "YourCart", "Home", new { area = "Carts" });
        }

        var checkout = await checkoutPaymentService.CreateCheckoutAsync(
            cartId.Value, cancellationToken);

        if (checkout == null)
        {
            TempData["ErrorMessage"] =
                "Unable to create checkout. Please try again.";

            return RedirectToAction(
                "YourCart", "Home", new { area = "Carts" });
        }

        return View(checkout);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Verify(
        RazorpayVerifyRequest request,
        CancellationToken cancellationToken)
    {
        var result = await checkoutPaymentService.VerifyPaymentAsync(
            request, cancellationToken);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Failure));
        }

        HttpContext.Session.SetInt32(
            "LastPaidOrderId", result.CustomerOrderId);

        return RedirectToAction(nameof(Success));
    }

    [HttpGet]
    public async Task<IActionResult> Success(
        CancellationToken cancellationToken)
    {
        var orderId =
            HttpContext.Session.GetInt32("LastPaidOrderId");

        if (orderId == null)
            return RedirectToAction(
                "YourCart", "Home", new { area = "Carts" });

        var receipt = await checkoutPaymentService.GetReceiptAsync(
            orderId.Value, cancellationToken);

        if (receipt == null)
            return NotFound();

        return View(receipt);
    }

    [HttpGet]
    public IActionResult Failure()
    {
        return View();
    }
    [HttpGet]
    public async Task<IActionResult> DownloadInvoice(
    CancellationToken cancellationToken)
    {
        var orderId =
            HttpContext.Session.GetInt32("LastPaidOrderId");

        if (orderId == null)
            return NotFound("No completed order was found.");

        var receipt = await checkoutPaymentService.GetReceiptAsync(
            orderId.Value, cancellationToken);

        if (receipt == null || string.IsNullOrWhiteSpace(receipt.RazorpayPaymentId))
            return NotFound("Invoice is not available.");

        var pdfBytes = invoicePdfService.GenerateInvoicePdf(receipt);

        return File(
            pdfBytes,
            "application/pdf",
            $"Invoice-{receipt.OrderNumber}.pdf");
    }
}
