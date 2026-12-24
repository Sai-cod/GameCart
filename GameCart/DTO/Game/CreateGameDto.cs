namespace GameCart.DTOs.Game;

public class CreateGameDto
{
    public string Name { get; set; } = null!;

    public DateOnly ReleaseDate { get; set; }

    public int GenreId { get; set; }

    public int DeveloperId { get; set; }

    public int PublisherId { get; set; }
}