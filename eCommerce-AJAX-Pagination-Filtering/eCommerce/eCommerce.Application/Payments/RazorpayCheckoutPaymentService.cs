
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

using eCommerce.Dal;
using eCommerce.Domain;
using eCommerce.Domain.ViewModels;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace eCommerce.Application.Payments;

public sealed class RazorpayCheckoutPaymentService
    : ICheckoutPaymentService
{
    private readonly ECommerceDbContext _db;
    private readonly HttpClient _httpClient;
    private readonly RazorpayOptions _options;

    public RazorpayCheckoutPaymentService(
        ECommerceDbContext db,
        HttpClient httpClient,
        IOptions<RazorpayOptions> options)
    {
        _db = db;
        _httpClient = httpClient;
        _options = options.Value;
    }

    // STEP 1: Create Razorpay Order
    public async Task<CheckoutViewModel> CreateCheckoutAsync(
        int cartId,
        CancellationToken cancellationToken = default)
    {
        EnsureCredentials();

        var cart = await _db.Carts
            .Include(c => c.Customer)
            .FirstOrDefaultAsync(
                c => c.CartId == cartId,
                cancellationToken);

        if (cart == null)
            throw new InvalidOperationException(
                "Your cart was not found.");

        var cartItems = await _db.CartItems
            .Include(ci => ci.Product)
            .Where(ci => ci.CartId == cartId)
            .ToListAsync(cancellationToken);

        if (cartItems.Count == 0)
            throw new InvalidOperationException(
                "Your cart is empty.");

        decimal subtotal = 0m;
        decimal discountTotal = 0m;

        var orderItems = new List<CustomerOrderItem>();

        foreach (var cartItem in cartItems)
        {
            var product = cartItem.Product;

            if (product == null)
                throw new InvalidOperationException(
                    "Product is no longer available.");

            if (cartItem.Quantity <= 0 ||
                product.Quantity < cartItem.Quantity)
            {
                throw new InvalidOperationException(
                    $"Insufficient stock for {product.ProductName}.");
            }

            decimal unitPrice = Convert.ToDecimal(product.UnitPrice);

            int discountPercent =
                Math.Clamp(product.Discount, 0, 100);

            decimal lineSubtotal = decimal.Round(
                unitPrice * cartItem.Quantity,
                2,
                MidpointRounding.AwayFromZero);

            decimal lineDiscount = decimal.Round(
                lineSubtotal * discountPercent / 100m,
                2,
                MidpointRounding.AwayFromZero);

            decimal lineTotal = lineSubtotal - lineDiscount;

            subtotal += lineSubtotal;
            discountTotal += lineDiscount;

            orderItems.Add(new CustomerOrderItem
            {
                ProductId = cartItem.ProductId,
                ProductName = product.ProductName,
                UnitPrice = unitPrice,
                DiscountPercent = discountPercent,
                Quantity = cartItem.Quantity,
                Size = cartItem.Size,
                LineSubtotal = lineSubtotal,
                DiscountAmount = lineDiscount,
                LineTotal = lineTotal
            });
        }

        decimal total = decimal.Round(
            subtotal - discountTotal,
            2,
            MidpointRounding.AwayFromZero);

        if (total <= 0)
            throw new InvalidOperationException(
                "Invalid checkout amount.");

        long amountInPaise = checked(
            decimal.ToInt64(
                decimal.Round(
                    total * 100m,
                    0,
                    MidpointRounding.AwayFromZero)));

        string orderNumber =
            $"EC-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..34];

        // Create order through Razorpay API
        using var request =
            CreateAuthenticatedRequest(HttpMethod.Post, "orders");

        request.Content = JsonContent.Create(new
        {
            amount = amountInPaise,
            currency = "INR",
            receipt = orderNumber,
            notes = new
            {
                ecommerce_order_number = orderNumber
            }
        });

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        string responseBody =
            await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"Razorpay order creation failed: {GetApiError(responseBody)}");
        }

        using var razorpayJson =
            JsonDocument.Parse(responseBody);

        string razorpayOrderId =
            razorpayJson.RootElement
                .GetProperty("id")
                .GetString() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(razorpayOrderId))
            throw new InvalidOperationException(
                "Invalid Razorpay order ID.");

        // Save order in our SQL Server database
        var customerOrder = new CustomerOrder
        {
            OrderNumber = orderNumber,
            CustomerId = cart.CustomerId,
            CartId = cartId,
            CreatedAtUtc = DateTime.UtcNow,
            Subtotal = subtotal,
            DiscountAmount = discountTotal,
            TotalAmount = total,
            AmountInPaise = amountInPaise,
            Currency = "INR",
            OrderStatus = "Pending",
            PaymentStatus = "Created",
            RazorpayOrderId = razorpayOrderId,
            Items = orderItems
        };

        _db.CustomerOrders.Add(customerOrder);

        await _db.SaveChangesAsync(cancellationToken);

        return new CheckoutViewModel
        {
            CustomerOrderId = customerOrder.CustomerOrderId,
            RazorpayKeyId = _options.KeyId,
            RazorpayOrderId = razorpayOrderId,
            AmountInPaise = amountInPaise,
            Currency = "INR",
            DisplayAmount = total,
            CustomerName = cart.Customer?.ContactName ?? "",
            CustomerEmail = cart.Customer?.Email ?? "",
            CustomerPhone = cart.Customer?.Phone ?? ""
        };
    }

    // STEP 2: Verify Razorpay Payment
    public async Task<PaymentVerificationResult> VerifyPaymentAsync(
        RazorpayVerifyRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureCredentials();

        var order = await _db.CustomerOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(
                o => o.CustomerOrderId == request.CustomerOrderId,
                cancellationToken);

        if (order == null)
            return Fail("Order not found.");

        // Prevent duplicate stock deduction
        if (order.PaymentStatus == "Captured" &&
            order.OrderStatus == "Paid")
        {
            return new PaymentVerificationResult
            {
                Success = true,
                CustomerOrderId = order.CustomerOrderId,
                Message = "Payment already verified."
            };
        }

        if (order.RazorpayOrderId != request.RazorpayOrderId ||
            string.IsNullOrWhiteSpace(request.RazorpayPaymentId) ||
            string.IsNullOrWhiteSpace(request.RazorpaySignature))
        {
            return Fail("Invalid payment details.");
        }

        // Verify HMAC SHA256 signature
        if (!VerifySignature(
            order.RazorpayOrderId,
            request.RazorpayPaymentId,
            request.RazorpaySignature))
        {
            return Fail("Payment signature verification failed.");
        }

        // Verify payment directly with Razorpay API
        var payment = await FetchPaymentAsync(
            request.RazorpayPaymentId,
            cancellationToken);

        if (payment.OrderId != order.RazorpayOrderId ||
            payment.Amount != order.AmountInPaise ||
            payment.Currency != order.Currency)
        {
            return Fail("Payment details do not match.");
        }

        // Capture payment if it is only authorized
        if (payment.Status == "authorized")
        {
            using var captureRequest = CreateAuthenticatedRequest(
                HttpMethod.Post,
                $"payments/{Uri.EscapeDataString(request.RazorpayPaymentId)}/capture");

            captureRequest.Content = JsonContent.Create(new
            {
                amount = order.AmountInPaise,
                currency = order.Currency
            });

            using var captureResponse = await _httpClient.SendAsync(
                captureRequest,
                cancellationToken);

            string captureBody =
                await captureResponse.Content.ReadAsStringAsync(cancellationToken);

            if (!captureResponse.IsSuccessStatusCode)
                return Fail($"Payment capture failed: {GetApiError(captureBody)}");

            payment = await FetchPaymentAsync(
                request.RazorpayPaymentId,
                cancellationToken);
        }

        if (payment.Status != "captured")
            return Fail($"Payment is not captured. Status: {payment.Status}");

        await using var transaction =
            await _db.Database.BeginTransactionAsync(cancellationToken);

        // Check stock again before reducing it
        var products = new Dictionary<int, Product>();

        foreach (var item in order.Items)
        {
            if (item.ProductId is null)
                continue;

            var product = await _db.Products.FirstOrDefaultAsync(
                p => p.ProductId == item.ProductId.Value,
                cancellationToken);

            if (product == null ||
                product.Quantity < item.Quantity)
            {
                order.PaymentStatus = "Captured";
                order.OrderStatus = "StockReview";
                order.RazorpayPaymentId = request.RazorpayPaymentId;

                await _db.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return Fail(
                    "Payment captured, but stock needs administrator review.");
            }

            products[product.ProductId] = product;
        }

        // Reduce product stock
        foreach (var item in order.Items)
        {
            if (item.ProductId is int productId &&
                products.TryGetValue(productId, out var product))
            {
                product.Quantity -= item.Quantity;
            }
        }

        // Update payment and order status
        order.RazorpayPaymentId = request.RazorpayPaymentId;
        order.PaymentStatus = "Captured";
        order.OrderStatus = "Paid";
        order.PaidAtUtc = DateTime.UtcNow;

        // Clear cart after successful payment
        var cartItems = await _db.CartItems
            .Where(ci => ci.CartId == order.CartId)
            .ToListAsync(cancellationToken);

        _db.CartItems.RemoveRange(cartItems);

        await _db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return new PaymentVerificationResult
        {
            Success = true,
            CustomerOrderId = order.CustomerOrderId,
            Message = "Payment successful."
        };
    }

    // STEP 3: Get order receipt
    public async Task<OrderReceiptViewModel?> GetReceiptAsync(
        int customerOrderId,
        CancellationToken cancellationToken = default)
    {
        var order = await _db.CustomerOrders
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(
                o => o.CustomerOrderId == customerOrderId &&
                     o.PaymentStatus == "Captured",
                cancellationToken);

        if (order == null)
            return null;

        return new OrderReceiptViewModel
        {
            CustomerOrderId = order.CustomerOrderId,
            OrderNumber = order.OrderNumber,
            CreatedAtUtc = order.PaidAtUtc ?? order.CreatedAtUtc,
            CustomerName = order.Customer?.ContactName ?? "",
            CustomerEmail = order.Customer?.Email ?? "",
            RazorpayPaymentId = order.RazorpayPaymentId ?? "",
            Subtotal = order.Subtotal,
            DiscountAmount = order.DiscountAmount,
            TotalAmount = order.TotalAmount,
            Currency = order.Currency,

            Items = order.Items.Select(i =>
                new OrderReceiptItemViewModel
                {
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    Size = i.Size,
                    UnitPrice = i.UnitPrice,
                    DiscountPercent = i.DiscountPercent,
                    LineTotal = i.LineTotal
                }).ToList()
        };
    }

    // Get payment information from Razorpay
    private async Task<RazorpayPaymentInfo> FetchPaymentAsync(
        string paymentId,
        CancellationToken cancellationToken)
    {
        using var request = CreateAuthenticatedRequest(
            HttpMethod.Get,
            $"payments/{Uri.EscapeDataString(paymentId)}");

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        string body =
            await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException(
                $"Razorpay verification failed: {GetApiError(body)}");

        using var json = JsonDocument.Parse(body);

        var root = json.RootElement;

        return new RazorpayPaymentInfo(
            root.GetProperty("order_id").GetString() ?? "",
            root.GetProperty("amount").GetInt64(),
            root.GetProperty("currency").GetString() ?? "",
            root.GetProperty("status").GetString() ?? "");
    }

    // HMAC SHA256 verification
    private bool VerifySignature(
        string serverOrderId,
        string paymentId,
        string suppliedSignature)
    {
        string payload = $"{serverOrderId}|{paymentId}";

        using var hmac = new HMACSHA256(
            Encoding.UTF8.GetBytes(_options.KeySecret));

        byte[] expected = hmac.ComputeHash(
            Encoding.UTF8.GetBytes(payload));

        byte[] supplied;

        try
        {
            supplied = Convert.FromHexString(suppliedSignature);
        }
        catch (FormatException)
        {
            return false;
        }

        return expected.Length == supplied.Length &&
               CryptographicOperations.FixedTimeEquals(
                   expected, supplied);
    }

    // Create authenticated Razorpay API request
    private HttpRequestMessage CreateAuthenticatedRequest(
        HttpMethod method,
        string relativeUrl)
    {
        var request = new HttpRequestMessage(
            method,
            new Uri(new Uri(_options.ApiBaseUrl), relativeUrl));

        string credentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes(
                $"{_options.KeyId}:{_options.KeySecret}"));

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Basic", credentials);

        return request;
    }

    private void EnsureCredentials()
    {
        if (string.IsNullOrWhiteSpace(_options.KeyId) ||
            string.IsNullOrWhiteSpace(_options.KeySecret))
        {
            throw new InvalidOperationException(
                "Configure Razorpay Test API credentials.");
        }
    }

    private static string GetApiError(string responseBody)
    {
        try
        {
            using var json = JsonDocument.Parse(responseBody);

            return json.RootElement
                .GetProperty("error")
                .GetProperty("description")
                .GetString() ?? "Unknown Razorpay API error.";
        }
        catch
        {
            return "Razorpay API request failed.";
        }
    }

    private static PaymentVerificationResult Fail(string message)
    {
        return new PaymentVerificationResult
        {
            Success = false,
            Message = message
        };
    }

    private sealed record RazorpayPaymentInfo(
        string OrderId,
        long Amount,
        string Currency,
        string Status);
}
