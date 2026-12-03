using System.ComponentModel.DataAnnotations;
namespace Bajaj.corporate.Events.Domain;
public class Department
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    [Required, MaxLength(100)] public string Name { get; set; } = string.Empty;
    [MaxLength(20)] public string? Code { get; set; }
    public Organization? Organization { get; set; }
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
