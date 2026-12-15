using System.ComponentModel.DataAnnotations;

namespace PustokApp.Areas.Manage.Dtos.AuthorDtos;

public class AuthorUpdateDto
{
    [Required]
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 150 characters.")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = null!;
}
