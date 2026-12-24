namespace GameCart.DTOs.GameProfile;

public class GameProfileDto
{
    public int GameId { get; set; }

    public string? LogoUrl { get; set; }

    public string ShortDescription { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }
}