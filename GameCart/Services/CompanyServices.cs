
using GameCart.Data;
using GameCart.DTOs.Company;
using GameCart.DTOs.Common;
using GameCart.Exceptions;
using GameCart.Models;
using GameCart.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Services;

public sealed class CompanyService(GameCartContext context)
    : ICompanyService
{
    // GET ALL COMPANIES
    public async Task<PagedResponseDto<CompanyDto>> GetCompaniesAsync(
        int page,
        int pageSize,
        string? search,
        string sortBy,
        bool descending)
    {
        // Validate pagination
        if (page < 1)
            throw new InvalidRequestException(
                "Page must be greater than 0.");

        if (pageSize < 1 || pageSize > 100)
            throw new InvalidRequestException(
                "Page size must be between 1 and 100.");

        // Start query
        IQueryable<Company> query = context.Companies.AsNoTracking();

        // Search by name or website
        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchTerm = search.Trim();

            query = query.Where(company =>
                company.Name.Contains(searchTerm) ||
                (company.Website != null &&
                 company.Website.Contains(searchTerm)));
        }

        // Count before pagination
        int totalRecords = await query.CountAsync();

        // Sorting
        IOrderedQueryable<Company> orderedQuery =
            (sortBy ?? "name").Trim().ToLowerInvariant() switch
            {
                "id" => descending
                    ? query.OrderByDescending(company => company.Id)
                    : query.OrderBy(company => company.Id),

                "website" => descending
                    ? query.OrderByDescending(company => company.Website)
                    : query.OrderBy(company => company.Website),

                "name" => descending
                    ? query.OrderByDescending(company => company.Name)
                    : query.OrderBy(company => company.Name),

                _ => descending
                    ? query.OrderByDescending(company => company.Name)
                    : query.OrderBy(company => company.Name)
            };

        // Stable ordering for pagination
        orderedQuery = orderedQuery.ThenBy(company => company.Id);

        // Pagination and DTO projection
        var companies = await orderedQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(company => new CompanyDto
            {
                Id = company.Id,
                Name = company.Name,
                Website = company.Website
            })
            .ToListAsync();

        return new PagedResponseDto<CompanyDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize),
            Data = companies
        };
    }

    // GET COMPANY BY ID
    public async Task<CompanyDto> GetCompanyByIdAsync(int id)
    {
        if (id <= 0)
            throw new InvalidRequestException(
                "Invalid company ID.");

        var company = await context.Companies
            .AsNoTracking()
            .Where(company => company.Id == id)
            .Select(company => new CompanyDto
            {
                Id = company.Id,
                Name = company.Name,
                Website = company.Website
            })
            .FirstOrDefaultAsync();

        return company ?? throw new ResourceNotFoundException(
            "Company not found.");
    }

    // CREATE COMPANY
    public async Task<CompanyDto> CreateCompanyAsync(
        CreateCompanyDto createCompanyDto)
    {
        var company = new Company
        {
            Name = createCompanyDto.Name,
            Website = createCompanyDto.Website
        };

        context.Companies.Add(company);

        await context.SaveChangesAsync();

        return new CompanyDto
        {
            Id = company.Id,
            Name = company.Name,
            Website = company.Website
        };
    }

    // UPDATE COMPANY
    public async Task UpdateCompanyAsync(
        int id,
        UpdateCompanyDto updateCompanyDto)
    {
        if (id <= 0)
            throw new InvalidRequestException(
                "Invalid company ID.");

        var company = await context.Companies.FindAsync(id);

        if (company is null)
            throw new ResourceNotFoundException(
                "Company not found.");

        company.Name = updateCompanyDto.Name;
        company.Website = updateCompanyDto.Website;

        await context.SaveChangesAsync();
    }

    // DELETE COMPANY
    public async Task DeleteCompanyAsync(int id)
    {
        if (id <= 0)
            throw new InvalidRequestException(
                "Invalid company ID.");

        var company = await context.Companies.FindAsync(id);

        if (company is null)
            throw new ResourceNotFoundException(
                "Company not found.");

        context.Companies.Remove(company);

        await context.SaveChangesAsync();
    }
}
