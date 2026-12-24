
using GameCart.Data;
using GameCart.DTOs.GameProfile;
using GameCart.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GameProfilesController(GameCartContext context) : ControllerBase
{
    // GET: api/gameprofiles
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GameProfileDto>>> GetGameProfiles()
    {
        var gameProfiles = await context.GameProfiles
            .Select(profile => new GameProfileDto
            {
                GameId = profile.GameId,
                LogoUrl = profile.LogoUrl,
                ShortDescription = profile.ShortDescription,
                Description = profile.Description,
                Price = profile.Price
            })
            .ToListAsync();

        return Ok(gameProfiles);
    }

    // GET: api/gameprofiles/1
    [HttpGet("{gameId}")]
    public async Task<ActionResult<GameProfileDto>> GetGameProfile(int gameId)
    {
        var gameProfile = await context.GameProfiles
            .Where(profile => profile.GameId == gameId)
            .Select(profile => new GameProfileDto
            {
                GameId = profile.GameId,
                LogoUrl = profile.LogoUrl,
                ShortDescription = profile.ShortDescription,
                Description = profile.Description,
                Price = profile.Price
            })
            .FirstOrDefaultAsync();

        if (gameProfile is null)
            return NotFound();

        return Ok(gameProfile);
    }

    // POST: api/gameprofiles
    [HttpPost]
    public async Task<ActionResult<GameProfileDto>> CreateGameProfile(
        CreateGameProfileDto createGameProfileDto)
    {
        // Check whether the game exists
        var gameExists = await context.Games
            .AnyAsync(game => game.Id == createGameProfileDto.GameId);

        if (!gameExists)
            return NotFound("Game not found.");

        // Check whether the game already has a profile
        var profileExists = await context.GameProfiles
            .AnyAsync(profile => profile.GameId == createGameProfileDto.GameId);

        if (profileExists)
            return Conflict("This game already has a profile.");

        var gameProfile = new GameProfile
        {
            GameId = createGameProfileDto.GameId,
            LogoUrl = createGameProfileDto.LogoUrl,
            ShortDescription = createGameProfileDto.ShortDescription,
            Description = createGameProfileDto.Description,
            Price = createGameProfileDto.Price
        };

        context.GameProfiles.Add(gameProfile);

        await context.SaveChangesAsync();

        var gameProfileDto = new GameProfileDto
        {
            GameId = gameProfile.GameId,
            LogoUrl = gameProfile.LogoUrl,
            ShortDescription = gameProfile.ShortDescription,
            Description = gameProfile.Description,
            Price = gameProfile.Price
        };

        return CreatedAtAction(
            nameof(GetGameProfile),
            new { gameId = gameProfile.GameId },
            gameProfileDto);
    }

    // PUT: api/gameprofiles/1
    [HttpPut("{gameId}")]
    public async Task<IActionResult> UpdateGameProfile(
        int gameId,
        UpdateGameProfileDto updateGameProfileDto)
    {
        var gameProfile = await context.GameProfiles.FindAsync(gameId);

        if (gameProfile is null)
            return NotFound();

        gameProfile.LogoUrl = updateGameProfileDto.LogoUrl;
        gameProfile.ShortDescription = updateGameProfileDto.ShortDescription;
        gameProfile.Description = updateGameProfileDto.Description;
        gameProfile.Price = updateGameProfileDto.Price;

        await context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/gameprofiles/1
    [HttpDelete("{gameId}")]
    public async Task<IActionResult> DeleteGameProfile(int gameId)
    {
        var gameProfile = await context.GameProfiles.FindAsync(gameId);

        if (gameProfile is null)
            return NotFound();

        context.GameProfiles.Remove(gameProfile);

        await context.SaveChangesAsync();

        return NoContent();
    }
}
