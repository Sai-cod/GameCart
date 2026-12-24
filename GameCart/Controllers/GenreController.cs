using GameCart.Data;
using GameCart.DTO.Genre;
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
    public async Task<ActionResult<IEnumerable<GenreDto>>> GetGenres()
    {
        var genres = await context.Genres
            .Select(g => new GenreDto
            {
                Id = g.Id,
                Name = g.Name
            })
            .ToListAsync();

        return Ok(genres);
    }

    // GET: api/genres/1
    [HttpGet("{id}")]
    public async Task<ActionResult<GenreDto>> GetGenreById(int id)
    {
        var genre = await context.Genres
            .Where(g => g.Id == id)
            .Select(g => new GenreDto
            {
                Id = g.Id,
                Name = g.Name
            })
            .FirstOrDefaultAsync();

        if (genre == null)
        {
            return NotFound();
        }

        return Ok(genre);
    }

    // POST: api/genres
    [HttpPost]
    public async Task<ActionResult<GenreDto>> CreateGenre(
        CreateGenreDto createGenreDto)
    {
        var genre = new Genre
        {
            Name = createGenreDto.Name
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
            genreDto);
    }

    // PUT: api/genres/1
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGenre(
        int id,
        UpdateGenreDto updateGenreDto)
    {
        var genre = await context.Genres.FindAsync(id);

        if (genre == null)
        {
            return NotFound();
        }

        genre.Name = updateGenreDto.Name;

        await context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/genres/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGenre(int id)
    {
        var genre = await context.Genres.FindAsync(id);

        if (genre == null)
        {
            return NotFound();
        }

        bool hasGames = await context.Games
            .AnyAsync(g => g.GenreId == id);

        if (hasGames)
        {
            return Conflict("Cannot delete this genre because games are associated with it.");
        }

        context.Genres.Remove(genre);

        await context.SaveChangesAsync();

        return NoContent();
    }
}