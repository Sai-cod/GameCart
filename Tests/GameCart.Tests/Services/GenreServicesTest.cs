
using GameCart.Models;
using GameCart.Services;
using GameCart.Tests.Database;
using GameCart.Exceptions;
using GameCart.DTO.Genre;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GameCart.Tests.Services;

public class GenreServiceTests
{
    // ==========================================
    // GET GENRE BY ID
    // ==========================================

    [Fact]
    public async Task GetGenreByIdAsync_ReturnsGenre_WhenGenreExists()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Genres.Add(new Genre
        {
            Name = "Action"
        });

        await database.Context.SaveChangesAsync();

        var service = new GenreService(database.Context);

        var result = await service.GetGenreByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Action", result.Name);
    }

    [Fact]
    public async Task GetGenreByIdAsync_ThrowsBadRequest_WhenIdIsInvalid()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GenreService(database.Context);

        var exception = await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetGenreByIdAsync(0));

        Assert.Equal("Invalid genre ID.", exception.Message);
    }

    [Fact]
    public async Task GetGenreByIdAsync_ThrowsNotFound_WhenGenreDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GenreService(database.Context);

        var exception = await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.GetGenreByIdAsync(100));

        Assert.Equal("Genre not found.", exception.Message);
    }

    // ==========================================
    // CREATE GENRE
    // ==========================================

    [Fact]
    public async Task CreateGenreAsync_CreatesGenre_WhenDataIsValid()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GenreService(database.Context);

        var createGenreDto = new CreateGenreDto
        {
            Name = "Action"
        };

        var result = await service.CreateGenreAsync(createGenreDto);

        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        Assert.Equal("Action", result.Name);

        var savedGenre = await database.Context.Genres.FindAsync(result.Id);

        Assert.NotNull(savedGenre);
        Assert.Equal("Action", savedGenre.Name);
    }

    [Fact]
    public async Task CreateGenreAsync_TrimsWhitespace_WhenGenreNameContainsSpaces()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GenreService(database.Context);

        var createGenreDto = new CreateGenreDto
        {
            Name = "  Action  "
        };

        var result = await service.CreateGenreAsync(createGenreDto);

        Assert.Equal("Action", result.Name);
    }

    [Fact]
    public async Task CreateGenreAsync_ThrowsConflict_WhenGenreAlreadyExists()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Genres.Add(new Genre
        {
            Name = "Action"
        });

        await database.Context.SaveChangesAsync();

        var service = new GenreService(database.Context);

        var createGenreDto = new CreateGenreDto
        {
            Name = "Action"
        };

        var exception = await Assert.ThrowsAsync<ResourceConflictException>(
            () => service.CreateGenreAsync(createGenreDto));

        Assert.Equal(
            "A genre with this name already exists.",
            exception.Message);
    }

    // ==========================================
    // UPDATE GENRE
    // ==========================================

    [Fact]
    public async Task UpdateGenreAsync_UpdatesGenre_WhenDataIsValid()
    {
        await using var database = await TestDatabase.CreateAsync();

        var genre = new Genre
        {
            Name = "Action"
        };

        database.Context.Genres.Add(genre);
        await database.Context.SaveChangesAsync();

        var service = new GenreService(database.Context);

        var updateGenreDto = new UpdateGenreDto
        {
            Name = "Adventure"
        };

        await service.UpdateGenreAsync(genre.Id, updateGenreDto);

        var updatedGenre = await database.Context.Genres.FindAsync(genre.Id);

        Assert.NotNull(updatedGenre);
        Assert.Equal("Adventure", updatedGenre.Name);
    }

    [Fact]
    public async Task UpdateGenreAsync_ThrowsBadRequest_WhenIdIsInvalid()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GenreService(database.Context);

        var updateGenreDto = new UpdateGenreDto
        {
            Name = "Adventure"
        };

        var exception = await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.UpdateGenreAsync(0, updateGenreDto));

        Assert.Equal("Invalid genre ID.", exception.Message);
    }

    [Fact]
    public async Task UpdateGenreAsync_ThrowsNotFound_WhenGenreDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GenreService(database.Context);

        var updateGenreDto = new UpdateGenreDto
        {
            Name = "Adventure"
        };

        var exception = await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.UpdateGenreAsync(100, updateGenreDto));

        Assert.Equal("Genre not found.", exception.Message);
    }

    [Fact]
    public async Task UpdateGenreAsync_ThrowsConflict_WhenNameAlreadyExists()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Genres.AddRange(
            new Genre { Name = "Action" },
            new Genre { Name = "Adventure" }
        );

        await database.Context.SaveChangesAsync();

        var genreToUpdate = await database.Context.Genres
            .FirstAsync(g => g.Name == "Action");

        var service = new GenreService(database.Context);

        var updateGenreDto = new UpdateGenreDto
        {
            Name = "Adventure"
        };

        var exception = await Assert.ThrowsAsync<ResourceConflictException>(
            () => service.UpdateGenreAsync(genreToUpdate.Id, updateGenreDto));

        Assert.Equal(
            "A genre with this name already exists.",
            exception.Message);
    }

    // ==========================================
    // DELETE GENRE
    // ==========================================

    [Fact]
    public async Task DeleteGenreAsync_DeletesGenre_WhenGenreExists()
    {
        await using var database = await TestDatabase.CreateAsync();

        var genre = new Genre
        {
            Name = "Action"
        };

        database.Context.Genres.Add(genre);
        await database.Context.SaveChangesAsync();

        var service = new GenreService(database.Context);

        await service.DeleteGenreAsync(genre.Id);

        var deletedGenre = await database.Context.Genres
            .FindAsync(genre.Id);

        Assert.Null(deletedGenre);
    }

    [Fact]
    public async Task DeleteGenreAsync_ThrowsBadRequest_WhenIdIsInvalid()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GenreService(database.Context);

        var exception = await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.DeleteGenreAsync(0));

        Assert.Equal("Invalid genre ID.", exception.Message);
    }

    [Fact]
    public async Task DeleteGenreAsync_ThrowsNotFound_WhenGenreDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GenreService(database.Context);

        var exception = await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.DeleteGenreAsync(100));

        Assert.Equal("Genre not found.", exception.Message);
    }

    [Fact]
    public async Task DeleteGenreAsync_ThrowsConflict_WhenGenreIsUsedByGames()
    {
        await using var database = await TestDatabase.CreateAsync();

        var company = new Company
        {
            Name = "Rockstar Games"
        };

        var genre = new Genre
        {
            Name = "Action"
        };

        database.Context.Companies.Add(company);
        database.Context.Genres.Add(genre);

        await database.Context.SaveChangesAsync();

        var game = new Game
        {
            Name = "GTA V",
            ReleaseDate = new DateOnly(2013, 9, 17),
            GenreId = genre.Id,
            DeveloperId = company.Id,
            PublisherId = company.Id,
            CreatedAt = DateTime.UtcNow
        };

        database.Context.Games.Add(game);
        await database.Context.SaveChangesAsync();

        // Simulate a fresh DbContext by clearing tracked entities.
        database.Context.ChangeTracker.Clear();

        var service = new GenreService(database.Context);

        var exception = await Assert.ThrowsAsync<ResourceConflictException>(
            () => service.DeleteGenreAsync(genre.Id));

        Assert.Equal(
            "This genre cannot be deleted because it is being used by one or more games.",
            exception.Message);
    }

    // ==========================================
    // GET ALL GENRES - PAGINATION, SEARCH & SORTING
    // ==========================================

    [Fact]
    public async Task GetGenresAsync_ReturnsAllGenres()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Genres.AddRange(
            new Genre { Name = "Action" },
            new Genre { Name = "Adventure" },
            new Genre { Name = "Racing" }
        );

        await database.Context.SaveChangesAsync();

        var service = new GenreService(database.Context);

        var result = await service.GetGenresAsync(
            1, 10, null, "name", false);

        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(3, result.Data.Count());

        Assert.Equal(
            new[] { "Action", "Adventure", "Racing" },
            result.Data.Select(g => g.Name).ToArray());
    }

    [Fact]
    public async Task GetGenresAsync_ReturnsCorrectPage()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Genres.AddRange(
            new Genre { Name = "Action" },
            new Genre { Name = "Adventure" },
            new Genre { Name = "Racing" },
            new Genre { Name = "Sports" },
            new Genre { Name = "Strategy" }
        );

        await database.Context.SaveChangesAsync();

        var service = new GenreService(database.Context);

        var result = await service.GetGenresAsync(
            2, 2, null, "name", false);

        Assert.Equal(2, result.Page);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(5, result.TotalRecords);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(2, result.Data.Count());

        Assert.Equal(
            new[] { "Racing", "Sports" },
            result.Data.Select(g => g.Name).ToArray());
    }

    [Fact]
    public async Task GetGenresAsync_FiltersGenresBySearchTerm()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Genres.AddRange(
            new Genre { Name = "Action" },
            new Genre { Name = "Action RPG" },
            new Genre { Name = "Racing" }
        );

        await database.Context.SaveChangesAsync();

        var service = new GenreService(database.Context);

        var result = await service.GetGenresAsync(
            1, 10, "Action", "name", false);

        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(2, result.Data.Count());
    }

    [Fact]
    public async Task GetGenresAsync_SortsGenresDescending()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Genres.AddRange(
            new Genre { Name = "Action" },
            new Genre { Name = "Adventure" },
            new Genre { Name = "Racing" }
        );

        await database.Context.SaveChangesAsync();

        var service = new GenreService(database.Context);

        var result = await service.GetGenresAsync(
            1, 10, null, "name", true);

        Assert.Equal(
            new[] { "Racing", "Adventure", "Action" },
            result.Data.Select(g => g.Name).ToArray());
    }

    [Fact]
    public async Task GetGenresAsync_ThrowsException_WhenPageIsInvalid()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GenreService(database.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetGenresAsync(
                0, 10, null, "name", false));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task GetGenresAsync_ThrowsException_WhenPageSizeIsInvalid(
        int pageSize)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new GenreService(database.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetGenresAsync(
                1, pageSize, null, "name", false));
    }
}
