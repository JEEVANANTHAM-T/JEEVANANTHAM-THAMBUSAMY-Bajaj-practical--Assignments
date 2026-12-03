using Entities;
using System.ComponentModel.DataAnnotations;

namespace PO.Entities;

public class Order : BaseEntity
{
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public DateTime? RequiredDate { get; set; }

    public DateTime? ShippedDate { get; set; }

    [StringLength(500)]
    public string? ShipAddress { get; set; }

    [StringLength(100)]
    public string? ShipCity { get; set; }

    // Customer relationship
    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    // Employee relationship
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = null!;

    // Shipper relationship
    public int ShipperId { get; set; }

    public Shipper Shipper { get; set; } = null!;

    // One Order has many OrderDetails
    public ICollection<OrderDetail> OrderDetails { get; set; }
        = new List<OrderDetail>();

    // One Order has zero or one Invoice
    public Invoice? Invoice { get; set; }
}