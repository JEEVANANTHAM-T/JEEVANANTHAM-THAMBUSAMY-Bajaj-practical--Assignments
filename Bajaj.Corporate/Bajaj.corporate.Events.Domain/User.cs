using System.ComponentModel.DataAnnotations;
namespace Bajaj.corporate.Events.Domain;
public class User
{
    public int UserId { get; set; }
    [Required, MaxLength(100)] public string UserName { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string Password { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public Role? Role { get; set; }
    public Employee? Employee { get; set; }
}
