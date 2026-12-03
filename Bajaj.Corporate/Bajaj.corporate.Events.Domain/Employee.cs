using System.ComponentModel.DataAnnotations;
namespace Bajaj.corporate.Events.Domain;
public class Employee
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public int DepartmentId { get; set; }
    public int UserId { get; set; }
    [Required, MaxLength(50)] public string EmployeeCode { get; set; } = string.Empty;
    [Required, MaxLength(150)] public string FullName { get; set; } = string.Empty;
    [Required, MaxLength(150), EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string Designation { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public Organization? Organization { get; set; }
    public Department? Department { get; set; }
    public User? User { get; set; }
    public ICollection<Event> OrganizedEvents { get; set; } = new List<Event>();
    public ICollection<EventRegistration> EventRegistrations { get; set; } = new List<EventRegistration>();
    public ICollection<EventFeedback> EventFeedbacks { get; set; } = new List<EventFeedback>();
}
