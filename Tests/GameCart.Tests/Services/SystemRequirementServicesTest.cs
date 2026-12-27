
using GameCart.Models;
using GameCart.Services;
using GameCart.Tests.Database;
using GameCart.Exceptions;
using GameCart.DTOs.SystemRequirement;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GameCart.Tests.Services;

public class SystemRequirementServiceTests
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

    // HELPER: CREATE AN OPERATING SYSTEM

    private static async Task<GameOperatingSystem> CreateOperatingSystemAsync(
        TestDatabase database,
        string name = "Windows 11")
    {
        var operatingSystem = new GameOperatingSystem
        {
            Name = name
        };

        database.Context.OperatingSystems.Add(operatingSystem);

        await database.Context.SaveChangesAsync();

        return operatingSystem;
    }

    // HELPER: CREATE A SYSTEM REQUIREMENT

    private static SystemRequirement CreateRequirement(
        int gameId,
        int operatingSystemId,
        int memoryGB = 8,
        int storageGB = 50,
        string processor = "Intel Core i5",
        string graphics = "NVIDIA GTX 1060",
        SystemRequirementLevel level = SystemRequirementLevel.Minimum)
    {
        return new SystemRequirement
        {
            GameId = gameId,
            OperatingSystemId = operatingSystemId,
            Level = level,
            Processor = processor,
            MemoryGB = memoryGB,
            Graphics = graphics,
            StorageGB = storageGB
        };
    }

    // GET SYSTEM REQUIREMENT BY ID

    [Fact]
    public async Task GetSystemRequirementByIdAsync_ReturnsRequirement_WhenItExists()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game = await CreateGameAsync(database);
        var operatingSystem = await CreateOperatingSystemAsync(database);

        var requirement = CreateRequirement(
            game.Id,
            operatingSystem.Id);

        database.Context.SystemRequirements.Add(requirement);
        await database.Context.SaveChangesAsync();

        var service = new SystemRequirementService(database.Context);

        var result = await service.GetSystemRequirementByIdAsync(
            requirement.Id);

        Assert.Equal(requirement.Id, result.Id);
        Assert.Equal(game.Id, result.GameId);
        Assert.Equal(operatingSystem.Id, result.OperatingSystemId);
        Assert.Equal(requirement.Level, result.Level);
        Assert.Equal(requirement.Processor, result.Processor);
        Assert.Equal(requirement.MemoryGB, result.MemoryGB);
        Assert.Equal(requirement.Graphics, result.Graphics);
        Assert.Equal(requirement.StorageGB, result.StorageGB);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetSystemRequirementByIdAsync_ThrowsInvalidRequestException_WhenIdIsInvalid(
        int id)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new SystemRequirementService(database.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetSystemRequirementByIdAsync(id));
    }

    [Fact]
    public async Task GetSystemRequirementByIdAsync_ThrowsResourceNotFoundException_WhenRequirementDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new SystemRequirementService(database.Context);

        await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.GetSystemRequirementByIdAsync(999));
    }

    // CREATE SYSTEM REQUIREMENT

    [Fact]
    public async Task CreateSystemRequirementAsync_CreatesRequirement_WhenDataIsValid()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game = await CreateGameAsync(database);
        var operatingSystem = await CreateOperatingSystemAsync(database);

        var service = new SystemRequirementService(database.Context);

        var createDto = new CreateSystemRequirementDto
        {
            GameId = game.Id,
            OperatingSystemId = operatingSystem.Id,
            Level = SystemRequirementLevel.Recommended,
            Processor = "Intel Core i7",
            MemoryGB = 16,
            Graphics = "NVIDIA RTX 3060",
            StorageGB = 100
        };

        var result = await service.CreateSystemRequirementAsync(createDto);

        Assert.True(result.Id > 0);
        Assert.Equal(game.Id, result.GameId);
        Assert.Equal(operatingSystem.Id, result.OperatingSystemId);
        Assert.Equal(createDto.Level, result.Level);
        Assert.Equal(createDto.Processor, result.Processor);
        Assert.Equal(createDto.MemoryGB, result.MemoryGB);
        Assert.Equal(createDto.Graphics, result.Graphics);
        Assert.Equal(createDto.StorageGB, result.StorageGB);

        var savedRequirement =
            await database.Context.SystemRequirements
                .FirstOrDefaultAsync(sr => sr.Id == result.Id);

        Assert.NotNull(savedRequirement);
    }

    [Fact]
    public async Task CreateSystemRequirementAsync_ThrowsInvalidRequestException_WhenGameDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var operatingSystem = await CreateOperatingSystemAsync(database);

        var service = new SystemRequirementService(database.Context);

        var createDto = new CreateSystemRequirementDto
        {
            GameId = 999,
            OperatingSystemId = operatingSystem.Id,
            Level = SystemRequirementLevel.Minimum,
            Processor = "Intel Core i5",
            MemoryGB = 8,
            Graphics = "NVIDIA GTX 1060",
            StorageGB = 50
        };

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.CreateSystemRequirementAsync(createDto));
    }

    [Fact]
    public async Task CreateSystemRequirementAsync_ThrowsInvalidRequestException_WhenOperatingSystemDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game = await CreateGameAsync(database);

        var service = new SystemRequirementService(database.Context);

        var createDto = new CreateSystemRequirementDto
        {
            GameId = game.Id,
            OperatingSystemId = 999,
            Level = SystemRequirementLevel.Minimum,
            Processor = "Intel Core i5",
            MemoryGB = 8,
            Graphics = "NVIDIA GTX 1060",
            StorageGB = 50
        };

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.CreateSystemRequirementAsync(createDto));
    }

    // UPDATE SYSTEM REQUIREMENT

    [Fact]
    public async Task UpdateSystemRequirementAsync_UpdatesRequirement_WhenDataIsValid()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game = await CreateGameAsync(database);
        var operatingSystem = await CreateOperatingSystemAsync(database);

        var requirement = CreateRequirement(
            game.Id,
            operatingSystem.Id);

        database.Context.SystemRequirements.Add(requirement);
        await database.Context.SaveChangesAsync();

        var service = new SystemRequirementService(database.Context);

        var updateDto = new UpdateSystemRequirementDto
        {
            OperatingSystemId = operatingSystem.Id,
            Level = SystemRequirementLevel.Recommended,
            Processor = "Intel Core i7",
            MemoryGB = 16,
            Graphics = "NVIDIA RTX 3060",
            StorageGB = 100
        };

        await service.UpdateSystemRequirementAsync(
            requirement.Id,
            updateDto);

        var updatedRequirement =
            await database.Context.SystemRequirements
                .FindAsync(requirement.Id);

        Assert.NotNull(updatedRequirement);
        Assert.Equal(updateDto.OperatingSystemId,
            updatedRequirement.OperatingSystemId);
        Assert.Equal(updateDto.Level, updatedRequirement.Level);
        Assert.Equal(updateDto.Processor, updatedRequirement.Processor);
        Assert.Equal(updateDto.MemoryGB, updatedRequirement.MemoryGB);
        Assert.Equal(updateDto.Graphics, updatedRequirement.Graphics);
        Assert.Equal(updateDto.StorageGB, updatedRequirement.StorageGB);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UpdateSystemRequirementAsync_ThrowsInvalidRequestException_WhenIdIsInvalid(
        int id)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new SystemRequirementService(database.Context);

        var updateDto = new UpdateSystemRequirementDto
        {
            OperatingSystemId = 1,
            Level = SystemRequirementLevel.Minimum,
            Processor = "Intel Core i5",
            MemoryGB = 8,
            Graphics = "NVIDIA GTX 1060",
            StorageGB = 50
        };

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.UpdateSystemRequirementAsync(id, updateDto));
    }

    [Fact]
    public async Task UpdateSystemRequirementAsync_ThrowsResourceNotFoundException_WhenRequirementDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var operatingSystem = await CreateOperatingSystemAsync(database);

        var service = new SystemRequirementService(database.Context);

        var updateDto = new UpdateSystemRequirementDto
        {
            OperatingSystemId = operatingSystem.Id,
            Level = SystemRequirementLevel.Minimum,
            Processor = "Intel Core i5",
            MemoryGB = 8,
            Graphics = "NVIDIA GTX 1060",
            StorageGB = 50
        };

        await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.UpdateSystemRequirementAsync(999, updateDto));
    }

    [Fact]
    public async Task UpdateSystemRequirementAsync_ThrowsInvalidRequestException_WhenOperatingSystemDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game = await CreateGameAsync(database);
        var operatingSystem = await CreateOperatingSystemAsync(database);

        var requirement = CreateRequirement(
            game.Id,
            operatingSystem.Id);

        database.Context.SystemRequirements.Add(requirement);
        await database.Context.SaveChangesAsync();

        var service = new SystemRequirementService(database.Context);

        var updateDto = new UpdateSystemRequirementDto
        {
            OperatingSystemId = 999,
            Level = SystemRequirementLevel.Recommended,
            Processor = "Intel Core i7",
            MemoryGB = 16,
            Graphics = "NVIDIA RTX 3060",
            StorageGB = 100
        };

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.UpdateSystemRequirementAsync(
                requirement.Id,
                updateDto));
    }

    // DELETE SYSTEM REQUIREMENT

    [Fact]
    public async Task DeleteSystemRequirementAsync_DeletesRequirement_WhenItExists()
    {
        await using var database = await TestDatabase.CreateAsync();

        var game = await CreateGameAsync(database);
        var operatingSystem = await CreateOperatingSystemAsync(database);

        var requirement = CreateRequirement(
            game.Id,
            operatingSystem.Id);

        database.Context.SystemRequirements.Add(requirement);
        await database.Context.SaveChangesAsync();

        var service = new SystemRequirementService(database.Context);

        await service.DeleteSystemRequirementAsync(requirement.Id);

        var deletedRequirement =
            await database.Context.SystemRequirements
                .FindAsync(requirement.Id);

        Assert.Null(deletedRequirement);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DeleteSystemRequirementAsync_ThrowsInvalidRequestException_WhenIdIsInvalid(
        int id)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new SystemRequirementService(database.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.DeleteSystemRequirementAsync(id));
    }

    [Fact]
    public async Task DeleteSystemRequirementAsync_ThrowsResourceNotFoundException_WhenRequirementDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new SystemRequirementService(database.Context);

        await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.DeleteSystemRequirementAsync(999));
    }

    // GET ALL SYSTEM REQUIREMENTS

    [Fact]
    public async Task GetSystemRequirementsAsync_ReturnsAllRequirements()
    {
        await using var database = await TestDatabase.CreateAsync();

        var operatingSystem = await CreateOperatingSystemAsync(database);

        var game1 = await CreateGameAsync(database, "Game One");
        var game2 = await CreateGameAsync(database, "Game Two");
        var game3 = await CreateGameAsync(database, "Game Three");

        database.Context.SystemRequirements.AddRange(
            CreateRequirement(game1.Id, operatingSystem.Id),
            CreateRequirement(game2.Id, operatingSystem.Id),
            CreateRequirement(game3.Id, operatingSystem.Id)
        );

        await database.Context.SaveChangesAsync();

        var service = new SystemRequirementService(database.Context);

        var result = await service.GetSystemRequirementsAsync(
            1, 10, null, "id", false);

        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(1, result.TotalPages);
        Assert.Equal(3, result.Data.Count());
    }

    [Fact]
    public async Task GetSystemRequirementsAsync_ReturnsCorrectPage_WhenPaginationIsApplied()
    {
        await using var database = await TestDatabase.CreateAsync();

        var operatingSystem = await CreateOperatingSystemAsync(database);

        var game1 = await CreateGameAsync(database, "Game One");
        var game2 = await CreateGameAsync(database, "Game Two");
        var game3 = await CreateGameAsync(database, "Game Three");

        database.Context.SystemRequirements.AddRange(
            CreateRequirement(game1.Id, operatingSystem.Id),
            CreateRequirement(game2.Id, operatingSystem.Id),
            CreateRequirement(game3.Id, operatingSystem.Id)
        );

        await database.Context.SaveChangesAsync();

        var service = new SystemRequirementService(database.Context);

        var result = await service.GetSystemRequirementsAsync(
            2, 2, null, "id", false);

        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(2, result.Page);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(2, result.TotalPages);
        Assert.Single(result.Data);
    }

    [Fact]
    public async Task GetSystemRequirementsAsync_FiltersRequirementsByProcessor()
    {
        await using var database = await TestDatabase.CreateAsync();

        var operatingSystem = await CreateOperatingSystemAsync(database);

        var game1 = await CreateGameAsync(database, "Game One");
        var game2 = await CreateGameAsync(database, "Game Two");
        var game3 = await CreateGameAsync(database, "Game Three");

        database.Context.SystemRequirements.AddRange(
            CreateRequirement(
                game1.Id, operatingSystem.Id,
                processor: "Intel Core i7"),

            CreateRequirement(
                game2.Id, operatingSystem.Id,
                processor: "AMD Ryzen 5"),

            CreateRequirement(
                game3.Id, operatingSystem.Id,
                processor: "Intel Core i9")
        );

        await database.Context.SaveChangesAsync();

        var service = new SystemRequirementService(database.Context);

        var result = await service.GetSystemRequirementsAsync(
            1, 10, "Intel", "id", false);

        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(2, result.Data.Count());

        Assert.All(result.Data, sr =>
            Assert.Contains("Intel", sr.Processor));
    }

    [Fact]
    public async Task GetSystemRequirementsAsync_FiltersRequirementsByGraphics()
    {
        await using var database = await TestDatabase.CreateAsync();

        var operatingSystem = await CreateOperatingSystemAsync(database);

        var game1 = await CreateGameAsync(database, "Game One");
        var game2 = await CreateGameAsync(database, "Game Two");
        var game3 = await CreateGameAsync(database, "Game Three");

        database.Context.SystemRequirements.AddRange(
            CreateRequirement(
                game1.Id, operatingSystem.Id,
                graphics: "NVIDIA RTX 3060"),

            CreateRequirement(
                game2.Id, operatingSystem.Id,
                graphics: "AMD Radeon RX 6700"),

            CreateRequirement(
                game3.Id, operatingSystem.Id,
                graphics: "NVIDIA RTX 4070")
        );

        await database.Context.SaveChangesAsync();

        var service = new SystemRequirementService(database.Context);

        var result = await service.GetSystemRequirementsAsync(
            1, 10, "NVIDIA", "id", false);

        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(2, result.Data.Count());

        Assert.All(result.Data, sr =>
            Assert.Contains("NVIDIA", sr.Graphics));
    }

    [Fact]
    public async Task GetSystemRequirementsAsync_ReturnsRequirementsInDescendingMemoryOrder()
    {
        await using var database = await TestDatabase.CreateAsync();

        var operatingSystem = await CreateOperatingSystemAsync(database);

        var game1 = await CreateGameAsync(database, "Game One");
        var game2 = await CreateGameAsync(database, "Game Two");
        var game3 = await CreateGameAsync(database, "Game Three");

        database.Context.SystemRequirements.AddRange(
            CreateRequirement(game1.Id, operatingSystem.Id, memoryGB: 8),
            CreateRequirement(game2.Id, operatingSystem.Id, memoryGB: 16),
            CreateRequirement(game3.Id, operatingSystem.Id, memoryGB: 32)
        );

        await database.Context.SaveChangesAsync();

        var service = new SystemRequirementService(database.Context);

        var result = await service.GetSystemRequirementsAsync(
            1, 10, null, "memoryGB", true);

        var memoryValues = result.Data
            .Select(sr => sr.MemoryGB)
            .ToList();

        Assert.Equal(
            memoryValues.OrderByDescending(memory => memory),
            memoryValues);
    }

    [Fact]
    public async Task GetSystemRequirementsAsync_ReturnsRequirementsInAscendingLevelOrder()
    {
        await using var database = await TestDatabase.CreateAsync();

        var operatingSystem = await CreateOperatingSystemAsync(database);

        var game1 = await CreateGameAsync(database, "Game One");
        var game2 = await CreateGameAsync(database, "Game Two");

        database.Context.SystemRequirements.AddRange(
            CreateRequirement(
                game1.Id,
                operatingSystem.Id,
                level: SystemRequirementLevel.Recommended),

            CreateRequirement(
                game2.Id,
                operatingSystem.Id,
                level: SystemRequirementLevel.Minimum)
        );

        await database.Context.SaveChangesAsync();

        var service = new SystemRequirementService(database.Context);

        var result = await service.GetSystemRequirementsAsync(
            1, 10, null, "level", false);

        var levels = result.Data.Select(sr => sr.Level).ToList();

        Assert.Equal(
            levels.OrderBy(level => level),
            levels);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetSystemRequirementsAsync_ThrowsInvalidRequestException_WhenPageIsInvalid(
        int page)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new SystemRequirementService(database.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetSystemRequirementsAsync(
                page, 10, null, "id", false));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    public async Task GetSystemRequirementsAsync_ThrowsInvalidRequestException_WhenPageSizeIsInvalid(
        int pageSize)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new SystemRequirementService(database.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetSystemRequirementsAsync(
                1, pageSize, null, "id", false));
    }
}
