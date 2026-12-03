
using System.ComponentModel.DataAnnotations;

namespace Bajaj.corporate.Events.Application.Models;

public class CreateUserRequest
{
    [Required(ErrorMessage = "Username is required")]
    [MaxLength(100)]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [MinLength(8, ErrorMessage = "Password must contain at least 8 characters")]
    [MaxLength(100)]
    [RegularExpression(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@#$%^&+=!]).{8,100}$",
        ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character."
    )]
    public string Password { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Role")]
    public int RoleId { get; set; }
}

public class UpdateUserRequest
{
    [Required(ErrorMessage = "Username is required")]
    [MaxLength(100)]
    public string UserName { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int RoleId { get; set; }
}
