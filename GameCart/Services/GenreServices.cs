
using GameCart.Data;
using GameCart.DTO.Genre;
using GameCart.DTOs.Common;
using GameCart.Exceptions;
using GameCart.Models;
using GameCart.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Services;

public sealed class GenreService(GameCartContext context) : IGenreService
{
    // GET ALL GENRES
    public async Task<PagedResponseDto<GenreDto>> GetGenresAsync(
        int page,
        int pageSize,
        string? search,
        string sortBy,
        bool descending)
    {
        // Validate pagination
        if (page < 1)
            throw new InvalidRequestException(
                "Page must be greater than 0.");

        if (pageSize < 1 || pageSize > 100)
            throw new InvalidRequestException(
                "Page size must be between 1 and 100.");

        // Start query
        IQueryable<Genre> query = context.Genres.AsNoTracking();

        // Search
        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchTerm = search.Trim();

            query = query.Where(genre =>
                genre.Name.Contains(searchTerm));
        }

        // Count before pagination
        int totalRecords = await query.CountAsync();

        // Sorting
        query = sortBy.Trim().ToLowerInvariant() switch
        {
            "name" => descending
                ? query.OrderByDescending(genre => genre.Name)
                    .ThenBy(genre => genre.Id)
                : query.OrderBy(genre => genre.Name)
                    .ThenBy(genre => genre.Id),

            "id" => descending
                ? query.OrderByDescending(genre => genre.Id)
                : query.OrderBy(genre => genre.Id),

            _ => query.OrderBy(genre => genre.Name)
                .ThenBy(genre => genre.Id)
        };

        // Pagination and DTO projection
        var genres = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(genre => new GenreDto
            {
                Id = genre.Id,
                Name = genre.Name
            })
            .ToListAsync();

        return new PagedResponseDto<GenreDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize),
            Data = genres
        };
    }

    // GET GENRE BY ID
    public async Task<GenreDto> GetGenreByIdAsync(int id)
    {
        if (id <= 0)
            throw new InvalidRequestException(
                "Invalid genre ID.");

        var genre = await context.Genres
            .AsNoTracking()
            .Where(genre => genre.Id == id)
            .Select(genre => new GenreDto
            {
                Id = genre.Id,
                Name = genre.Name
            })
            .FirstOrDefaultAsync();

        return genre ?? throw new ResourceNotFoundException(
            "Genre not found.");
    }

    // CREATE GENRE
    public async Task<GenreDto> CreateGenreAsync(
        CreateGenreDto createGenreDto)
    {
        string genreName = createGenreDto.Name.Trim();

        // Check duplicate genre name
        bool exists = await context.Genres
            .AnyAsync(genre =>
                genre.Name.ToLower() == genreName.ToLower());

        if (exists)
            throw new ResourceConflictException(
                "A genre with this name already exists.");

        var genre = new Genre
        {
            Name = genreName
        };

        context.Genres.Add(genre);

        await context.SaveChangesAsync();

        return new GenreDto
        {
            Id = genre.Id,
            Name = genre.Name
        };
    }

    // UPDATE GENRE
    public async Task UpdateGenreAsync(
        int id,
        UpdateGenreDto updateGenreDto)
    {
        if (id <= 0)
            throw new InvalidRequestException(
                "Invalid genre ID.");

        var genre = await context.Genres
            .FirstOrDefaultAsync(genre => genre.Id == id);

        if (genre == null)
            throw new ResourceNotFoundException(
                "Genre not found.");

        string genreName = updateGenreDto.Name.Trim();

        // Check duplicate name excluding current genre
        bool exists = await context.Genres
            .AnyAsync(g =>
                g.Id != id &&
                g.Name.ToLower() == genreName.ToLower());

        if (exists)
            throw new ResourceConflictException(
                "A genre with this name already exists.");

        genre.Name = genreName;

        await context.SaveChangesAsync();
    }

    // DELETE GENRE
    public async Task DeleteGenreAsync(int id)
    {
        if (id <= 0)
            throw new InvalidRequestException(
                "Invalid genre ID.");

        var genre = await context.Genres
            .FirstOrDefaultAsync(genre => genre.Id == id);

        if (genre == null)
            throw new ResourceNotFoundException(
                "Genre not found.");

        context.Genres.Remove(genre);

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            throw new ResourceConflictException(
                "This genre cannot be deleted because it is being used by one or more games.");
        }
    }
}
