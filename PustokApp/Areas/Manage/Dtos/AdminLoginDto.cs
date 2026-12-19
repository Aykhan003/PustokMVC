using System.ComponentModel.DataAnnotations;

namespace PustokApp.Areas.Manage.Dtos;

public class AdminLoginDto
{
    [Required(ErrorMessage = "Username or email is required.")]
    public string UsernameOrEmail { get; set; } = null!;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    public bool RememberMe { get; set; }
}
