namespace GameCart.DTOs.Cart;

public class CartItemDto
{
    public int Id { get; set; }

    public int GameId { get; set; }

    public string GameName { get; set; } = string.Empty;

    public string? LogoUrl { get; set; }

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal TotalPrice => UnitPrice * Quantity;

    public DateTime AddedAt { get; set; }
}