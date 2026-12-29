
using GameCart.DTO.Genre;
using GameCart.DTOs.Common;
using GameCart.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameCart.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GenresController(IGenreService genreService) : ControllerBase
{
    // GET: api/genres
    [HttpGet]
    public async Task<ActionResult<PagedResponseDto<GenreDto>>> GetGenres(
        int page = 1,
        int pageSize = 10,
        string? search = null,
        string sortBy = "name",
        bool descending = false)
    {
        var genres = await genreService.GetGenresAsync(
            page,
            pageSize,
            search,
            sortBy,
            descending);

        return Ok(genres);
    }

    // GET: api/genres/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GenreDto>> GetGenreById(int id)
    {
        var genre = await genreService.GetGenreByIdAsync(id);

        return Ok(genre);
    }

    // POST: api/genres
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<GenreDto>> CreateGenre(
        CreateGenreDto createGenreDto)
    {
        var genre = await genreService.CreateGenreAsync(createGenreDto);

        return CreatedAtAction(
            nameof(GetGenreById),
            new { id = genre.Id },
            genre);
    }

    // PUT: api/genres/1
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateGenre(
        int id,
        UpdateGenreDto updateGenreDto)
    {
        await genreService.UpdateGenreAsync(id, updateGenreDto);

        return NoContent();
    }

    // DELETE: api/genres/1
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteGenre(int id)
    {
        await genreService.DeleteGenreAsync(id);

        return NoContent();
    }
}
