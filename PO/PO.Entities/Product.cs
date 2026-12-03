using Entities;
using System.ComponentModel.DataAnnotations;

namespace PO.Entities;

public class Product : BaseEntity
{
    [Required]
    [StringLength(150)]
    public string ProductName { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal UnitPrice { get; set; }

    [Range(0, int.MaxValue)]
    public int UnitsInStock { get; set; }

    [Range(0, int.MaxValue)]
    public int ReorderLevel { get; set; }

    public bool Discontinued { get; set; }

    // Foreign key: Category
    public int CategoryId { get; set; }

    public Category Category { get; set; } = null!;

    // Foreign key: Supplier
    public int SupplierId { get; set; }

    public Supplier Supplier { get; set; } = null!;

    // One Product can appear in many OrderDetails
    public ICollection<OrderDetail> OrderDetails { get; set; }
        = new List<OrderDetail>();
}