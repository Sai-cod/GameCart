
namespace GameCart.DTOs.Game;

public class GameDto
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly ReleaseDate { get; set; }

    // Game Profile
    public string? LogoUrl { get; set; }
    public decimal? Price { get; set; }

    // Genre
    public int GenreId { get; set; }
    public string GenreName { get; set; } = null!;

    // Developer
    public int DeveloperId { get; set; }
    public string DeveloperName { get; set; } = null!;

    // Publisher
    public int PublisherId { get; set; }
    public string PublisherName { get; set; } = null!;

    // Audit properties
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
