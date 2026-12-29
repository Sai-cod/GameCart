
using GameCart.DTOs.Common;
using GameCart.DTOs.GameProfile;
using GameCart.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameCart.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GameProfilesController(
    IGameProfileService gameProfileService) : ControllerBase
{
    // GET: api/gameprofiles
    [HttpGet]
    public async Task<ActionResult<PagedResponseDto<GameProfileDto>>>
        GetGameProfiles(
            int page = 1,
            int pageSize = 10,
            string? search = null,
            string sortBy = "gameId",
            bool descending = false)
    {
        var gameProfiles =
            await gameProfileService.GetGameProfilesAsync(
                page,
                pageSize,
                search,
                sortBy,
                descending);

        return Ok(gameProfiles);
    }

    // GET: api/gameprofiles/1
    [HttpGet("{gameId:int}")]
    public async Task<ActionResult<GameProfileDto>> GetGameProfile(
        int gameId)
    {
        var gameProfile =
            await gameProfileService.GetGameProfileByIdAsync(gameId);

        return Ok(gameProfile);
    }

    // POST: api/gameprofiles
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<GameProfileDto>> CreateGameProfile(
        CreateGameProfileDto createGameProfileDto)
    {
        var gameProfile =
            await gameProfileService.CreateGameProfileAsync(
                createGameProfileDto);

        return CreatedAtAction(
            nameof(GetGameProfile),
            new { gameId = gameProfile.GameId },
            gameProfile);
    }

    // PUT: api/gameprofiles/1
    [HttpPut("{gameId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateGameProfile(
        int gameId,
        UpdateGameProfileDto updateGameProfileDto)
    {
        await gameProfileService.UpdateGameProfileAsync(
            gameId,
            updateGameProfileDto);

        return NoContent();
    }

    // DELETE: api/gameprofiles/1
    [HttpDelete("{gameId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteGameProfile(int gameId)
    {
        await gameProfileService.DeleteGameProfileAsync(gameId);

        return NoContent();
    }
}
