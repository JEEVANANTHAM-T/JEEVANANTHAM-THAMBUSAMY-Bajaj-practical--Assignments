
namespace eCommerce.Domain.ViewModels;

public class CheckoutViewModel
{
    public int CustomerOrderId { get; set; }

    public string RazorpayKeyId { get; set; } = string.Empty;

    public string RazorpayOrderId { get; set; } = string.Empty;

    public long AmountInPaise { get; set; }

    public string Currency { get; set; } = "INR";

    public decimal DisplayAmount { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string CustomerEmail { get; set; } = string.Empty;

    public string CustomerPhone { get; set; } = string.Empty;
}

public class RazorpayVerifyRequest
{
    public int CustomerOrderId { get; set; }

    public string RazorpayOrderId { get; set; } = string.Empty;

    public string RazorpayPaymentId { get; set; } = string.Empty;

    public string RazorpaySignature { get; set; } = string.Empty;
}

public class PaymentVerificationResult
{
    public bool Success { get; set; }

    public int CustomerOrderId { get; set; }

    public string Message { get; set; } = string.Empty;
}

public class OrderReceiptViewModel
{
    public int CustomerOrderId { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string CustomerEmail { get; set; } = string.Empty;

    public string RazorpayPaymentId { get; set; } = string.Empty;

    public decimal Subtotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public string Currency { get; set; } = "INR";

    public List<OrderReceiptItemViewModel> Items { get; set; } = new();
}

public class OrderReceiptItemViewModel
{
    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public int Size { get; set; }

    public decimal UnitPrice { get; set; }

    public int DiscountPercent { get; set; }

    public decimal LineTotal { get; set; }
}
