
using GameCart.Data;
using GameCart.DTOs.Platform;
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
    public async Task<ActionResult<IEnumerable<PlatformDto>>> GetPlatforms()
    {
        var platforms = await context.Platforms
            .Select(platform => new PlatformDto
            {
                Id = platform.Id,
                Name = platform.Name
            })
            .ToListAsync();

        return Ok(platforms);
    }

    // GET: api/platforms/1
    [HttpGet("{id}")]
    public async Task<ActionResult<PlatformDto>> GetPlatform(int id)
    {
        var platform = await context.Platforms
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
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePlatform(
        int id,
        UpdatePlatformDto updatePlatformDto)
    {
        var platform = await context.Platforms.FindAsync(id);

        if (platform is null)
            return NotFound();

        platform.Name = updatePlatformDto.Name;

        await context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/platforms/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePlatform(int id)
    {
        var platform = await context.Platforms.FindAsync(id);

        if (platform is null)
            return NotFound();

        context.Platforms.Remove(platform);

        await context.SaveChangesAsync();

        return NoContent();
    }
}
