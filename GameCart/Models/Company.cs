namespace GameCart.Models;

public class Company
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Website { get; set; }

    // Navigation Properties
    public ICollection<Game> DevelopedGames { get; set; } = new List<Game>();

    public ICollection<Game> PublishedGames { get; set; } = new List<Game>();
}