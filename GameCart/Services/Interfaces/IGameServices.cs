
using GameCart.DTOs.Common;
using GameCart.DTOs.Game;

namespace GameCart.Services.Interfaces;

public interface IGameService
{
    // Get all games with pagination, filtering and sorting
    Task<PagedResponseDto<GameDto>> GetGamesAsync(
        int page,
        int pageSize,
        string? search,
        int? genreId,
        int? developerId,
        int? publisherId,
        string sortBy,
        bool descending);

    // Get game by ID
    Task<GameDto> GetGameByIdAsync(int id);

    // Create a new game
    Task<GameDto> CreateGameAsync(
        CreateGameDto createGameDto);

    // Update an existing game
    Task UpdateGameAsync(
        int id,
        UpdateGameDto updateGameDto);

    // Delete a game
    Task DeleteGameAsync(int id);
}
