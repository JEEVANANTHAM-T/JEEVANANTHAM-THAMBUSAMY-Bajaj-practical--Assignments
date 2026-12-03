using System.ComponentModel.DataAnnotations;

namespace PO.Entities;

public class Shipper : Person
{
    [Phone]
    [StringLength(20)]
    public string? Phone { get; set; }

    // One Shipper handles many Orders
    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}