using System.ComponentModel.DataAnnotations;

namespace PustokApp.ViewModels
{
    public class UserRegisterVm
    {
        [Required(ErrorMessage = "Full name is required.")]
        public string FullName { get; set; } = null!;
        [Required(ErrorMessage = "Username is required.")]
        public string UserName { get; set; } = null!; 
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage = "Password is required.")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
        [Required(ErrorMessage = "Confirm password is required.")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = null!;
    }
}
