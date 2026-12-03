
using eCommerce.Application.Services;
using eCommerce.Domain;
using eCommerce.Domain.ViewModels;
using Microsoft.AspNetCore.Mvc;
using eCommerce.Application.Payments;
namespace eCommerce.Mvc.UI.Areas.Cart.Controllers;

using eCommerce.Mvc.UI.Filter;

[Area("Carts")]
public class HomeController(
    CartItemsService _cartItemsService,
    CartsService _cartsService,
    CommonQueriesService _commonQueriesService,
    ICheckoutPaymentService _checkoutPaymentService) : Controller
{
    // DISPLAY CART
    public async Task<IActionResult> YourCart()
    {
        int? cartId = HttpContext.Session.GetInt32("CartId");

        if (cartId == null)
            return View(new List<YourCartVm>());

        var items =
            await _commonQueriesService.GetYourCartItemsAsync(cartId.Value);

        return View(items);
    }

    [TypeFilter(typeof(ProductStockValidationFilter))]
    // ADD TO CART
    public async Task<IActionResult> AddToCart(
        int productId,
        int quantity = 1,
        int size = 7)
    {
        int? cartId = HttpContext.Session.GetInt32("CartId");

        if (cartId == null)
        {
            var cart = new Domain.Cart
            {
                CartDate = DateTime.Now,
                CustomerId = 1
            };

            await _cartsService.RegisterCategoryAsync(cart);

            cartId = cart.CartId;

            HttpContext.Session.SetInt32("CartId", cartId.Value);
        }

        var cartItem = new CartItem
        {
            CartId = cartId.Value,
            ProductId = productId,
            Quantity = Math.Clamp(quantity, 1, 10),
            Size = size
        };

        await _cartItemsService.AddNewCartItem(cartItem);

        return RedirectToAction(nameof(YourCart));
    }

    // INCREASE / DECREASE QUANTITY
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(
        int cartItemId,
        int quantity)
    {
        int? cartId = HttpContext.Session.GetInt32("CartId");

        if (cartId == null)
            return NotFound();

        var item =
            await _cartItemsService.GetCartItemById(cartItemId);

        if (item == null || item.CartId != cartId.Value)
            return NotFound();

        // Zero means remove product
        if (quantity <= 0)
        {
            await _cartItemsService.RemoveCartItem(cartItemId);

            return RedirectToAction(nameof(YourCart));
        }

        // Maximum quantity is 10
        item.Quantity = quantity;

        await _cartItemsService.UpdateCartItem(item);

        return RedirectToAction(nameof(YourCart));
    }

    // DELETE INDIVIDUAL PRODUCT
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveItem(int cartItemId)
    {
        int? cartId = HttpContext.Session.GetInt32("CartId");

        if (cartId == null)
            return NotFound();

        var item =
            await _cartItemsService.GetCartItemById(cartItemId);

        if (item == null || item.CartId != cartId.Value)
            return NotFound();

        await _cartItemsService.RemoveCartItem(cartItemId);

        return RedirectToAction(nameof(YourCart));
    }

    // CHECKOUT PAGE - RAZORPAY
    [HttpGet]
    public async Task<IActionResult> Checkout(
        CancellationToken cancellationToken)
    {
        int? cartId = HttpContext.Session.GetInt32("CartId");

        if (cartId == null)
            return RedirectToAction(nameof(YourCart));

        try
        {
            var checkoutViewModel =
                await _checkoutPaymentService.CreateCheckoutAsync(
                    cartId.Value,
                    cancellationToken);

            return View(checkoutViewModel);
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(YourCart));
        }
    }
}
