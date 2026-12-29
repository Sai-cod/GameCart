
using GameCart.Data;
using GameCart.DTOs.Common;
using GameCart.DTOs.Game;
using GameCart.Exceptions;
using GameCart.Models;
using GameCart.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Services;

public sealed class GameService(GameCartContext context) : IGameService
{
    // GET ALL GAMES
    public async Task<PagedResponseDto<GameDto>> GetGamesAsync(
        int page,
        int pageSize,
        string? search,
        int? genreId,
        int? developerId,
        int? publisherId,
        string sortBy,
        bool descending)
    {
        // Validate pagination
        if (page < 1)
            throw new InvalidRequestException(
                "Page must be greater than 0.");

        if (pageSize < 1 || pageSize > 100)
            throw new InvalidRequestException(
                "PageSize must be between 1 and 100.");

        // Start query
        IQueryable<Game> query = context.Games.AsNoTracking();

        // Search by Game Name, Developer Name or Publisher Name
        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTerm = search.Trim();

            query = query.Where(game =>
                game.Name.Contains(searchTerm) ||
                game.Developer.Name.Contains(searchTerm) ||
                game.Publisher.Name.Contains(searchTerm));
        }

        // Filter by Genre
        if (genreId.HasValue)
        {
            query = query.Where(game =>
                game.GenreId == genreId.Value);
        }

        // Filter by Developer
        if (developerId.HasValue)
        {
            query = query.Where(game =>
                game.DeveloperId == developerId.Value);
        }

        // Filter by Publisher
        if (publisherId.HasValue)
        {
            query = query.Where(game =>
                game.PublisherId == publisherId.Value);
        }

        // Count records before pagination
        var totalRecords = await query.CountAsync();

        // Sorting
        IOrderedQueryable<Game> orderedQuery =
            sortBy.ToLowerInvariant() switch
            {
                "id" => descending
                    ? query.OrderByDescending(game => game.Id)
                    : query.OrderBy(game => game.Id),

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

        // Stable ordering for pagination
        if (!string.Equals(sortBy, "id", StringComparison.OrdinalIgnoreCase))
        {
            orderedQuery = orderedQuery.ThenBy(game => game.Id);
        }

        // Pagination and DTO projection
        var games = await orderedQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(game => new GameDto
            {
                Id = game.Id,
                Name = game.Name,
                ReleaseDate = game.ReleaseDate,

                // Game Profile
                LogoUrl = game.Profile != null
                    ? game.Profile.LogoUrl
                    : null,

                Price = game.Profile != null
                    ? game.Profile.Price
                    : null,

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

        return new PagedResponseDto<GameDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                (double)totalRecords / pageSize),
            Data = games
        };
    }

    // GET GAME BY ID
    public async Task<GameDto> GetGameByIdAsync(int id)
    {
        // Validate ID
        if (id <= 0)
            throw new InvalidRequestException(
                "Game ID must be greater than 0.");

        // Fetch game and project to DTO
        var game = await context.Games
            .AsNoTracking()
            .Where(game => game.Id == id)
            .Select(game => new GameDto
            {
                Id = game.Id,
                Name = game.Name,
                ReleaseDate = game.ReleaseDate,

                // Game Profile
                LogoUrl = game.Profile != null
                    ? game.Profile.LogoUrl
                    : null,

                Price = game.Profile != null
                    ? game.Profile.Price
                    : null,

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

        // Handle not found
        return game ?? throw new ResourceNotFoundException(
            $"Game with ID {id} was not found.");
    }

    // CREATE GAME
    public async Task<GameDto> CreateGameAsync(
        CreateGameDto createGameDto)
    {
        // Validate Genre
        var genreExists = await context.Genres
            .AnyAsync(genre => genre.Id == createGameDto.GenreId);

        if (!genreExists)
            throw new InvalidRequestException("Invalid Genre ID.");

        // Validate Developer
        var developerExists = await context.Companies
            .AnyAsync(company => company.Id == createGameDto.DeveloperId);

        if (!developerExists)
            throw new InvalidRequestException("Invalid Developer ID.");

        // Validate Publisher
        var publisherExists = await context.Companies
            .AnyAsync(company => company.Id == createGameDto.PublisherId);

        if (!publisherExists)
            throw new InvalidRequestException("Invalid Publisher ID.");

        // Create entity
        var game = new Game
        {
            Name = createGameDto.Name,
            ReleaseDate = createGameDto.ReleaseDate,

            GenreId = createGameDto.GenreId,
            DeveloperId = createGameDto.DeveloperId,
            PublisherId = createGameDto.PublisherId,

            CreatedAt = DateTime.UtcNow
        };

        context.Games.Add(game);

        await context.SaveChangesAsync();

        // Retrieve created game as DTO
        return await GetGameByIdAsync(game.Id);
    }

    // UPDATE GAME
    public async Task UpdateGameAsync(
        int id,
        UpdateGameDto updateGameDto)
    {
        if (id <= 0)
            throw new InvalidRequestException(
                "Game ID must be greater than 0.");

        var game = await context.Games
            .FirstOrDefaultAsync(game => game.Id == id);

        if (game is null)
            throw new ResourceNotFoundException(
                $"Game with ID {id} was not found.");

        // Validate Genre
        var genreExists = await context.Genres
            .AnyAsync(genre => genre.Id == updateGameDto.GenreId);

        if (!genreExists)
            throw new InvalidRequestException("Invalid Genre ID.");

        // Validate Developer
        var developerExists = await context.Companies
            .AnyAsync(company => company.Id == updateGameDto.DeveloperId);

        if (!developerExists)
            throw new InvalidRequestException("Invalid Developer ID.");

        // Validate Publisher
        var publisherExists = await context.Companies
            .AnyAsync(company => company.Id == updateGameDto.PublisherId);

        if (!publisherExists)
            throw new InvalidRequestException("Invalid Publisher ID.");

        // Update properties
        game.Name = updateGameDto.Name;
        game.ReleaseDate = updateGameDto.ReleaseDate;

        game.GenreId = updateGameDto.GenreId;
        game.DeveloperId = updateGameDto.DeveloperId;
        game.PublisherId = updateGameDto.PublisherId;

        game.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();
    }

    // DELETE GAME
    public async Task DeleteGameAsync(int id)
    {
        if (id <= 0)
            throw new InvalidRequestException(
                "Game ID must be greater than 0.");

        var game = await context.Games
            .FirstOrDefaultAsync(game => game.Id == id);

        if (game is null)
            throw new ResourceNotFoundException(
                $"Game with ID {id} was not found.");

        context.Games.Remove(game);

        await context.SaveChangesAsync();
    }
}
