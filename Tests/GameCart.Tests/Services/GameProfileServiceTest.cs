
using GameCart.Models;
using GameCart.Services;
using GameCart.Tests.Database;
using GameCart.Exceptions;
using GameCart.DTOs.GameProfile;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GameCart.Tests.Services;

public class GameProfileServiceTests
{
    // HELPER: CREATE A GAME WITH REQUIRED FOREIGN KEYS

    private static async Task<Game> CreateGameAsync(
        TestDatabase database,
        string name = "Test Game")
    {
        var context = database.Context;

        var genre = await context.Genres.FirstOrDefaultAsync();

        if (genre is null)
        {
            genre = new Genre { Name = "Action" };
            context.Genres.Add(genre);
        }

        var company = await context.Companies.FirstOrDefaultAsync();

        if (company is null)
        {
            company = new Company { Name = "Test Studio" };
            context.Companies.Add(company);
        }

        await context.SaveChangesAsync();

        var game = new Game
        {
            Name = name,
            ReleaseDate = new DateOnly(2025, 1, 1),
            GenreId = genre.Id,
            DeveloperId = company.Id,
            PublisherId = company.Id,
            CreatedAt = DateTime.UtcNow
        };

        context.Games.Add(game);

        await context.SaveChangesAsync();

        return game;
    }

    // HELPER: CREATE A GAME PROFILE

    private static GameProfile CreateProfile(
        int gameId,
        decimal price = 49.99m,
        string? shortDescription = "Test short description",
        string? description = "Test game description")
    {
        return new GameProfile
        {
            GameId = gameId,
            LogoUrl = "https://example.com/logo.png",
            ShortDescription = shortDescription,
            Description = description,
            Price = price
        };
    }

    // GET GAME PROFILE BY ID

    [Fact]
    public async Task GetGameProfileByIdAsync_ReturnsProfile_WhenItExists()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game = await CreateGameAsync(database);

        var profile = CreateProfile(game.Id);

        database.Context.GameProfiles.Add(profile);
        await database.Context.SaveChangesAsync();

        var service = new GameProfileService(database.Context);

        var result = await service.GetGameProfileByIdAsync(game.Id);

        Assert.Equal(game.Id, result.GameId);
        Assert.Equal(profile.LogoUrl, result.LogoUrl);
        Assert.Equal(profile.ShortDescription, result.ShortDescription);
        Assert.Equal(profile.Description, result.Description);
        Assert.Equal(profile.Price, result.Price);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetGameProfileByIdAsync_ThrowsInvalidRequestException_WhenGameIdIsInvalid(
        int gameId)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GameProfileService(database.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetGameProfileByIdAsync(gameId));
    }

    [Fact]
    public async Task GetGameProfileByIdAsync_ThrowsResourceNotFoundException_WhenProfileDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GameProfileService(database.Context);

        await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.GetGameProfileByIdAsync(999));
    }

    // CREATE GAME PROFILE

    [Fact]
    public async Task CreateGameProfileAsync_CreatesProfile_WhenDataIsValid()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game = await CreateGameAsync(database);

        var service = new GameProfileService(database.Context);

        var createDto = new CreateGameProfileDto
        {
            GameId = game.Id,
            LogoUrl = "https://example.com/new-logo.png",
            ShortDescription = "An exciting adventure",
            Description = "Explore a large fantasy world.",
            Price = 59.99m
        };

        var result = await service.CreateGameProfileAsync(createDto);

        Assert.Equal(game.Id, result.GameId);
        Assert.Equal(createDto.LogoUrl, result.LogoUrl);
        Assert.Equal(createDto.ShortDescription, result.ShortDescription);
        Assert.Equal(createDto.Description, result.Description);
        Assert.Equal(createDto.Price, result.Price);

        var savedProfile = await database.Context.GameProfiles
            .FirstOrDefaultAsync(profile => profile.GameId == game.Id);

        Assert.NotNull(savedProfile);
    }

    [Fact]
    public async Task CreateGameProfileAsync_ThrowsResourceNotFoundException_WhenGameDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GameProfileService(database.Context);

        var createDto = new CreateGameProfileDto
        {
            GameId = 999,
            LogoUrl = "https://example.com/logo.png",
            ShortDescription = "Test description",
            Description = "Test game",
            Price = 49.99m
        };

        await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.CreateGameProfileAsync(createDto));
    }

    [Fact]
    public async Task CreateGameProfileAsync_ThrowsResourceConflictException_WhenGameAlreadyHasProfile()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game = await CreateGameAsync(database);

        database.Context.GameProfiles.Add(CreateProfile(game.Id));

        await database.Context.SaveChangesAsync();

        var service = new GameProfileService(database.Context);

        var createDto = new CreateGameProfileDto
        {
            GameId = game.Id,
            LogoUrl = "https://example.com/another-logo.png",
            ShortDescription = "Another description",
            Description = "Another game profile",
            Price = 59.99m
        };

        await Assert.ThrowsAsync<ResourceConflictException>(
            () => service.CreateGameProfileAsync(createDto));
    }

    // UPDATE GAME PROFILE

    [Fact]
    public async Task UpdateGameProfileAsync_UpdatesProfile_WhenItExists()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game = await CreateGameAsync(database);

        database.Context.GameProfiles.Add(CreateProfile(game.Id));

        await database.Context.SaveChangesAsync();

        var service = new GameProfileService(database.Context);

        var updateDto = new UpdateGameProfileDto
        {
            LogoUrl = "https://example.com/updated-logo.png",
            ShortDescription = "Updated short description",
            Description = "Updated game description",
            Price = 69.99m
        };

        await service.UpdateGameProfileAsync(game.Id, updateDto);

        var updatedProfile = await database.Context.GameProfiles
            .FindAsync(game.Id);

        Assert.NotNull(updatedProfile);
        Assert.Equal(updateDto.LogoUrl, updatedProfile.LogoUrl);
        Assert.Equal(updateDto.ShortDescription, updatedProfile.ShortDescription);
        Assert.Equal(updateDto.Description, updatedProfile.Description);
        Assert.Equal(updateDto.Price, updatedProfile.Price);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UpdateGameProfileAsync_ThrowsInvalidRequestException_WhenGameIdIsInvalid(
        int gameId)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GameProfileService(database.Context);

        var updateDto = new UpdateGameProfileDto
        {
            LogoUrl = "https://example.com/logo.png",
            ShortDescription = "Updated description",
            Description = "Updated game",
            Price = 59.99m
        };

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.UpdateGameProfileAsync(gameId, updateDto));
    }

    [Fact]
    public async Task UpdateGameProfileAsync_ThrowsResourceNotFoundException_WhenProfileDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GameProfileService(database.Context);

        var updateDto = new UpdateGameProfileDto
        {
            LogoUrl = "https://example.com/logo.png",
            ShortDescription = "Updated description",
            Description = "Updated game",
            Price = 59.99m
        };

        await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.UpdateGameProfileAsync(999, updateDto));
    }

    // DELETE GAME PROFILE

    [Fact]
    public async Task DeleteGameProfileAsync_DeletesProfile_WhenItExists()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game = await CreateGameAsync(database);

        database.Context.GameProfiles.Add(CreateProfile(game.Id));

        await database.Context.SaveChangesAsync();

        var service = new GameProfileService(database.Context);

        await service.DeleteGameProfileAsync(game.Id);

        var deletedProfile = await database.Context.GameProfiles
            .FindAsync(game.Id);

        Assert.Null(deletedProfile);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DeleteGameProfileAsync_ThrowsInvalidRequestException_WhenGameIdIsInvalid(
        int gameId)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GameProfileService(database.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.DeleteGameProfileAsync(gameId));
    }

    [Fact]
    public async Task DeleteGameProfileAsync_ThrowsResourceNotFoundException_WhenProfileDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GameProfileService(database.Context);

        await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.DeleteGameProfileAsync(999));
    }

    // GET ALL GAME PROFILES

    [Fact]
    public async Task GetGameProfilesAsync_ReturnsAllProfiles()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game1 = await CreateGameAsync(database, "Game One");
        var game2 = await CreateGameAsync(database, "Game Two");
        var game3 = await CreateGameAsync(database, "Game Three");

        database.Context.GameProfiles.AddRange(
            CreateProfile(game1.Id),
            CreateProfile(game2.Id),
            CreateProfile(game3.Id)
        );

        await database.Context.SaveChangesAsync();

        var service = new GameProfileService(database.Context);

        var result = await service.GetGameProfilesAsync(
            1, 10, null, "gameId", false);

        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(1, result.TotalPages);
        Assert.Equal(3, result.Data.Count());
    }

    [Fact]
    public async Task GetGameProfilesAsync_ReturnsCorrectPage_WhenPaginationIsApplied()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game1 = await CreateGameAsync(database, "Game One");
        var game2 = await CreateGameAsync(database, "Game Two");
        var game3 = await CreateGameAsync(database, "Game Three");

        database.Context.GameProfiles.AddRange(
            CreateProfile(game1.Id),
            CreateProfile(game2.Id),
            CreateProfile(game3.Id)
        );

        await database.Context.SaveChangesAsync();

        var service = new GameProfileService(database.Context);

        var result = await service.GetGameProfilesAsync(
            2, 2, null, "gameId", false);

        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(2, result.Page);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(2, result.TotalPages);
        Assert.Single(result.Data);
    }

    [Fact]
    public async Task GetGameProfilesAsync_FiltersProfilesByShortDescription()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game1 = await CreateGameAsync(database, "Game One");
        var game2 = await CreateGameAsync(database, "Game Two");
        var game3 = await CreateGameAsync(database, "Game Three");

        database.Context.GameProfiles.AddRange(
            CreateProfile(game1.Id, shortDescription: "Fantasy adventure"),
            CreateProfile(game2.Id, shortDescription: "Racing game"),
            CreateProfile(game3.Id, shortDescription: "Fantasy world")
        );

        await database.Context.SaveChangesAsync();

        var service = new GameProfileService(database.Context);

        var result = await service.GetGameProfilesAsync(
            1, 10, "Fantasy", "gameId", false);

        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(2, result.Data.Count());

        Assert.All(result.Data, profile =>
            Assert.Contains("Fantasy", profile.ShortDescription));
    }

    [Fact]
    public async Task GetGameProfilesAsync_FiltersProfilesByDescription()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game1 = await CreateGameAsync(database, "Game One");
        var game2 = await CreateGameAsync(database, "Game Two");
        var game3 = await CreateGameAsync(database, "Game Three");

        database.Context.GameProfiles.AddRange(
            CreateProfile(game1.Id, description: "Explore a fantasy kingdom"),
            CreateProfile(game2.Id, description: "Drive racing cars"),
            CreateProfile(game3.Id, description: "Explore a mysterious island")
        );

        await database.Context.SaveChangesAsync();

        var service = new GameProfileService(database.Context);

        var result = await service.GetGameProfilesAsync(
            1, 10, "Explore", "gameId", false);

        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(2, result.Data.Count());

        Assert.All(result.Data, profile =>
            Assert.Contains("Explore", profile.Description));
    }

    [Fact]
    public async Task GetGameProfilesAsync_ReturnsProfilesInDescendingPriceOrder()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game1 = await CreateGameAsync(database, "Game One");
        var game2 = await CreateGameAsync(database, "Game Two");
        var game3 = await CreateGameAsync(database, "Game Three");

        database.Context.GameProfiles.AddRange(
            CreateProfile(game1.Id, price: 20m),
            CreateProfile(game2.Id, price: 80m),
            CreateProfile(game3.Id, price: 50m)
        );

        await database.Context.SaveChangesAsync();

        var service = new GameProfileService(database.Context);

        var result = await service.GetGameProfilesAsync(
            1, 10, null, "price", true);

        var prices = result.Data.Select(profile => profile.Price).ToList();

        Assert.Equal(
            prices.OrderByDescending(price => price),
            prices);
    }

    [Fact]
    public async Task GetGameProfilesAsync_ReturnsProfilesInAscendingGameIdOrder()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game1 = await CreateGameAsync(database, "Game One");
        var game2 = await CreateGameAsync(database, "Game Two");
        var game3 = await CreateGameAsync(database, "Game Three");

        database.Context.GameProfiles.AddRange(
            CreateProfile(game1.Id),
            CreateProfile(game2.Id),
            CreateProfile(game3.Id)
        );

        await database.Context.SaveChangesAsync();

        var service = new GameProfileService(database.Context);

        var result = await service.GetGameProfilesAsync(
            1, 10, null, "gameId", false);

        var gameIds = result.Data.Select(profile => profile.GameId).ToList();

        Assert.Equal(
            gameIds.OrderBy(id => id),
            gameIds);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetGameProfilesAsync_ThrowsInvalidRequestException_WhenPageIsInvalid(
        int page)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GameProfileService(database.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetGameProfilesAsync(
                page, 10, null, "gameId", false));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    public async Task GetGameProfilesAsync_ThrowsInvalidRequestException_WhenPageSizeIsInvalid(
        int pageSize)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GameProfileService(database.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetGameProfilesAsync(
                1, pageSize, null, "gameId", false));
    }
}
