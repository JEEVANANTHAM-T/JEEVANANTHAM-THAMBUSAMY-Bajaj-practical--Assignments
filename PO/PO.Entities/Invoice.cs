using Entities;
using System.ComponentModel.DataAnnotations;

namespace PO.Entities;

public class Invoice : BaseEntity
{
    [Required]
    [StringLength(50)]
    public string InvoiceNumber { get; set; } = string.Empty;

    public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;

    public DateTime? DueDate { get; set; }

    [Range(typeof(decimal), "0", "999999999")]
    public decimal TaxAmount { get; set; }

    [Range(typeof(decimal), "0", "999999999")]
    public decimal TotalAmount { get; set; }

    public bool IsPaid { get; set; }

    // One-to-One relationship
    public int OrderId { get; set; }

    public Order Order { get; set; } = null!;
}