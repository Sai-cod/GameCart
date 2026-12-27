
using GameCart.DTOs.Game;
using GameCart.Exceptions;
using GameCart.Models;
using GameCart.Services;
using GameCart.Tests.Database;
using Xunit;

namespace GameCart.Tests.Services;

public class GameServiceTests
{
    // --------------------------------------------------
    // GET GAME BY ID
    // --------------------------------------------------

    [Fact]
    public async Task GetGameByIdAsync_ValidId_ReturnsGame()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);
        var gameId = await AddGameAsync(
            db, genreId, companyId, companyId);

        var service = new GameService(db.Context);

        var result = await service.GetGameByIdAsync(gameId);

        Assert.Equal(gameId, result.Id);
        Assert.Equal("Test Game", result.Name);
        Assert.Equal(genreId, result.GenreId);
        Assert.Equal(companyId, result.DeveloperId);
        Assert.Equal(companyId, result.PublisherId);
        Assert.Equal("Action", result.GenreName);
        Assert.Equal("Test Company", result.DeveloperName);
        Assert.Equal("Test Company", result.PublisherName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetGameByIdAsync_InvalidId_ThrowsInvalidRequestException(
        int id)
    {
        await using var db = await TestDatabase.CreateAsync();
        var service = new GameService(db.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetGameByIdAsync(id));
    }

    [Fact]
    public async Task GetGameByIdAsync_GameDoesNotExist_ThrowsResourceNotFoundException()
    {
        await using var db = await TestDatabase.CreateAsync();
        var service = new GameService(db.Context);

        await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.GetGameByIdAsync(999));
    }

    // --------------------------------------------------
    // CREATE GAME
    // --------------------------------------------------

    [Fact]
    public async Task CreateGameAsync_ValidData_CreatesGame()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);
        var service = new GameService(db.Context);

        var dto = new CreateGameDto
        {
            Name = "New Game",
            ReleaseDate = new DateOnly(2025, 5, 10),
            GenreId = genreId,
            DeveloperId = companyId,
            PublisherId = companyId
        };

        var result = await service.CreateGameAsync(dto);

        Assert.True(result.Id > 0);
        Assert.Equal("New Game", result.Name);
        Assert.Equal(new DateOnly(2025, 5, 10), result.ReleaseDate);
        Assert.Equal(genreId, result.GenreId);
        Assert.Equal(companyId, result.DeveloperId);
        Assert.Equal(companyId, result.PublisherId);
        Assert.Equal("Action", result.GenreName);
    }

    [Fact]
    public async Task CreateGameAsync_InvalidGenre_ThrowsInvalidRequestException()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (_, companyId) = await CreatePrerequisitesAsync(db);
        var service = new GameService(db.Context);

        var dto = CreateGameDtoObject(
            genreId: 999,
            developerId: companyId,
            publisherId: companyId);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.CreateGameAsync(dto));
    }

    [Fact]
    public async Task CreateGameAsync_InvalidDeveloper_ThrowsInvalidRequestException()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);
        var service = new GameService(db.Context);

        var dto = CreateGameDtoObject(
            genreId: genreId,
            developerId: 999,
            publisherId: companyId);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.CreateGameAsync(dto));
    }

    [Fact]
    public async Task CreateGameAsync_InvalidPublisher_ThrowsInvalidRequestException()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);
        var service = new GameService(db.Context);

        var dto = CreateGameDtoObject(
            genreId: genreId,
            developerId: companyId,
            publisherId: 999);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.CreateGameAsync(dto));
    }

    // --------------------------------------------------
    // UPDATE GAME
    // --------------------------------------------------

    [Fact]
    public async Task UpdateGameAsync_ValidData_UpdatesGame()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);
        var gameId = await AddGameAsync(
            db, genreId, companyId, companyId);

        var service = new GameService(db.Context);

        var dto = new UpdateGameDto
        {
            Name = "Updated Game",
            ReleaseDate = new DateOnly(2026, 1, 15),
            GenreId = genreId,
            DeveloperId = companyId,
            PublisherId = companyId
        };

        await service.UpdateGameAsync(gameId, dto);

        var updatedGame = await db.Context.Games.FindAsync(gameId);

        Assert.NotNull(updatedGame);
        Assert.Equal("Updated Game", updatedGame.Name);
        Assert.Equal(new DateOnly(2026, 1, 15), updatedGame.ReleaseDate);
        Assert.NotNull(updatedGame.UpdatedAt);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UpdateGameAsync_InvalidId_ThrowsInvalidRequestException(
        int id)
    {
        await using var db = await TestDatabase.CreateAsync();

        var service = new GameService(db.Context);
        var dto = UpdateGameDtoObject(1, 1, 1);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.UpdateGameAsync(id, dto));
    }

    [Fact]
    public async Task UpdateGameAsync_GameDoesNotExist_ThrowsResourceNotFoundException()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);
        var service = new GameService(db.Context);

        var dto = UpdateGameDtoObject(
            genreId, companyId, companyId);

        await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.UpdateGameAsync(999, dto));
    }

    [Fact]
    public async Task UpdateGameAsync_InvalidGenre_ThrowsInvalidRequestException()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);
        var gameId = await AddGameAsync(
            db, genreId, companyId, companyId);

        var service = new GameService(db.Context);
        var dto = UpdateGameDtoObject(999, companyId, companyId);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.UpdateGameAsync(gameId, dto));
    }

    [Fact]
    public async Task UpdateGameAsync_InvalidDeveloper_ThrowsInvalidRequestException()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);
        var gameId = await AddGameAsync(
            db, genreId, companyId, companyId);

        var service = new GameService(db.Context);
        var dto = UpdateGameDtoObject(genreId, 999, companyId);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.UpdateGameAsync(gameId, dto));
    }

    [Fact]
    public async Task UpdateGameAsync_InvalidPublisher_ThrowsInvalidRequestException()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);
        var gameId = await AddGameAsync(
            db, genreId, companyId, companyId);

        var service = new GameService(db.Context);
        var dto = UpdateGameDtoObject(genreId, companyId, 999);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.UpdateGameAsync(gameId, dto));
    }

    // --------------------------------------------------
    // DELETE GAME
    // --------------------------------------------------

    [Fact]
    public async Task DeleteGameAsync_ValidId_DeletesGame()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);
        var gameId = await AddGameAsync(
            db, genreId, companyId, companyId);

        var service = new GameService(db.Context);

        await service.DeleteGameAsync(gameId);

        var deletedGame = await db.Context.Games.FindAsync(gameId);

        Assert.Null(deletedGame);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DeleteGameAsync_InvalidId_ThrowsInvalidRequestException(
        int id)
    {
        await using var db = await TestDatabase.CreateAsync();
        var service = new GameService(db.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.DeleteGameAsync(id));
    }

    [Fact]
    public async Task DeleteGameAsync_GameDoesNotExist_ThrowsResourceNotFoundException()
    {
        await using var db = await TestDatabase.CreateAsync();
        var service = new GameService(db.Context);

        await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.DeleteGameAsync(999));
    }

    // --------------------------------------------------
    // GET ALL GAMES
    // --------------------------------------------------

    [Fact]
    public async Task GetGamesAsync_ReturnsAllGames()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);

        await AddGameAsync(db, genreId, companyId, companyId, "Game A");
        await AddGameAsync(db, genreId, companyId, companyId, "Game B");

        var service = new GameService(db.Context);

        var result = await service.GetGamesAsync(
            1, 10, null, null, null, "id", false);

        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(2, result.Data.Count());
    }

    [Fact]
    public async Task GetGamesAsync_AppliesPagination()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);

        await AddGameAsync(db, genreId, companyId, companyId, "Game A");
        await AddGameAsync(db, genreId, companyId, companyId, "Game B");
        await AddGameAsync(db, genreId, companyId, companyId, "Game C");

        var service = new GameService(db.Context);

        var result = await service.GetGamesAsync(
            2, 2, null, null, null, "id", false);

        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(2, result.Page);
        Assert.Single(result.Data);
    }

    [Fact]
    public async Task GetGamesAsync_SearchesByName()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);

        await AddGameAsync(db, genreId, companyId, companyId, "Minecraft");
        await AddGameAsync(db, genreId, companyId, companyId, "FIFA");

        var service = new GameService(db.Context);

        var result = await service.GetGamesAsync(
            1, 10, "Mine", null, null, "id", false);

        Assert.Single(result.Data);
        Assert.Equal("Minecraft", result.Data.ElementAt(0).Name);
    }

    [Fact]
    public async Task GetGamesAsync_FiltersByGenreId()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);

        var anotherGenre = new Genre { Name = "Racing" };
        db.Context.Genres.Add(anotherGenre);
        await db.Context.SaveChangesAsync();

        await AddGameAsync(db, genreId, companyId, companyId, "Action Game");
        await AddGameAsync(db, anotherGenre.Id, companyId, companyId, "Racing Game");

        var service = new GameService(db.Context);

        var result = await service.GetGamesAsync(
            1, 10, null, genreId, null, "id", false);

        Assert.Single(result.Data);
        Assert.Equal("Action Game", result.Data.ElementAt(0).Name);
    }

    [Fact]
    public async Task GetGamesAsync_FiltersByDeveloperId()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);

        var anotherCompany = new Company { Name = "Another Company" };
        db.Context.Companies.Add(anotherCompany);
        await db.Context.SaveChangesAsync();

        await AddGameAsync(db, genreId, companyId, companyId, "Game A");
        await AddGameAsync(db, genreId, anotherCompany.Id, companyId, "Game B");

        var service = new GameService(db.Context);

        var result = await service.GetGamesAsync(
            1, 10, null, null, companyId, "id", false);

        Assert.Single(result.Data);
        Assert.Equal("Game A", result.Data.ElementAt(0).Name);
    }

    [Fact]
    public async Task GetGamesAsync_SortsByNameDescending()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);

        await AddGameAsync(db, genreId, companyId, companyId, "Alpha");
        await AddGameAsync(db, genreId, companyId, companyId, "Charlie");
        await AddGameAsync(db, genreId, companyId, companyId, "Bravo");

        var service = new GameService(db.Context);

        var result = await service.GetGamesAsync(
            1, 10, null, null, null, "name", true);

        Assert.Equal(
            new[] { "Charlie", "Bravo", "Alpha" },
            result.Data.Select(game => game.Name).ToArray());
    }

    [Fact]
    public async Task GetGamesAsync_SortsByReleaseDateAscending()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);

        await AddGameAsync(
            db, genreId, companyId, companyId,
            "Newer", new DateOnly(2025, 1, 1));

        await AddGameAsync(
            db, genreId, companyId, companyId,
            "Older", new DateOnly(2020, 1, 1));

        var service = new GameService(db.Context);

        var result = await service.GetGamesAsync(
            1, 10, null, null, null, "releaseDate", false);

        Assert.Equal("Older", result.Data.ElementAt(0).Name);
        Assert.Equal("Newer", result.Data.ElementAt(1).Name);
    }

    [Fact]
    public async Task GetGamesAsync_SortsByCreatedAtDescending()
    {
        await using var db = await TestDatabase.CreateAsync();

        var (genreId, companyId) = await CreatePrerequisitesAsync(db);

        await AddGameAsync(
            db, genreId, companyId, companyId,
            "Older", createdAt: new DateTime(2024, 1, 1));

        await AddGameAsync(
            db, genreId, companyId, companyId,
            "Newer", createdAt: new DateTime(2025, 1, 1));

        var service = new GameService(db.Context);

        var result = await service.GetGamesAsync(
            1, 10, null, null, null, "createdAt", true);

        Assert.Equal("Newer", result.Data.ElementAt(0).Name);
        Assert.Equal("Older", result.Data.ElementAt(1).Name);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetGamesAsync_InvalidPage_ThrowsInvalidRequestException(
        int page)
    {
        await using var db = await TestDatabase.CreateAsync();
        var service = new GameService(db.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetGamesAsync(
                page, 10, null, null, null, "id", false));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    public async Task GetGamesAsync_InvalidPageSize_ThrowsInvalidRequestException(
        int pageSize)
    {
        await using var db = await TestDatabase.CreateAsync();
        var service = new GameService(db.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetGamesAsync(
                1, pageSize, null, null, null, "id", false));
    }

    // --------------------------------------------------
    // TEST HELPERS
    // --------------------------------------------------

    private static async Task<(int GenreId, int CompanyId)>
        CreatePrerequisitesAsync(TestDatabase db)
    {
        var genre = new Genre { Name = "Action" };
        var company = new Company { Name = "Test Company" };

        db.Context.Genres.Add(genre);
        db.Context.Companies.Add(company);

        await db.Context.SaveChangesAsync();

        return (genre.Id, company.Id);
    }

    private static async Task<int> AddGameAsync(
        TestDatabase db,
        int genreId,
        int developerId,
        int publisherId,
        string name = "Test Game",
        DateOnly? releaseDate = null,
        DateTime? createdAt = null)
    {
        var game = new Game
        {
            Name = name,
            ReleaseDate = releaseDate ?? new DateOnly(2025, 1, 1),
            GenreId = genreId,
            DeveloperId = developerId,
            PublisherId = publisherId,
            CreatedAt = createdAt ?? DateTime.UtcNow
        };

        db.Context.Games.Add(game);
        await db.Context.SaveChangesAsync();

        return game.Id;
    }

    private static CreateGameDto CreateGameDtoObject(
        int genreId,
        int developerId,
        int publisherId)
    {
        return new CreateGameDto
        {
            Name = "New Game",
            ReleaseDate = new DateOnly(2025, 5, 10),
            GenreId = genreId,
            DeveloperId = developerId,
            PublisherId = publisherId
        };
    }

    private static UpdateGameDto UpdateGameDtoObject(
        int genreId,
        int developerId,
        int publisherId)
    {
        return new UpdateGameDto
        {
            Name = "Updated Game",
            ReleaseDate = new DateOnly(2026, 1, 15),
            GenreId = genreId,
            DeveloperId = developerId,
            PublisherId = publisherId
        };
    }
}
