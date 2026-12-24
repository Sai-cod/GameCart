using System.ComponentModel.DataAnnotations;

namespace GameCart.DTOs.GameProfile;

public class CreateGameProfileDto
{
    [Range(1, int.MaxValue)]
    public int GameId { get; set; }

    [StringLength(2048)]
    public string? LogoUrl { get; set; }

    [Required]
    [StringLength(500, MinimumLength = 10)]
    public string ShortDescription { get; set; } = string.Empty;

    [Required]
    [MinLength(20)]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "1000000")]
    public decimal Price { get; set; }
}