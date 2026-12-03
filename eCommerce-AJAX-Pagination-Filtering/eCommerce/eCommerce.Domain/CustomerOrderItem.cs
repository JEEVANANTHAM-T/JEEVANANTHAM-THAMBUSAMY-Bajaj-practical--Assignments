
using System.ComponentModel.DataAnnotations;

namespace eCommerce.Domain;

public class CustomerOrderItem
{
    [Key]
    public int CustomerOrderItemId { get; set; }

    public int CustomerOrderId { get; set; }

    public CustomerOrder CustomerOrder { get; set; } = null!;

    public int? ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int DiscountPercent { get; set; }

    public int Quantity { get; set; }

    public int Size { get; set; }

    public decimal LineSubtotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal LineTotal { get; set; }
}
