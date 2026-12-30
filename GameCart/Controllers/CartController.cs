using System.Security.Claims;
using GameCart.DTOs.Cart;
using GameCart.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameCart.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize(Roles = "Customer")]
public class CartController(ICartService cartService) : ControllerBase
{
    private string CustomerId =>
        User.FindFirstValue("sub")
        ?? throw new UnauthorizedAccessException(
            "Customer ID not found in authentication token.");

    // GET: api/cart
    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var cart = await cartService.GetCartAsync(CustomerId);
        return Ok(cart);
    }

    // POST: api/cart
    [HttpPost]
    public async Task<IActionResult> AddToCart(AddToCartDto request)
    {
        var cartItem = await cartService.AddToCartAsync(
            CustomerId,
            request);

        return Ok(cartItem);
    }

    // PUT: api/cart/{cartItemId}
    [HttpPut("{cartItemId:int}")]
    public async Task<IActionResult> UpdateQuantity(
        int cartItemId,
        [FromBody] int quantity)
    {
        var updatedItem = await cartService.UpdateQuantityAsync(
            CustomerId,
            cartItemId,
            quantity);

        if (updatedItem is null)
            return NotFound(new { message = "Cart item not found." });

        return Ok(updatedItem);
    }

    // DELETE: api/cart/{cartItemId}
    [HttpDelete("{cartItemId:int}")]
    public async Task<IActionResult> RemoveItem(int cartItemId)
    {
        var removed = await cartService.RemoveItemAsync(
            CustomerId,
            cartItemId);

        if (!removed)
            return NotFound(new { message = "Cart item not found." });

        return NoContent();
    }
}