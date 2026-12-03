
namespace eCommerce.Domain.ViewModels;

public class YourCartVm
{
    public int CartItemId { get; set; }
    public int CartId { get; set; }

    public string CategoryName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? Picture { get; set; }

    public double Price { get; set; }
    public int Quantity { get; set; }
    public int Size { get; set; }
    public int Discount { get; set; }

    // Price before discount
    public double SubTotal => Price * Quantity;

    // Total discount
    public double DiscountAmount =>
        (Price * Discount / 100.0) * Quantity;

    // Price after discount
    public double TotalPrice => SubTotal - DiscountAmount;
}
