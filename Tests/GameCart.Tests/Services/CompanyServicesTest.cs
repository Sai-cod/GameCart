
using GameCart.Models;
using GameCart.Services;
using GameCart.Tests.Database;
using GameCart.Exceptions;
using GameCart.DTOs.Company;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GameCart.Tests.Services;

public class CompanyServiceTests
{
    // ==========================================
    // GET COMPANY BY ID
    // ==========================================

    [Fact]
    public async Task GetCompanyByIdAsync_ReturnsCompany_WhenCompanyExists()
    {
        await using var database = await TestDatabase.CreateAsync();

        var company = new Company
        {
            Name = "Rockstar Games",
            Website = "https://www.rockstargames.com"
        };

        database.Context.Companies.Add(company);
        await database.Context.SaveChangesAsync();

        var service = new CompanyService(database.Context);

        var result = await service.GetCompanyByIdAsync(company.Id);

        Assert.NotNull(result);
        Assert.Equal(company.Id, result.Id);
        Assert.Equal("Rockstar Games", result.Name);
        Assert.Equal("https://www.rockstargames.com", result.Website);
    }

    [Fact]
    public async Task GetCompanyByIdAsync_ThrowsBadRequest_WhenIdIsInvalid()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new CompanyService(database.Context);

        var exception = await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetCompanyByIdAsync(0));

        Assert.Equal("Invalid company ID.", exception.Message);
    }

    [Fact]
    public async Task GetCompanyByIdAsync_ThrowsNotFound_WhenCompanyDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new CompanyService(database.Context);

        var exception = await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.GetCompanyByIdAsync(100));

        Assert.Equal("Company not found.", exception.Message);
    }

    // ==========================================
    // CREATE COMPANY
    // ==========================================

    [Fact]
    public async Task CreateCompanyAsync_CreatesCompany_WhenDataIsValid()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new CompanyService(database.Context);

        var createCompanyDto = new CreateCompanyDto
        {
            Name = "Rockstar Games",
            Website = "https://www.rockstargames.com"
        };

        var result = await service.CreateCompanyAsync(createCompanyDto);

        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        Assert.Equal("Rockstar Games", result.Name);
        Assert.Equal("https://www.rockstargames.com", result.Website);

        var savedCompany = await database.Context.Companies
            .FindAsync(result.Id);

        Assert.NotNull(savedCompany);
        Assert.Equal("Rockstar Games", savedCompany.Name);
    }

    [Fact]
    public async Task CreateCompanyAsync_CreatesCompany_WhenWebsiteIsNull()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new CompanyService(database.Context);

        var createCompanyDto = new CreateCompanyDto
        {
            Name = "Valve",
            Website = null
        };

        var result = await service.CreateCompanyAsync(createCompanyDto);

        Assert.Equal("Valve", result.Name);
        Assert.Null(result.Website);
    }

    // ==========================================
    // UPDATE COMPANY
    // ==========================================

    [Fact]
    public async Task UpdateCompanyAsync_UpdatesCompany_WhenDataIsValid()
    {
        await using var database = await TestDatabase.CreateAsync();

        var company = new Company
        {
            Name = "Rockstar Games",
            Website = "https://www.rockstargames.com"
        };

        database.Context.Companies.Add(company);
        await database.Context.SaveChangesAsync();

        var service = new CompanyService(database.Context);

        var updateCompanyDto = new UpdateCompanyDto
        {
            Name = "Rockstar North",
            Website = "https://www.rockstarnorth.com"
        };

        await service.UpdateCompanyAsync(company.Id, updateCompanyDto);

        var updatedCompany = await database.Context.Companies
            .FindAsync(company.Id);

        Assert.NotNull(updatedCompany);
        Assert.Equal("Rockstar North", updatedCompany.Name);
        Assert.Equal("https://www.rockstarnorth.com", updatedCompany.Website);
    }

    [Fact]
    public async Task UpdateCompanyAsync_ThrowsBadRequest_WhenIdIsInvalid()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new CompanyService(database.Context);

        var updateCompanyDto = new UpdateCompanyDto
        {
            Name = "Valve",
            Website = null
        };

        var exception = await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.UpdateCompanyAsync(0, updateCompanyDto));

        Assert.Equal("Invalid company ID.", exception.Message);
    }

    [Fact]
    public async Task UpdateCompanyAsync_ThrowsNotFound_WhenCompanyDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new CompanyService(database.Context);

        var updateCompanyDto = new UpdateCompanyDto
        {
            Name = "Valve",
            Website = null
        };

        var exception = await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.UpdateCompanyAsync(100, updateCompanyDto));

        Assert.Equal("Company not found.", exception.Message);
    }

    // ==========================================
    // DELETE COMPANY
    // ==========================================

    [Fact]
    public async Task DeleteCompanyAsync_DeletesCompany_WhenCompanyExists()
    {
        await using var database = await TestDatabase.CreateAsync();

        var company = new Company
        {
            Name = "Valve"
        };

        database.Context.Companies.Add(company);
        await database.Context.SaveChangesAsync();

        var service = new CompanyService(database.Context);

        await service.DeleteCompanyAsync(company.Id);

        var deletedCompany = await database.Context.Companies
            .FindAsync(company.Id);

        Assert.Null(deletedCompany);
    }

    [Fact]
    public async Task DeleteCompanyAsync_ThrowsBadRequest_WhenIdIsInvalid()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new CompanyService(database.Context);

        var exception = await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.DeleteCompanyAsync(0));

        Assert.Equal("Invalid company ID.", exception.Message);
    }

    [Fact]
    public async Task DeleteCompanyAsync_ThrowsNotFound_WhenCompanyDoesNotExist()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new CompanyService(database.Context);

        var exception = await Assert.ThrowsAsync<ResourceNotFoundException>(
            () => service.DeleteCompanyAsync(100));

        Assert.Equal("Company not found.", exception.Message);
    }

    [Fact]
    public async Task DeleteCompanyAsync_ThrowsException_WhenCompanyIsUsedByGames()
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

        database.Context.ChangeTracker.Clear();

        var service = new CompanyService(database.Context);

        await Assert.ThrowsAsync<DbUpdateException>(
            () => service.DeleteCompanyAsync(company.Id));
    }

    // ==========================================
    // GET ALL COMPANIES
    // ==========================================

    [Fact]
    public async Task GetCompaniesAsync_ReturnsAllCompanies()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Companies.AddRange(
            new Company { Name = "Valve" },
            new Company { Name = "Rockstar Games" },
            new Company { Name = "Ubisoft" }
        );

        await database.Context.SaveChangesAsync();

        var service = new CompanyService(database.Context);

        var result = await service.GetCompaniesAsync(
            1, 10, null, "name", false);

        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(3, result.Data.Count());

        Assert.Equal(
            new[] { "Rockstar Games", "Ubisoft", "Valve" },
            result.Data.Select(c => c.Name).ToArray());
    }

    [Fact]
    public async Task GetCompaniesAsync_ReturnsCorrectPage()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Companies.AddRange(
            new Company { Name = "Company A" },
            new Company { Name = "Company B" },
            new Company { Name = "Company C" },
            new Company { Name = "Company D" },
            new Company { Name = "Company E" }
        );

        await database.Context.SaveChangesAsync();

        var service = new CompanyService(database.Context);

        var result = await service.GetCompaniesAsync(
            2, 2, null, "name", false);

        Assert.Equal(2, result.Page);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(5, result.TotalRecords);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(2, result.Data.Count());

        Assert.Equal(
            new[] { "Company C", "Company D" },
            result.Data.Select(c => c.Name).ToArray());
    }

    [Fact]
    public async Task GetCompaniesAsync_FiltersCompaniesByName()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Companies.AddRange(
            new Company { Name = "Rockstar Games" },
            new Company { Name = "Rockstar North" },
            new Company { Name = "Valve" }
        );

        await database.Context.SaveChangesAsync();

        var service = new CompanyService(database.Context);

        var result = await service.GetCompaniesAsync(
            1, 10, "Rockstar", "name", false);

        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(2, result.Data.Count());
    }

    [Fact]
    public async Task GetCompaniesAsync_FiltersCompaniesByWebsite()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Companies.AddRange(
            new Company
            {
                Name = "Company A",
                Website = "https://example.com"
            },
            new Company
            {
                Name = "Company B",
                Website = "https://example.org"
            },
            new Company
            {
                Name = "Company C",
                Website = null
            }
        );

        await database.Context.SaveChangesAsync();

        var service = new CompanyService(database.Context);

        var result = await service.GetCompaniesAsync(
            1, 10, "example.com", "name", false);

        Assert.Single(result.Data);
        Assert.Equal("Company A", result.Data.First().Name);
    }

    [Fact]
    public async Task GetCompaniesAsync_SortsCompaniesDescending()
    {
        await using var database = await TestDatabase.CreateAsync();

        database.Context.Companies.AddRange(
            new Company { Name = "Company A" },
            new Company { Name = "Company B" },
            new Company { Name = "Company C" }
        );

        await database.Context.SaveChangesAsync();

        var service = new CompanyService(database.Context);

        var result = await service.GetCompaniesAsync(
            1, 10, null, "name", true);

        Assert.Equal(
            new[] { "Company C", "Company B", "Company A" },
            result.Data.Select(c => c.Name).ToArray());
    }

    [Fact]
    public async Task GetCompaniesAsync_ThrowsException_WhenPageIsInvalid()
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new CompanyService(database.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetCompaniesAsync(
                0, 10, null, "name", false));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task GetCompaniesAsync_ThrowsException_WhenPageSizeIsInvalid(
        int pageSize)
    {
        await using var database = await TestDatabase.CreateAsync();

        var service = new CompanyService(database.Context);

        await Assert.ThrowsAsync<InvalidRequestException>(
            () => service.GetCompaniesAsync(
                1, pageSize, null, "name", false));
    }
}
