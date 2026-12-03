using System.ComponentModel.DataAnnotations;
namespace Bajaj.corporate.Events.Domain;
public class EventFeedback
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public int EmployeeId { get; set; }
    [Range(1, 5)] public int Rating { get; set; }
    public string? Comments { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public Event? Event { get; set; }
    public Employee? Employee { get; set; }
}
