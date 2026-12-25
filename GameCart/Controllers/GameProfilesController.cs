using GameCart.Data;
using GameCart.DTOs.GameProfile;
using GameCart.DTOs.Common;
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
    public async Task<ActionResult<PagedResponseDto<GameProfileDto>>> GetGameProfiles(
        int page = 1,
        int pageSize = 10,
        string? search = null,
        string sortBy = "gameId",
        bool descending = false)
    {
        // Validate pagination parameters
        if (page < 1)
            return BadRequest("Page must be greater than 0.");

        if (pageSize < 1 || pageSize > 100)
            return BadRequest("Page size must be between 1 and 100.");

        // Base query
        IQueryable<GameProfile> query = context.GameProfiles
            .AsNoTracking();

        // Search by short description or description
        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchTerm = search.Trim();

            query = query.Where(profile =>
                (profile.ShortDescription != null &&
                 profile.ShortDescription.Contains(searchTerm))
                ||
                (profile.Description != null &&
                 profile.Description.Contains(searchTerm)));
        }

        // Get total records before pagination
        int totalRecords = await query.CountAsync();

        // Sorting
        IOrderedQueryable<GameProfile> orderedQuery =
            (sortBy ?? "gameId").Trim().ToLowerInvariant() switch
            {
                "gameid" => descending
                    ? query.OrderByDescending(profile => profile.GameId)
                    : query.OrderBy(profile => profile.GameId),

                "price" => descending
                    ? query.OrderByDescending(profile => profile.Price)
                    : query.OrderBy(profile => profile.Price),

                _ => descending
                    ? query.OrderByDescending(profile => profile.GameId)
                    : query.OrderBy(profile => profile.GameId)
            };

        // Secondary sorting for consistent results
        orderedQuery = orderedQuery.ThenBy(profile => profile.GameId);

        // Pagination and DTO projection
        var gameProfiles = await orderedQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(profile => new GameProfileDto
            {
                GameId = profile.GameId,
                LogoUrl = profile.LogoUrl,
                ShortDescription = profile.ShortDescription,
                Description = profile.Description,
                Price = profile.Price
            })
            .ToListAsync();

        // Prepare paginated response
        var response = new PagedResponseDto<GameProfileDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize),
            Data = gameProfiles
        };

        return Ok(response);
    }

    // GET: api/gameprofiles/1
    [HttpGet("{gameId:int}")]
    public async Task<ActionResult<GameProfileDto>> GetGameProfile(int gameId)
    {
        if (gameId <= 0)
            return BadRequest("Invalid game ID.");

        var gameProfile = await context.GameProfiles
            .AsNoTracking()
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
    [HttpPut("{gameId:int}")]
    public async Task<IActionResult> UpdateGameProfile(
        int gameId,
        UpdateGameProfileDto updateGameProfileDto)
    {
        if (gameId <= 0)
            return BadRequest("Invalid game ID.");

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
    [HttpDelete("{gameId:int}")]
    public async Task<IActionResult> DeleteGameProfile(int gameId)
    {
        if (gameId <= 0)
            return BadRequest("Invalid game ID.");

        var gameProfile = await context.GameProfiles.FindAsync(gameId);

        if (gameProfile is null)
            return NotFound();

        context.GameProfiles.Remove(gameProfile);

        await context.SaveChangesAsync();

        return NoContent();
    }
}