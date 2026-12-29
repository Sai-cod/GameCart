using GameCart.Data;
using GameCart.DTOs.Common;
using GameCart.DTOs.Platform;
using GameCart.Exceptions;
using GameCart.Models;
using GameCart.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Services;

public sealed class PlatformService(GameCartContext context)
    : IPlatformService
{
    public async Task<PagedResponseDto<PlatformDto>> GetPlatformsAsync(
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
        IQueryable<Platform> query = context.Platforms
            .AsNoTracking();

        // Search by platform name
        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchTerm = search.Trim();

            query = query.Where(platform =>
                platform.Name.Contains(searchTerm));
        }

        // Total records before pagination
        int totalRecords = await query.CountAsync();

        // Sorting
        IOrderedQueryable<Platform> orderedQuery =
            (sortBy ?? "name").Trim().ToLowerInvariant() switch
            {
                "id" => descending
                    ? query.OrderByDescending(platform => platform.Id)
                    : query.OrderBy(platform => platform.Id),

                "name" => descending
                    ? query.OrderByDescending(platform => platform.Name)
                    : query.OrderBy(platform => platform.Name),

                _ => descending
                    ? query.OrderByDescending(platform => platform.Name)
                    : query.OrderBy(platform => platform.Name)
            };

        // Secondary sorting
        orderedQuery = orderedQuery.ThenBy(platform => platform.Id);

        // Pagination and DTO projection
        var platforms = await orderedQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(platform => new PlatformDto
            {
                Id = platform.Id,
                Name = platform.Name
            })
            .ToListAsync();

        return new PagedResponseDto<PlatformDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize),
            Data = platforms
        };
    }

    public async Task<PlatformDto> GetPlatformByIdAsync(int id)
    {
        if (id <= 0)
            throw new InvalidRequestException("Invalid platform ID.");

        var platform = await context.Platforms
            .AsNoTracking()
            .Where(platform => platform.Id == id)
            .Select(platform => new PlatformDto
            {
                Id = platform.Id,
                Name = platform.Name
            })
            .FirstOrDefaultAsync();

        if (platform is null)
            throw new ResourceNotFoundException(
                "Platform not found.");

        return platform;
    }

    public async Task<PlatformDto> CreatePlatformAsync(
        CreatePlatformDto createPlatformDto)
    {
        var platform = new Platform
        {
            Name = createPlatformDto.Name
        };

        context.Platforms.Add(platform);

        await context.SaveChangesAsync();

        return new PlatformDto
        {
            Id = platform.Id,
            Name = platform.Name
        };
    }

    public async Task UpdatePlatformAsync(
        int id,
        UpdatePlatformDto updatePlatformDto)
    {
        if (id <= 0)
            throw new InvalidRequestException("Invalid platform ID.");

        var platform = await context.Platforms.FindAsync(id);

        if (platform is null)
            throw new ResourceNotFoundException(
                "Platform not found.");

        platform.Name = updatePlatformDto.Name;

        await context.SaveChangesAsync();
    }

    public async Task DeletePlatformAsync(int id)
    {
        if (id <= 0)
            throw new InvalidRequestException("Invalid platform ID.");

        var platform = await context.Platforms.FindAsync(id);

        if (platform is null)
            throw new ResourceNotFoundException(
                "Platform not found.");

        context.Platforms.Remove(platform);

        await context.SaveChangesAsync();
    }
}   