
using GameCart.DTO.Genre;
using GameCart.DTOs.Common;

namespace GameCart.Services.Interfaces;

public interface IGenreService
{
    Task<PagedResponseDto<GenreDto>> GetGenresAsync(
        int page,
        int pageSize,
        string? search,
        string sortBy,
        bool descending);

    Task<GenreDto> GetGenreByIdAsync(int id);

    Task<GenreDto> CreateGenreAsync(
        CreateGenreDto createGenreDto);

    Task UpdateGenreAsync(
        int id,
        UpdateGenreDto updateGenreDto);

    Task DeleteGenreAsync(int id);
}
