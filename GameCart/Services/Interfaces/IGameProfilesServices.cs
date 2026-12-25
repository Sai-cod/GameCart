using GameCart.DTOs.Common;
using GameCart.DTOs.GameProfile;

namespace GameCart.Services.Interfaces;

public interface IGameProfileService
{
    Task<PagedResponseDto<GameProfileDto>> GetGameProfilesAsync(
        int page,
        int pageSize,
        string? search,
        string sortBy,
        bool descending);

    Task<GameProfileDto> GetGameProfileByIdAsync(int gameId);

    Task<GameProfileDto> CreateGameProfileAsync(
        CreateGameProfileDto createGameProfileDto);

    Task UpdateGameProfileAsync(
        int gameId,
        UpdateGameProfileDto updateGameProfileDto);

    Task DeleteGameProfileAsync(int gameId);
}