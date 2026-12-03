using System.ComponentModel.DataAnnotations;

namespace PO.Entities;

public class Employee : Person
{
    [Required]
    [StringLength(100)]
    public string JobTitle { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Phone]
    [StringLength(20)]
    public string? Phone { get; set; }

    public DateTime HireDate { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    // One Employee handles many Orders
    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}