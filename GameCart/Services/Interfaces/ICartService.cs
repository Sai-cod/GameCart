using GameCart.DTOs.Cart;

namespace GameCart.Services.Interfaces;

public interface ICartService
{
    Task<IReadOnlyList<CartItemDto>> GetCartAsync(string customerId);

    Task<CartItemDto> AddToCartAsync(
        string customerId,
        AddToCartDto request);

    Task<CartItemDto?> UpdateQuantityAsync(
        string customerId,
        int cartItemId,
        int quantity);

    Task<bool> RemoveItemAsync(
        string customerId,
        int cartItemId);
}