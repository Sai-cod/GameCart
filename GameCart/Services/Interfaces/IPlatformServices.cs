using GameCart.DTOs.Common;
using GameCart.DTOs.Platform;

namespace GameCart.Services.Interfaces;

public interface IPlatformService
{
    Task<PagedResponseDto<PlatformDto>> GetPlatformsAsync(
        int page,
        int pageSize,
        string? search,
        string sortBy,
        bool descending);

    Task<PlatformDto> GetPlatformByIdAsync(int id);

    Task<PlatformDto> CreatePlatformAsync(
        CreatePlatformDto createPlatformDto);

    Task UpdatePlatformAsync(
        int id,
        UpdatePlatformDto updatePlatformDto);

    Task DeletePlatformAsync(int id);
}