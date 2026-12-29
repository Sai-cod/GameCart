
using GameCart.DTOs.Common;
using GameCart.DTOs.Platform;
using GameCart.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameCart.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PlatformsController(IPlatformService platformService)
    : ControllerBase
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
        var platforms = await platformService.GetPlatformsAsync(
            page,
            pageSize,
            search,
            sortBy,
            descending);

        return Ok(platforms);
    }

    // GET: api/platforms/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlatformDto>> GetPlatform(int id)
    {
        var platform = await platformService.GetPlatformByIdAsync(id);

        return Ok(platform);
    }

    // POST: api/platforms
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PlatformDto>> CreatePlatform(
        CreatePlatformDto createPlatformDto)
    {
        var platform = await platformService.CreatePlatformAsync(
            createPlatformDto);

        return CreatedAtAction(
            nameof(GetPlatform),
            new { id = platform.Id },
            platform);
    }

    // PUT: api/platforms/1
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdatePlatform(
        int id,
        UpdatePlatformDto updatePlatformDto)
    {
        await platformService.UpdatePlatformAsync(
            id,
            updatePlatformDto);

        return NoContent();
    }

    // DELETE: api/platforms/1
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeletePlatform(int id)
    {
        await platformService.DeletePlatformAsync(id);

        return NoContent();
    }
}
