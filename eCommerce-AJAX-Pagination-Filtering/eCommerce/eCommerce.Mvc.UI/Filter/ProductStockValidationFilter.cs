
using eCommerce.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace eCommerce.Mvc.UI.Filter;

public class ProductStockValidationFilter : IAsyncActionFilter
{
    private readonly ProductsService _productsService;

    public ProductStockValidationFilter(
        ProductsService productsService)
    {
        _productsService = productsService;
    }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        // 1. Get productId from the action parameters
        int productId = (int)context.ActionArguments["productId"]!;

        // 2. Get requested quantity
        int quantity = (int)context.ActionArguments["quantity"]!;

        // 3. Retrieve product from database
        var product =
            await _productsService.GetProductDetailsAsync(productId);

        // 4. Check whether product exists
        if (product == null)
        {
            context.Result = new NotFoundResult();
            return;
        }

        // Access TempData to display messages
        var controller = (Controller)context.Controller;

        // 5. Check quantity
        if (quantity <= 0)
        {
            controller.TempData["ErrorMessage"] =
                "Quantity must be greater than zero.";

            context.Result = new RedirectToActionResult(
                "Details",
                "Home",
                new { area = "Products", id = productId });

            return;
        }

        // 6. Check maximum order quantity
        if (quantity > 10)
        {
            controller.TempData["ErrorMessage"] =
                "You can order a maximum of 10 units at a time.";

            context.Result = new RedirectToActionResult(
                "Details",
                "Home",
                new { area = "Products", id = productId });

            return;
        }

        // 7. Check available stock
        if (quantity > product.Quantity)
        {
            controller.TempData["ErrorMessage"] =
                $"Only {product.Quantity} units are available.";

            context.Result = new RedirectToActionResult(
                "Details",
                "Home",
                new { area = "Products", id = productId });

            return;
        }

        // 8. All validations passed.
        // Continue executing the original controller action.
        await next();
    }
}
