
using GameCart.Models;
using GameCart.Services;
using GameCart.Tests.Database;
using GameCart.Exceptions;
using GameCart.DTOs.Platform;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GameCart.Tests.Services;

public class PlatformServiceTests
{
    // GET PLATFORM BY ID

    [Fact]
    public async Task GetPlatformByIdAsync_ReturnsPlatform_WhenItExists()
    {
        await using var database = await TestDatabase.CreateAsync();

        var platform = new Platform
        {
            Name = "PlayStation 5"
        };

        database.Context.Platforms.Add(platform);
        await database.Context.SaveChangesAsync();

        var service = new PlatformService(database.Context);

        var result = await service.GetPlatformByIdAsync(platform.Id);

        Assert.Equal(platform.Id, result.Id);
        Assert.Equal("PlayStation 5", result.Name);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetPlatformByIdAsync_ThrowsInvalidRequestException_WhenIdIsInvalid(
        int id)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new PlatformService(database.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetPlatformByIdAsync(id));
    }

    [Fact]
    public async Task GetPlatformByIdAsync_ThrowsResourceNotFoundException_WhenPlatformDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new PlatformService(database.Context);

        await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.GetPlatformByIdAsync(999));
    }

    // CREATE PLATFORM

    [Fact]
    public async Task CreatePlatformAsync_CreatesPlatform_WhenDataIsValid()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new PlatformService(database.Context);

        var createDto = new CreatePlatformDto
        {
            Name = "Xbox Series X"
        };

        var result = await service.CreatePlatformAsync(createDto);

        Assert.True(result.Id > 0);
        Assert.Equal("Xbox Series X", result.Name);

        var savedPlatform = await database.Context.Platforms
            .FirstOrDefaultAsync(platform => platform.Id == result.Id);

        Assert.NotNull(savedPlatform);
        Assert.Equal("Xbox Series X", savedPlatform.Name);
    }

    // UPDATE PLATFORM

    [Fact]
    public async Task UpdatePlatformAsync_UpdatesPlatform_WhenItExists()
    {
        await using var database = await TestDatabase.CreateAsync();

        var platform = new Platform
        {
            Name = "PlayStation 4"
        };

        database.Context.Platforms.Add(platform);
        await database.Context.SaveChangesAsync();

        var service = new PlatformService(database.Context);

        var updateDto = new UpdatePlatformDto
        {
            Name = "PlayStation 5"
        };

        await service.UpdatePlatformAsync(platform.Id, updateDto);

        var updatedPlatform = await database.Context.Platforms
            .FindAsync(platform.Id);

        Assert.NotNull(updatedPlatform);
        Assert.Equal("PlayStation 5", updatedPlatform.Name);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UpdatePlatformAsync_ThrowsInvalidRequestException_WhenIdIsInvalid(
        int id)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new PlatformService(database.Context);

        var updateDto = new UpdatePlatformDto
        {
            Name = "PlayStation 5"
        };

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.UpdatePlatformAsync(id, updateDto));
    }

    [Fact]
    public async Task UpdatePlatformAsync_ThrowsResourceNotFoundException_WhenPlatformDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new PlatformService(database.Context);

        var updateDto = new UpdatePlatformDto
        {
            Name = "PlayStation 5"
        };

        await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.UpdatePlatformAsync(999, updateDto));
    }

    // DELETE PLATFORM

    [Fact]
    public async Task DeletePlatformAsync_DeletesPlatform_WhenItExists()
    {
        await using var database = await TestDatabase.CreateAsync();

        var platform = new Platform
        {
            Name = "Nintendo Switch"
        };

        database.Context.Platforms.Add(platform);
        await database.Context.SaveChangesAsync();

        var service = new PlatformService(database.Context);

        await service.DeletePlatformAsync(platform.Id);

        var deletedPlatform = await database.Context.Platforms
            .FindAsync(platform.Id);

        Assert.Null(deletedPlatform);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DeletePlatformAsync_ThrowsInvalidRequestException_WhenIdIsInvalid(
        int id)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new PlatformService(database.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.DeletePlatformAsync(id));
    }

    [Fact]
    public async Task DeletePlatformAsync_ThrowsResourceNotFoundException_WhenPlatformDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new PlatformService(database.Context);

        await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.DeletePlatformAsync(999));
    }

    // GET ALL PLATFORMS

    [Fact]
    public async Task GetPlatformsAsync_ReturnsAllPlatforms()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Platforms.AddRange(
            new Platform { Name = "PlayStation 5" },
            new Platform { Name = "Xbox Series X" },
            new Platform { Name = "Nintendo Switch" }
        );

        await database.Context.SaveChangesAsync();

        var service = new PlatformService(database.Context);

        var result = await service.GetPlatformsAsync(
            1, 10, null, "name", false);

        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(1, result.TotalPages);
        Assert.Equal(3, result.Data.Count());
    }

    [Fact]
    public async Task GetPlatformsAsync_ReturnsCorrectPage_WhenPaginationIsApplied()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Platforms.AddRange(
            new Platform { Name = "PlayStation 5" },
            new Platform { Name = "Xbox Series X" },
            new Platform { Name = "Nintendo Switch" }
        );

        await database.Context.SaveChangesAsync();

        var service = new PlatformService(database.Context);

        var result = await service.GetPlatformsAsync(
            2, 2, null, "name", false);

        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(2, result.Page);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(2, result.TotalPages);
        Assert.Single(result.Data);
    }

    [Fact]
    public async Task GetPlatformsAsync_FiltersPlatformsBySearchTerm()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Platforms.AddRange(
            new Platform { Name = "PlayStation 5" },
            new Platform { Name = "PlayStation 4" },
            new Platform { Name = "Xbox Series X" }
        );

        await database.Context.SaveChangesAsync();

        var service = new PlatformService(database.Context);

        var result = await service.GetPlatformsAsync(
            1, 10, "PlayStation", "name", false);

        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(2, result.Data.Count());

        Assert.All(result.Data, platform =>
            Assert.Contains("PlayStation", platform.Name));
    }

    [Fact]
    public async Task GetPlatformsAsync_ReturnsPlatformsInDescendingNameOrder()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Platforms.AddRange(
            new Platform { Name = "Nintendo Switch" },
            new Platform { Name = "Xbox Series X" },
            new Platform { Name = "PlayStation 5" }
        );

        await database.Context.SaveChangesAsync();

        var service = new PlatformService(database.Context);

        var result = await service.GetPlatformsAsync(
            1, 10, null, "name", true);

        var names = result.Data.Select(platform => platform.Name).ToList();

        Assert.Equal(
            new[] { "Xbox Series X", "PlayStation 5", "Nintendo Switch" },
            names);
    }

    [Fact]
    public async Task GetPlatformsAsync_ReturnsPlatformsInAscendingIdOrder()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Platforms.AddRange(
            new Platform { Name = "Xbox Series X" },
            new Platform { Name = "Nintendo Switch" },
            new Platform { Name = "PlayStation 5" }
        );

        await database.Context.SaveChangesAsync();

        var service = new PlatformService(database.Context);

        var result = await service.GetPlatformsAsync(
            1, 10, null, "id", false);

        var ids = result.Data.Select(platform => platform.Id).ToList();

        Assert.Equal(ids.OrderBy(id => id), ids);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetPlatformsAsync_ThrowsInvalidRequestException_WhenPageIsInvalid(
        int page)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new PlatformService(database.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetPlatformsAsync(
                page, 10, null, "name", false));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    public async Task GetPlatformsAsync_ThrowsInvalidRequestException_WhenPageSizeIsInvalid(
        int pageSize)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new PlatformService(database.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetPlatformsAsync(
                1, pageSize, null, "name", false));
    }
}
