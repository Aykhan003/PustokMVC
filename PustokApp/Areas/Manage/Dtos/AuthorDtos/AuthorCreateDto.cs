using System.ComponentModel.DataAnnotations;

namespace PustokApp.Areas.Manage.Dtos.AuthorDtos;

public class AuthorCreateDto
{
    [Required(ErrorMessage = "FullName is required")]
    [StringLength(150,MinimumLength = 2, ErrorMessage = "Fullname must be between 2 and 150 characters")]
    public string FullName { get; set; } = null!;
}
