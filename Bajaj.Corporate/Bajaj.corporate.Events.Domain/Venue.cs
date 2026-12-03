using System.ComponentModel.DataAnnotations;
namespace Bajaj.corporate.Events.Domain;
public enum VenueLocationType { Physical = 1, Virtual = 2, Hybrid = 3 }
public class Venue
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    [Required, MaxLength(150)] public string Name { get; set; } = string.Empty;
    public VenueLocationType LocationType { get; set; }
    [Required, MaxLength(255)] public string AddressOrLink { get; set; } = string.Empty;
    public int? MaxCapacity { get; set; }
    public Organization? Organization { get; set; }
    public ICollection<Event> Events { get; set; } = new List<Event>();
}
