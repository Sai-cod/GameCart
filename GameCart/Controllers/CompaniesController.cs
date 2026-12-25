
using GameCart.Data;
using GameCart.DTOs.Company;
using GameCart.DTOs.Common;
using GameCart.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CompaniesController(GameCartContext context) : ControllerBase
{
    // GET: api/companies
    [HttpGet]
    public async Task<ActionResult<PagedResponseDto<CompanyDto>>> GetCompanies(
        int page = 1,
        int pageSize = 10,
        string? search = null,
        string sortBy = "name",
        bool descending = false)
    {
        // 1. Validate pagination parameters
        if (page < 1)
            return BadRequest("Page must be greater than 0.");

        if (pageSize < 1 || pageSize > 100)
            return BadRequest("Page size must be between 1 and 100.");

        // 2. Start building the query
        IQueryable<Company> query = context.Companies
            .AsNoTracking();

        // 3. Search companies by name or website
        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchTerm = search.Trim();

            query = query.Where(company =>
                company.Name.Contains(searchTerm) ||
                (company.Website != null &&
                 company.Website.Contains(searchTerm)));
        }

        // 4. Get total records before pagination
        int totalRecords = await query.CountAsync();

        // 5. Apply sorting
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

        // 6. Add secondary sorting for consistent pagination
        orderedQuery = orderedQuery.ThenBy(company => company.Id);

        // 7. Apply pagination and project into DTOs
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

        // 8. Construct paginated response
        var response = new PagedResponseDto<CompanyDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize),
            Data = companies
        };

        return Ok(response);
    }

    // GET: api/companies/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CompanyDto>> GetCompany(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid company ID.");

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

        if (company is null)
            return NotFound();

        return Ok(company);
    }

    // POST: api/companies
    [HttpPost]
    public async Task<ActionResult<CompanyDto>> CreateCompany(
        CreateCompanyDto createCompanyDto)
    {
        var company = new Company
        {
            Name = createCompanyDto.Name,
            Website = createCompanyDto.Website
        };

        context.Companies.Add(company);

        await context.SaveChangesAsync();

        var companyDto = new CompanyDto
        {
            Id = company.Id,
            Name = company.Name,
            Website = company.Website
        };

        return CreatedAtAction(
            nameof(GetCompany),
            new { id = company.Id },
            companyDto);
    }

    // PUT: api/companies/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCompany(
        int id,
        UpdateCompanyDto updateCompanyDto)
    {
        if (id <= 0)
            return BadRequest("Invalid company ID.");

        var company = await context.Companies.FindAsync(id);

        if (company is null)
            return NotFound();

        company.Name = updateCompanyDto.Name;
        company.Website = updateCompanyDto.Website;

        await context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/companies/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCompany(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid company ID.");

        var company = await context.Companies.FindAsync(id);

        if (company is null)
            return NotFound();

        context.Companies.Remove(company);

        await context.SaveChangesAsync();

        return NoContent();
    }
}
