namespace GameCart.Models;

public class Platform
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    // Navigation Property
    public ICollection<GamePlatform> GamePlatforms { get; set; } = new List<GamePlatform>();
}