using System.ComponentModel.DataAnnotations;

namespace PO.Entities;

public class Customer : Person
{
    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Phone]
    [StringLength(20)]
    public string? Phone { get; set; }

    public DateTime JoiningDate { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    // One Customer has many Orders
    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}