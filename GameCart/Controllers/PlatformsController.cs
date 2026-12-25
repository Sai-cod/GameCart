using GameCart.Data;
using GameCart.DTOs.Platform;
using GameCart.DTOs.Common;
using GameCart.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PlatformsController(GameCartContext context) : ControllerBase
{
    // GET: api/platforms
    [HttpGet]
    public async Task<ActionResult<PagedResponseDto<PlatformDto>>> GetPlatforms(
        int page = 1,
        int pageSize = 10,
        string? search = null,
        string sortBy = "name",
        bool descending = false)
    {
        // Validate pagination parameters
        if (page < 1)
            return BadRequest("Page must be greater than 0.");

        if (pageSize < 1 || pageSize > 100)
            return BadRequest("Page size must be between 1 and 100.");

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

        // Get total records before pagination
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

        // Secondary sorting for consistent results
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

        // Prepare paginated response
        var response = new PagedResponseDto<PlatformDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize),
            Data = platforms
        };

        return Ok(response);
    }

    // GET: api/platforms/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlatformDto>> GetPlatform(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid platform ID.");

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
            return NotFound();

        return Ok(platform);
    }

    // POST: api/platforms
    [HttpPost]
    public async Task<ActionResult<PlatformDto>> CreatePlatform(
        CreatePlatformDto createPlatformDto)
    {
        var platform = new Platform
        {
            Name = createPlatformDto.Name
        };

        context.Platforms.Add(platform);

        await context.SaveChangesAsync();

        var platformDto = new PlatformDto
        {
            Id = platform.Id,
            Name = platform.Name
        };

        return CreatedAtAction(
            nameof(GetPlatform),
            new { id = platform.Id },
            platformDto);
    }

    // PUT: api/platforms/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePlatform(
        int id,
        UpdatePlatformDto updatePlatformDto)
    {
        if (id <= 0)
            return BadRequest("Invalid platform ID.");

        var platform = await context.Platforms.FindAsync(id);

        if (platform is null)
            return NotFound();

        platform.Name = updatePlatformDto.Name;

        await context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/platforms/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePlatform(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid platform ID.");

        var platform = await context.Platforms.FindAsync(id);

        if (platform is null)
            return NotFound();

        context.Platforms.Remove(platform);

        await context.SaveChangesAsync();

        return NoContent();
    }
}