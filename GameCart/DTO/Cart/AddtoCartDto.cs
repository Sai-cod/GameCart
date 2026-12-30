using System.ComponentModel.DataAnnotations;

namespace GameCart.DTOs.Cart;

public class AddToCartDto
{
    [Required]
    public int GameId { get; set; }

    [Range(1, 10)]
    public int Quantity { get; set; } = 1;
}