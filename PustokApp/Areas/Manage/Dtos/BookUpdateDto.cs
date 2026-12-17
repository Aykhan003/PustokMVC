using System.ComponentModel.DataAnnotations;

namespace PustokApp.Areas.Manage.Dtos;

public class BookUpdateDto
{
    [Required]
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(200)]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(2000)]
    public string Description { get; set; } = null!;

    [Required(ErrorMessage = "Code is required.")]
    [StringLength(50)]
    public string Code { get; set; } = null!;

    [Range(0, 100000, ErrorMessage = "Price must be 0 or greater.")]
    public decimal Price { get; set; }

    [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100.")]
    public int DiscountPercent { get; set; }

    public bool InStock { get; set; } = true;
    public bool IsFeatured { get; set; }
    public bool IsNew { get; set; }

    [Required(ErrorMessage = "Author is required.")]
    public Guid AuthorId { get; set; }

    public List<Guid> TagIds { get; set; } = [];

    public string? ExistingMainImageUrl { get; set; }
    public string? ExistingHoverImageUrl { get; set; }

    public IFormFile? MainImageFile { get; set; }
    public IFormFile? HoverImageFile { get; set; }
    public List<IFormFile>? AdditionalImageFiles { get; set; }
}

