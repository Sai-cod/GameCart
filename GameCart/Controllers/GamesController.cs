
using GameCart.Data;
using GameCart.DTOs.Game;
using GameCart.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GameCart.DTOs.Common;
namespace GameCart.Controllers;
using GameCart.Exceptions;

[Route("api/[controller]")]
[ApiController]
public class GamesController(GameCartContext context) : ControllerBase
{

    // GET: api/games

    [HttpGet]
    public async Task<ActionResult<PagedResponseDto<GameDto>>> GetGames(
        int page = 1,
        int pageSize = 10,
        string? search = null,
        int? genreId = null,
        int? developerId = null,
        string sortBy = "name",
        bool descending = false)
    {
        // 1. Validate pagination parameters
        if (page < 1)
            return BadRequest("Page must be greater than 0.");

        if (pageSize < 1 || pageSize > 100)
            return BadRequest("PageSize must be between 1 and 100.");

        // 2. Start with all games
        IQueryable<Game> query = context.Games.AsNoTracking();

        // 3. Filtering
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(game =>
                game.Name.Contains(search));
        }

        if (genreId.HasValue)
        {
            query = query.Where(game =>
                game.GenreId == genreId.Value);
        }

        if (developerId.HasValue)
        {
            query = query.Where(game =>
                game.DeveloperId == developerId.Value);
        }

        // 4. Count matching records before pagination
        var totalRecords = await query.CountAsync();

        // 5. Sorting
        IOrderedQueryable<Game> orderedQuery =
            sortBy.ToLowerInvariant() switch
            {
                "name" => descending
                    ? query.OrderByDescending(game => game.Name)
                    : query.OrderBy(game => game.Name),

                "releasedate" => descending
                    ? query.OrderByDescending(game => game.ReleaseDate)
                    : query.OrderBy(game => game.ReleaseDate),

                "createdat" => descending
                    ? query.OrderByDescending(game => game.CreatedAt)
                    : query.OrderBy(game => game.CreatedAt),

                _ => query.OrderBy(game => game.Id)
            };

        // Ensure consistent ordering when values are equal
        orderedQuery = orderedQuery.ThenBy(game => game.Id);

        // 6. Pagination and projection
        var games = await orderedQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(game => new GameDto
            {
                Id = game.Id,
                Name = game.Name,
                ReleaseDate = game.ReleaseDate,

                // Genre
                GenreId = game.GenreId,
                GenreName = game.Genre.Name,

                // Developer
                DeveloperId = game.DeveloperId,
                DeveloperName = game.Developer.Name,

                // Publisher
                PublisherId = game.PublisherId,
                PublisherName = game.Publisher.Name,

                // Audit properties
                CreatedAt = game.CreatedAt,
                UpdatedAt = game.UpdatedAt
            })
            .ToListAsync();

        // 7. Build paginated response
        var response = new PagedResponseDto<GameDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                (double)totalRecords / pageSize),
            Data = games
        };

        return Ok(response);
    }



    // GET: api/games/1

    [HttpGet("{id}")]
    public async Task<ActionResult<GameDto>> GetGameById(int id)
    {
        // 1. Validate ID
        if (id <= 0)
            return BadRequest("Game ID must be greater than 0.");

        // 2. Retrieve game and project into GameDto
        var game = await context.Games
            .AsNoTracking()
            .Where(game => game.Id == id)
            .Select(game => new GameDto
            {
                Id = game.Id,
                Name = game.Name,
                ReleaseDate = game.ReleaseDate,

                // Genre
                GenreId = game.GenreId,
                GenreName = game.Genre.Name,

                // Developer
                DeveloperId = game.DeveloperId,
                DeveloperName = game.Developer.Name,

                // Publisher
                PublisherId = game.PublisherId,
                PublisherName = game.Publisher.Name,

                // Audit properties
                CreatedAt = game.CreatedAt,
                UpdatedAt = game.UpdatedAt
            })
            .FirstOrDefaultAsync();

        // 3. Check whether game exists
        if (game == null)
            return NotFound($"Game with ID {id} was not found.");

        // 4. Return game
        return Ok(game);
    }



    // POST: api/games

    // POST: api/games
    [HttpPost]
    public async Task<ActionResult<GameDto>> CreateGame(
        CreateGameDto createGameDto)
    {
        // 1. Check whether Genre exists
        var genreExists = await context.Genres
            .AnyAsync(genre => genre.Id == createGameDto.GenreId);

        if (!genreExists)
            return BadRequest("Invalid Genre ID.");

        // 2. Check whether Developer exists
        var developerExists = await context.Companies
            .AnyAsync(company => company.Id == createGameDto.DeveloperId);

        if (!developerExists)
            return BadRequest("Invalid Developer ID.");

        // 3. Check whether Publisher exists
        var publisherExists = await context.Companies
            .AnyAsync(company => company.Id == createGameDto.PublisherId);

        if (!publisherExists)
            return BadRequest("Invalid Publisher ID.");

        // 4. Create Game entity
        var game = new Game
        {
            Name = createGameDto.Name,
            ReleaseDate = createGameDto.ReleaseDate,

            GenreId = createGameDto.GenreId,
            DeveloperId = createGameDto.DeveloperId,
            PublisherId = createGameDto.PublisherId,

            CreatedAt = DateTime.UtcNow
        };

        // 5. Add Game to DbContext
        context.Games.Add(game);

        // 6. Save changes to database
        await context.SaveChangesAsync();

        // 7. Retrieve created Game as GameDto
        var gameDto = await context.Games
            .AsNoTracking()
            .Where(g => g.Id == game.Id)
            .Select(g => new GameDto
            {
                Id = g.Id,
                Name = g.Name,
                ReleaseDate = g.ReleaseDate,

                // Genre
                GenreId = g.GenreId,
                GenreName = g.Genre.Name,

                // Developer
                DeveloperId = g.DeveloperId,
                DeveloperName = g.Developer.Name,

                // Publisher
                PublisherId = g.PublisherId,
                PublisherName = g.Publisher.Name,

                // Audit properties
                CreatedAt = g.CreatedAt,
                UpdatedAt = g.UpdatedAt
            })
            .FirstAsync();

        // 8. Return 201 Created
        return CreatedAtAction(
            nameof(GetGameById),
            new { id = game.Id },
            gameDto
        );
    }



    // PUT: api/games/1
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGame(
    int id,
    UpdateGameDto updateGameDto)
    {
        // 1. Validate ID
        if (id <= 0)
            return BadRequest("Game ID must be greater than 0.");

        // 2. Find the existing game
        var game = await context.Games
            .FirstOrDefaultAsync(game => game.Id == id);

        if (game is null)
            return NotFound($"Game with ID {id} was not found.");

        // 3. Validate Genre
        var genreExists = await context.Genres
            .AnyAsync(genre => genre.Id == updateGameDto.GenreId);

        if (!genreExists)
            return BadRequest("Invalid Genre ID.");

        // 4. Validate Developer
        var developerExists = await context.Companies
            .AnyAsync(company => company.Id == updateGameDto.DeveloperId);

        if (!developerExists)
            return BadRequest("Invalid Developer ID.");

        // 5. Validate Publisher
        var publisherExists = await context.Companies
            .AnyAsync(company => company.Id == updateGameDto.PublisherId);

        if (!publisherExists)
            return BadRequest("Invalid Publisher ID.");

        // 6. Update properties
        game.Name = updateGameDto.Name;
        game.ReleaseDate = updateGameDto.ReleaseDate;

        game.GenreId = updateGameDto.GenreId;
        game.DeveloperId = updateGameDto.DeveloperId;
        game.PublisherId = updateGameDto.PublisherId;

        game.UpdatedAt = DateTime.UtcNow;

        // 7. Save changes
        await context.SaveChangesAsync();

        // 8. Return success
        return NoContent();
    }

    // DELETE: api/games/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGame(int id)
    {
        // 1. Validate ID
        if (id <= 0)
            return BadRequest("Game ID must be greater than 0.");

        // 2. Find the game
        var game = await context.Games
            .FirstOrDefaultAsync(game => game.Id == id);

        if (game is null)
            return NotFound($"Game with ID {id} was not found.");

        // 3. Remove the game
        context.Games.Remove(game);

        // 4. Save changes
        await context.SaveChangesAsync();

        // 5. Return success
        return NoContent();
    }

    [HttpGet("test-exception")]
    public IActionResult TestException()
    {
      throw new Exception("Testing global exception handling");
    }

    [HttpGet("test-not-found")]
    public IActionResult TestNotFound()
    {
        throw new ResourceNotFoundException(
            "Game with ID 100 was not found.");
    }
}
