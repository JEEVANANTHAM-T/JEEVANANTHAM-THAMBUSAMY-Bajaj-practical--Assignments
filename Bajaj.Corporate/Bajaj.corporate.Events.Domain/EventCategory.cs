using System.ComponentModel.DataAnnotations;
namespace Bajaj.corporate.Events.Domain;
public class EventCategory
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    [Required, MaxLength(100)] public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    [MaxLength(7)] public string? ColorCode { get; set; }
    [MaxLength(50)] public string? Icon { get; set; }
    public Organization? Organization { get; set; }
    public ICollection<Event> Events { get; set; } = new List<Event>();
}
