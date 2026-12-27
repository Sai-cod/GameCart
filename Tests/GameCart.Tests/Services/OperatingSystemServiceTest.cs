
using GameCart.Models;
using GameCart.Services;
using GameCart.Tests.Database;
using GameCart.Exceptions;
using GameCart.DTOs.OperatingSystem;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GameCart.Tests.Services;

public class OperatingSystemServiceTests
{
    // GET OPERATING SYSTEM BY ID

    [Fact]
    public async Task GetOperatingSystemByIdAsync_ReturnsOperatingSystem_WhenItExists()
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        var operatingSystem = new GameOperatingSystem
        {
            Name = "Windows 11"
        };

        database.Context.OperatingSystems.Add(operatingSystem);
        await database.Context.SaveChangesAsync();

        var service = new OperatingSystemService(database.Context);

        // Act
        var result = await service.GetOperatingSystemByIdAsync(
            operatingSystem.Id);

        // Assert
        Assert.Equal(operatingSystem.Id, result.Id);
        Assert.Equal("Windows 11", result.Name);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetOperatingSystemByIdAsync_ThrowsInvalidRequestException_WhenIdIsInvalid(
        int id)
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        var service = new OperatingSystemService(database.Context);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetOperatingSystemByIdAsync(id));
    }

    [Fact]
    public async Task GetOperatingSystemByIdAsync_ThrowsResourceNotFoundException_WhenOperatingSystemDoesNotExist()
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        var service = new OperatingSystemService(database.Context);

        // Act & Assert
        await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.GetOperatingSystemByIdAsync(999));
    }

    // CREATE OPERATING SYSTEM

    [Fact]
    public async Task CreateOperatingSystemAsync_CreatesOperatingSystem_WhenDataIsValid()
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        var service = new OperatingSystemService(database.Context);

        var createDto = new CreateOperatingSystemDto
        {
            Name = "Windows 11"
        };

        // Act
        var result = await service.CreateOperatingSystemAsync(createDto);

        // Assert
        Assert.True(result.Id > 0);
        Assert.Equal("Windows 11", result.Name);

        var savedOperatingSystem = await database.Context.OperatingSystems
            .FirstOrDefaultAsync(os => os.Id == result.Id);

        Assert.NotNull(savedOperatingSystem);
        Assert.Equal("Windows 11", savedOperatingSystem.Name);
    }

    // UPDATE OPERATING SYSTEM

    [Fact]
    public async Task UpdateOperatingSystemAsync_UpdatesOperatingSystem_WhenItExists()
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        var operatingSystem = new GameOperatingSystem
        {
            Name = "Windows 10"
        };

        database.Context.OperatingSystems.Add(operatingSystem);
        await database.Context.SaveChangesAsync();

        var service = new OperatingSystemService(database.Context);

        var updateDto = new UpdateOperatingSystemDto
        {
            Name = "Windows 11"
        };

        // Act
        await service.UpdateOperatingSystemAsync(
            operatingSystem.Id,
            updateDto);

        // Assert
        var updatedOperatingSystem =
            await database.Context.OperatingSystems
                .FindAsync(operatingSystem.Id);

        Assert.NotNull(updatedOperatingSystem);
        Assert.Equal("Windows 11", updatedOperatingSystem.Name);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UpdateOperatingSystemAsync_ThrowsInvalidRequestException_WhenIdIsInvalid(
        int id)
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        var service = new OperatingSystemService(database.Context);

        var updateDto = new UpdateOperatingSystemDto
        {
            Name = "Windows 11"
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.UpdateOperatingSystemAsync(id, updateDto));
    }

    [Fact]
    public async Task UpdateOperatingSystemAsync_ThrowsResourceNotFoundException_WhenOperatingSystemDoesNotExist()
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        var service = new OperatingSystemService(database.Context);

        var updateDto = new UpdateOperatingSystemDto
        {
            Name = "Windows 11"
        };

        // Act & Assert
        await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.UpdateOperatingSystemAsync(999, updateDto));
    }

    // DELETE OPERATING SYSTEM

    [Fact]
    public async Task DeleteOperatingSystemAsync_DeletesOperatingSystem_WhenItExists()
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        var operatingSystem = new GameOperatingSystem
        {
            Name = "Windows 10"
        };

        database.Context.OperatingSystems.Add(operatingSystem);
        await database.Context.SaveChangesAsync();

        var service = new OperatingSystemService(database.Context);

        // Act
        await service.DeleteOperatingSystemAsync(operatingSystem.Id);

        // Assert
        var deletedOperatingSystem =
            await database.Context.OperatingSystems
                .FindAsync(operatingSystem.Id);

        Assert.Null(deletedOperatingSystem);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DeleteOperatingSystemAsync_ThrowsInvalidRequestException_WhenIdIsInvalid(
        int id)
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        var service = new OperatingSystemService(database.Context);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.DeleteOperatingSystemAsync(id));
    }

    [Fact]
    public async Task DeleteOperatingSystemAsync_ThrowsResourceNotFoundException_WhenOperatingSystemDoesNotExist()
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        var service = new OperatingSystemService(database.Context);

        // Act & Assert
        await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.DeleteOperatingSystemAsync(999));
    }

    // GET ALL OPERATING SYSTEMS

    [Fact]
    public async Task GetOperatingSystemsAsync_ReturnsAllOperatingSystems()
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        database.Context.OperatingSystems.AddRange(
            new GameOperatingSystem { Name = "Windows 11" },
            new GameOperatingSystem { Name = "Linux" },
            new GameOperatingSystem { Name = "macOS" }
        );

        await database.Context.SaveChangesAsync();

        var service = new OperatingSystemService(database.Context);

        // Act
        var result = await service.GetOperatingSystemsAsync(
            1, 10, null, "name", false);

        // Assert
        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(1, result.TotalPages);
        Assert.Equal(3, result.Data.Count());
    }

    [Fact]
    public async Task GetOperatingSystemsAsync_ReturnsCorrectPage_WhenPaginationIsApplied()
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        database.Context.OperatingSystems.AddRange(
            new GameOperatingSystem { Name = "Windows 11" },
            new GameOperatingSystem { Name = "Linux" },
            new GameOperatingSystem { Name = "macOS" }
        );

        await database.Context.SaveChangesAsync();

        var service = new OperatingSystemService(database.Context);

        // Act
        var result = await service.GetOperatingSystemsAsync(
            2, 2, null, "name", false);

        // Assert
        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(2, result.Page);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(2, result.TotalPages);
        Assert.Single(result.Data);
    }

    [Fact]
    public async Task GetOperatingSystemsAsync_FiltersOperatingSystemsBySearchTerm()
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        database.Context.OperatingSystems.AddRange(
            new GameOperatingSystem { Name = "Windows 11" },
            new GameOperatingSystem { Name = "Windows 10" },
            new GameOperatingSystem { Name = "Linux" }
        );

        await database.Context.SaveChangesAsync();

        var service = new OperatingSystemService(database.Context);

        // Act
        var result = await service.GetOperatingSystemsAsync(
            1, 10, "Windows", "name", false);

        // Assert
        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(2, result.Data.Count());
        Assert.All(result.Data, os =>
            Assert.Contains("Windows", os.Name));
    }

    [Fact]
    public async Task GetOperatingSystemsAsync_ReturnsOperatingSystemsInDescendingNameOrder()
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        database.Context.OperatingSystems.AddRange(
            new GameOperatingSystem { Name = "Linux" },
            new GameOperatingSystem { Name = "Windows" },
            new GameOperatingSystem { Name = "macOS" }
        );

        await database.Context.SaveChangesAsync();

        var service = new OperatingSystemService(database.Context);

        // Act
        var result = await service.GetOperatingSystemsAsync(
            1, 10, null, "name", true);

        // Assert
        var names = result.Data.Select(os => os.Name).ToList();

        Assert.Equal(
            new[] { "macOS", "Windows", "Linux" },
            names);
    }

    [Fact]
    public async Task GetOperatingSystemsAsync_ReturnsOperatingSystemsInAscendingIdOrder()
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        database.Context.OperatingSystems.AddRange(
            new GameOperatingSystem { Name = "Windows" },
            new GameOperatingSystem { Name = "Linux" },
            new GameOperatingSystem { Name = "macOS" }
        );

        await database.Context.SaveChangesAsync();

        var service = new OperatingSystemService(database.Context);

        // Act
        var result = await service.GetOperatingSystemsAsync(
            1, 10, null, "id", false);

        // Assert
        var ids = result.Data.Select(os => os.Id).ToList();

        Assert.Equal(ids.OrderBy(id => id), ids);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetOperatingSystemsAsync_ThrowsInvalidRequestException_WhenPageIsInvalid(
        int page)
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        var service = new OperatingSystemService(database.Context);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetOperatingSystemsAsync(
                page, 10, null, "name", false));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    public async Task GetOperatingSystemsAsync_ThrowsInvalidRequestException_WhenPageSizeIsInvalid(
        int pageSize)
    {
        // Arrange
        await using var database = await TestDatabase.CreateAsync();

        var service = new OperatingSystemService(database.Context);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetOperatingSystemsAsync(
                1, pageSize, null, "name", false));
    }
}
