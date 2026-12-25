using System.ComponentModel.DataAnnotations;

namespace PustokApp.ViewModels
{
    public class UserLoginVm
    {
        [Required(ErrorMessage = "Username or email is required.")]
        public string UserNameorEmail { get; set; } = null!;
        [Required(ErrorMessage = "Password is required.")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Display(Name = "Remember Me")]
        [Required]
        public bool RememberMe { get; set; }

    }
}
