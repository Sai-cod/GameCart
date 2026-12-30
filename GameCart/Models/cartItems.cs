
namespace GameCart.Models;

public class CartItem
{
    public int Id { get; set; }

    public string CustomerId { get; set; } = null!;

    public int GameId { get; set; }

    public int Quantity { get; set; } = 1;

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Customer Customer { get; set; } = null!;

    public Game Game { get; set; } = null!;
}
    