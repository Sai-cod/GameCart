using GameCart.Data;
using GameCart.DTOs.Cart;
using GameCart.Models;
using GameCart.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Services;

public sealed class CartService(GameCartContext context) : ICartService
{
    public async Task<IReadOnlyList<CartItemDto>> GetCartAsync(
        string customerId)
    {
        return await context.CartItems
            .AsNoTracking()
            .Where(item => item.CustomerId == customerId)
            .OrderByDescending(item => item.AddedAt)
            .Select(item => new CartItemDto
            {
                Id = item.Id,
                GameId = item.GameId,
                GameName = item.Game.Name,
                LogoUrl = item.Game.Profile != null
                    ? item.Game.Profile.LogoUrl
                    : null,
                UnitPrice = item.Game.Profile != null
                    ? item.Game.Profile.Price
                    : 0,
                Quantity = item.Quantity,
                AddedAt = item.AddedAt
            })
            .ToListAsync();
    }

    public async Task<CartItemDto> AddToCartAsync(
        string customerId,
        AddToCartDto request)
    {
        var game = await context.Games
            .Include(game => game.Profile)
            .FirstOrDefaultAsync(game => game.Id == request.GameId);

        if (game is null)
            throw new KeyNotFoundException("Game not found.");

        var existingItem = await context.CartItems
            .FirstOrDefaultAsync(item =>
                item.CustomerId == customerId &&
                item.GameId == request.GameId);

        if (existingItem is not null)
        {
            if (existingItem.Quantity + request.Quantity > 10)
                throw new InvalidOperationException(
                    "Maximum cart quantity is 10 per game.");

            existingItem.Quantity += request.Quantity;
        }
        else
        {
            var cartItem = new CartItem
            {
                CustomerId = customerId,
                GameId = request.GameId,
                Quantity = request.Quantity
            };

            context.CartItems.Add(cartItem);
            existingItem = cartItem;
        }

        await context.SaveChangesAsync();

        return new CartItemDto
        {
            Id = existingItem.Id,
            GameId = game.Id,
            GameName = game.Name,
            LogoUrl = game.Profile?.LogoUrl,
            UnitPrice = game.Profile?.Price ?? 0,
            Quantity = existingItem.Quantity,
            AddedAt = existingItem.AddedAt
        };
    }

    public async Task<CartItemDto?> UpdateQuantityAsync(
        string customerId,
        int cartItemId,
        int quantity)
    {
        if (quantity < 1 || quantity > 10)
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be between 1 and 10.");

        var cartItem = await context.CartItems
            .Include(item => item.Game)
                .ThenInclude(game => game.Profile)
            .FirstOrDefaultAsync(item =>
                item.Id == cartItemId &&
                item.CustomerId == customerId);

        if (cartItem is null)
            return null;

        cartItem.Quantity = quantity;

        await context.SaveChangesAsync();

        return new CartItemDto
        {
            Id = cartItem.Id,
            GameId = cartItem.GameId,
            GameName = cartItem.Game.Name,
            LogoUrl = cartItem.Game.Profile?.LogoUrl,
            UnitPrice = cartItem.Game.Profile?.Price ?? 0,
            Quantity = cartItem.Quantity,
            AddedAt = cartItem.AddedAt
        };
    }

    public async Task<bool> RemoveItemAsync(
        string customerId,
        int cartItemId)
    {
        var cartItem = await context.CartItems
            .FirstOrDefaultAsync(item =>
                item.Id == cartItemId &&
                item.CustomerId == customerId);

        if (cartItem is null)
            return false;

        context.CartItems.Remove(cartItem);

        await context.SaveChangesAsync();

        return true;
    }
}