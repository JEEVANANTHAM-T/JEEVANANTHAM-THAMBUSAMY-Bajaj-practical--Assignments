using Entities;
using System.ComponentModel.DataAnnotations;

namespace PO.Entities;

public class OrderDetail : BaseEntity
{
    // Order relationship
    public int OrderId { get; set; }

    public Order Order { get; set; } = null!;

    // Product relationship
    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal UnitPrice { get; set; }

    // Discount between 0 and 1
    // Example: 0.10 = 10%
    [Range(typeof(decimal), "0", "1")]
    public decimal Discount { get; set; }
}