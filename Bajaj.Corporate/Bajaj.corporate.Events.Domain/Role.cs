using System.ComponentModel.DataAnnotations;
namespace Bajaj.corporate.Events.Domain;
public class Role
{
    public int RoleId { get; set; }
    [Required, MaxLength(50)] public string RoleName { get; set; } = string.Empty;
    [Required, MaxLength(200)] public string Description { get; set; } = string.Empty;
    public ICollection<User> Users { get; set; } = new List<User>();
}
