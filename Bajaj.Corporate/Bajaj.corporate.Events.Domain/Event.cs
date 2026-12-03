using System.ComponentModel.DataAnnotations;
namespace Bajaj.corporate.Events.Domain;
public enum EventStatus { Draft = 1, Published = 2, Ongoing = 3, Completed = 4, Cancelled = 5 }
public class Event
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public int CategoryId { get; set; }
    public int VenueId { get; set; }
    public int OrganizerId { get; set; }
    [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    [MaxLength(255)] public string? BannerUrl { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public DateTime? RegistrationDeadline { get; set; }
    public int? MaxAttendees { get; set; }
    public EventStatus Status { get; set; } = EventStatus.Draft;
    public bool IsMandatory { get; set; }
    public Organization? Organization { get; set; }
    public EventCategory? Category { get; set; }
    public Venue? Venue { get; set; }
    public Employee? Organizer { get; set; }
    public ICollection<EventSession> Sessions { get; set; } = new List<EventSession>();
    public ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
    public ICollection<EventFeedback> Feedbacks { get; set; } = new List<EventFeedback>();
}
