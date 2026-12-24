using System.ComponentModel.DataAnnotations;

namespace GameCart.DTO.Genre;

public class CreateGenreDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
}