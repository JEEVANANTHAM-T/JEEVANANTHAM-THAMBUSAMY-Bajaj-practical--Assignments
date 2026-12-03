using System.ComponentModel.DataAnnotations;

namespace PO.Entities;

public class Supplier : Person
{
    [EmailAddress]
    [StringLength(150)]
    public string? Email { get; set; }

    [Phone]
    [StringLength(20)]
    public string? Phone { get; set; }

    // One Supplier supplies many Products
    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}