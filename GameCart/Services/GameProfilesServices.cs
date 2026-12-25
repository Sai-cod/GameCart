using GameCart.Data;
using GameCart.DTOs.Common;
using GameCart.DTOs.GameProfile;
using GameCart.Exceptions;
using GameCart.Models;
using GameCart.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Services;

public sealed class GameProfileService(GameCartContext context)
    : IGameProfileService
{
    public async Task<PagedResponseDto<GameProfileDto>> GetGameProfilesAsync(
        int page,
        int pageSize,
        string? search,
        string sortBy,
        bool descending)
    {
        // Validate pagination parameters
        if (page < 1)
            throw new InvalidRequestException(
                "Page must be greater than 0.");

        if (pageSize < 1 || pageSize > 100)
            throw new InvalidRequestException(
                "Page size must be between 1 and 100.");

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

        return new PagedResponseDto<GameProfileDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize),
            Data = gameProfiles
        };
    }

    public async Task<GameProfileDto> GetGameProfileByIdAsync(int gameId)
    {
        if (gameId <= 0)
            throw new InvalidRequestException("Invalid game ID.");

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
            throw new ResourceNotFoundException(
                "Game profile not found.");

        return gameProfile;
    }

    public async Task<GameProfileDto> CreateGameProfileAsync(
        CreateGameProfileDto createGameProfileDto)
    {
        // Check whether the game exists
        bool gameExists = await context.Games
            .AnyAsync(game => game.Id == createGameProfileDto.GameId);

        if (!gameExists)
            throw new ResourceNotFoundException("Game not found.");

        // Check whether the game already has a profile
        bool profileExists = await context.GameProfiles
            .AnyAsync(profile =>
                profile.GameId == createGameProfileDto.GameId);

        if (profileExists)
            throw new ResourceConflictException(
                "This game already has a profile.");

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

        return new GameProfileDto
        {
            GameId = gameProfile.GameId,
            LogoUrl = gameProfile.LogoUrl,
            ShortDescription = gameProfile.ShortDescription,
            Description = gameProfile.Description,
            Price = gameProfile.Price
        };
    }

    public async Task UpdateGameProfileAsync(
        int gameId,
        UpdateGameProfileDto updateGameProfileDto)
    {
        if (gameId <= 0)
            throw new InvalidRequestException("Invalid game ID.");

        var gameProfile = await context.GameProfiles
            .FindAsync(gameId);

        if (gameProfile is null)
            throw new ResourceNotFoundException(
                "Game profile not found.");

        gameProfile.LogoUrl = updateGameProfileDto.LogoUrl;
        gameProfile.ShortDescription =
            updateGameProfileDto.ShortDescription;
        gameProfile.Description = updateGameProfileDto.Description;
        gameProfile.Price = updateGameProfileDto.Price;

        await context.SaveChangesAsync();
    }

    public async Task DeleteGameProfileAsync(int gameId)
    {
        if (gameId <= 0)
            throw new InvalidRequestException("Invalid game ID.");

        var gameProfile = await context.GameProfiles
            .FindAsync(gameId);

        if (gameProfile is null)
            throw new ResourceNotFoundException(
                "Game profile not found.");

        context.GameProfiles.Remove(gameProfile);

        await context.SaveChangesAsync();
    }
}