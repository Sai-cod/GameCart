
using GameCart.Data;
using GameCart.DTO.Genre;
using GameCart.DTOs.Common;
using GameCart.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GenresController(GameCartContext context) : ControllerBase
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
        if (page < 1)
            return BadRequest("Page must be greater than 0.");

        if (pageSize < 1 || pageSize > 100)
            return BadRequest("Page size must be between 1 and 100.");

        IQueryable<Genre> query = context.Genres.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchTerm = search.Trim();

            query = query.Where(g => g.Name.Contains(searchTerm));
        }

        int totalRecords = await query.CountAsync();

        query = sortBy.Trim().ToLowerInvariant() switch
        {
            "name" => descending
                ? query.OrderByDescending(g => g.Name).ThenBy(g => g.Id)
                : query.OrderBy(g => g.Name).ThenBy(g => g.Id),

            "id" => descending
                ? query.OrderByDescending(g => g.Id)
                : query.OrderBy(g => g.Id),

            _ => query.OrderBy(g => g.Name).ThenBy(g => g.Id)
        };

        var genres = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(g => new GenreDto
            {
                Id = g.Id,
                Name = g.Name
            })
            .ToListAsync();

        var response = new PagedResponseDto<GenreDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize),
            Data = genres
        };

        return Ok(response);
    }


    // GET: api/genres/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GenreDto>> GetGenreById(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid genre ID.");

        var genre = await context.Genres
            .AsNoTracking()
            .Where(genre => genre.Id == id)
            .Select(genre => new GenreDto
            {
                Id = genre.Id,
                Name = genre.Name
            })
            .FirstOrDefaultAsync();

        if (genre == null)
            return NotFound("Genre not found.");

        return Ok(genre);
    }

    // POST: api/genres
    [HttpPost]
    public async Task<ActionResult<GenreDto>> CreateGenre(
        CreateGenreDto createGenreDto)
    {
        string genreName = createGenreDto.Name.Trim();

        bool exists = await context.Genres
            .AnyAsync(genre =>
                genre.Name.ToLower() == genreName.ToLower());

        if (exists)
            return Conflict("A genre with this name already exists.");

        var genre = new Genre
        {
            Name = genreName
        };

        context.Genres.Add(genre);

        await context.SaveChangesAsync();

        var genreDto = new GenreDto
        {
            Id = genre.Id,
            Name = genre.Name
        };

        return CreatedAtAction(
            nameof(GetGenreById),
            new { id = genre.Id },
            genreDto
        );
    }

    // PUT: api/genres/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateGenre(
        int id,
        UpdateGenreDto updateGenreDto)
    {
        if (id <= 0)
            return BadRequest("Invalid genre ID.");

        var genre = await context.Genres
            .FirstOrDefaultAsync(genre => genre.Id == id);

        if (genre == null)
            return NotFound("Genre not found.");

        string genreName = updateGenreDto.Name.Trim();

        bool exists = await context.Genres
            .AnyAsync(g =>
                g.Id != id &&
                g.Name.ToLower() == genreName.ToLower());

        if (exists)
            return Conflict("A genre with this name already exists.");

        genre.Name = genreName;

        await context.SaveChangesAsync();

        return NoContent();
    }

    //Debugging
    [HttpGet("debug")]
    public async Task<IActionResult> DebugGenres()
    {
        var genres = await context.Genres
            .AsNoTracking()
            .ToListAsync();

        return Ok(genres);
    }

    // DELETE: api/genres/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteGenre(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid genre ID.");

        var genre = await context.Genres
            .FirstOrDefaultAsync(genre => genre.Id == id);

        if (genre == null)
            return NotFound("Genre not found.");

        context.Genres.Remove(genre);

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict(
                "This genre cannot be deleted because it is being used by one or more games.");
        }

        return NoContent();
    }
}
