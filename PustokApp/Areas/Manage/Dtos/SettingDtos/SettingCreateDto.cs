using System.ComponentModel.DataAnnotations;

namespace PustokApp.Areas.Manage.Dtos.SettingDtos;

public class SettingCreateDto
{
    [Required(ErrorMessage = "Key is required.")]
    public string Key { get; set; } = null!;

    [Required(ErrorMessage = "Value is required.")]
    public string Value { get; set; } = null!;
}

