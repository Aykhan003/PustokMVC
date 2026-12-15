using System.ComponentModel.DataAnnotations;

namespace PustokApp.Areas.Manage.Dtos;

public class SliderUpdateDto
{
    [Required]
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(150)]
    public string Title { get; set; } = null!;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(500)]
    public string Description { get; set; } = null!;

    [Required(ErrorMessage = "Button URL is required.")]
    [StringLength(250)]
    public string ButtonUrl { get; set; } = null!;

    [Required(ErrorMessage = "Button text is required.")]
    [StringLength(50)]
    public string ButtonText { get; set; } = null!;

    [Range(1, 100)]
    public int Order { get; set; } = 1;

    public string? ExistingImageUrl { get; set; }
    public IFormFile? ImageFile { get; set; }
}
