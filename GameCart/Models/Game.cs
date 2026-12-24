namespace GameCart.Models;

public class Game
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly ReleaseDate { get; set; }

    // Foreign Keys
    public int GenreId { get; set; }

    public int DeveloperId { get; set; }

    public int PublisherId { get; set; }

    // Navigation Properties
    public Genre Genre { get; set; } = null!;

    public Company Developer { get; set; } = null!;

    public Company Publisher { get; set; } = null!;

    public GameProfile? Profile { get; set; }

    public ICollection<GamePlatform> GamePlatforms { get; set; }
        = new List<GamePlatform>();

    public ICollection<SystemRequirement> SystemRequirements { get; set; }
        = new List<SystemRequirement>();

    // Audit Properties
    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}