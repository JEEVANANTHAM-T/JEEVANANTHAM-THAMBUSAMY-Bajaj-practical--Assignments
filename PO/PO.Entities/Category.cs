using Entities;
using System.ComponentModel.DataAnnotations;

namespace PO.Entities;

public class Category : BaseEntity
{
    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    // One Category has many Products
    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}