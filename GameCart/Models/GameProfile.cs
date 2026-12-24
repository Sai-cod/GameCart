namespace GameCart.Models;

public class GameProfile
{
    public int GameId { get; set; }

    public string? LogoUrl { get; set; }

    public string ShortDescription { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    // Navigation Property
    public Game Game { get; set; } = null!;
}