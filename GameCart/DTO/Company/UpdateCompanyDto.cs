using System.ComponentModel.DataAnnotations;

namespace GameCart.DTOs.Company;

public class UpdateCompanyDto
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Url]
    [StringLength(2048)]
    public string? Website { get; set; }
}