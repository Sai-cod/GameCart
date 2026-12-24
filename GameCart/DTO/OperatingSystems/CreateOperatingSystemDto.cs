using System.ComponentModel.DataAnnotations;

namespace GameCart.DTOs.OperatingSystem;

public class CreateOperatingSystemDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
}