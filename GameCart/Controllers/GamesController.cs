
using GameCart.DTOs.Common;
using GameCart.DTOs.Game;
using GameCart.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameCart.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GamesController(IGameService gameService) : ControllerBase
{
    // GET: api/games
    [HttpGet]
    public async Task<ActionResult<PagedResponseDto<GameDto>>> GetGames(
        int page = 1,
        int pageSize = 10,
        string? search = null,
        int? genreId = null,
        int? developerId = null,
        int? publisherId = null,
        string sortBy = "id",
        bool descending = false)
    {
        var games = await gameService.GetGamesAsync(
            page,
            pageSize,
            search,
            genreId,
            developerId,
            publisherId,
            sortBy,
            descending);

        return Ok(games);
    }

    // GET: api/games/1
    [HttpGet("{id}")]
    public async Task<ActionResult<GameDto>> GetGameById(int id)
    {
        var game = await gameService.GetGameByIdAsync(id);

        return Ok(game);
    }

    // POST: api/games
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<GameDto>> CreateGame(
        CreateGameDto createGameDto)
    {
        var game = await gameService.CreateGameAsync(createGameDto);

        return CreatedAtAction(
            nameof(GetGameById),
            new { id = game.Id },
            game);
    }

    // PUT: api/games/1
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateGame(
        int id,
        UpdateGameDto updateGameDto)
    {
        await gameService.UpdateGameAsync(id, updateGameDto);

        return NoContent();
    }

    // DELETE: api/games/1
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteGame(int id)
    {
        await gameService.DeleteGameAsync(id);

        return NoContent();
    }
}
