using System.ComponentModel.DataAnnotations;
namespace Bajaj.corporate.Events.Domain;
public enum EventRegistrationStatus { Registered = 1, Waitlisted = 2, Cancelled = 3, Attended = 4, NoShow = 5 }
public class EventRegistration
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public int EmployeeId { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public EventRegistrationStatus Status { get; set; } = EventRegistrationStatus.Registered;
    public DateTime? CheckInTime { get; set; }
    [Required, MaxLength(255)] public string QrCodeToken { get; set; } = Guid.NewGuid().ToString("N");
    public Event? Event { get; set; }
    public Employee? Employee { get; set; }
}
