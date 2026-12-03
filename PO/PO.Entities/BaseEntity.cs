using System.ComponentModel.DataAnnotations;

namespace Entities;

public abstract class BaseEntity
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}
