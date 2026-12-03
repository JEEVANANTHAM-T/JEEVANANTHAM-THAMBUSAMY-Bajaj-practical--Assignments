
using System.ComponentModel.DataAnnotations;

namespace eCommerce.Domain;

public class CustomerOrder
{
    [Key]
    public int CustomerOrderId { get; set; }

    [Required]
    [MaxLength(40)]
    public string OrderNumber { get; set; } = string.Empty;

    public int CustomerId { get; set; }

    public int CartId { get; set; }

    public Customer Customer { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public decimal Subtotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public long AmountInPaise { get; set; }

    [MaxLength(3)]
    public string Currency { get; set; } = "INR";

    [MaxLength(30)]
    public string OrderStatus { get; set; } = "Pending";

    [MaxLength(30)]
    public string PaymentStatus { get; set; } = "Created";

    [MaxLength(50)]
    public string RazorpayOrderId { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? RazorpayPaymentId { get; set; }

    public DateTime? PaidAtUtc { get; set; }

    public ICollection<CustomerOrderItem> Items { get; set; }
        = new List<CustomerOrderItem>();
}
