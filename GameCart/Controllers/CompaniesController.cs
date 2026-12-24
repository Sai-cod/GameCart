
using GameCart.Data;
using GameCart.DTOs.Company;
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
    public async Task<ActionResult<IEnumerable<CompanyDto>>> GetCompanies()
    {
        var companies = await context.Companies
            .Select(company => new CompanyDto
            {
                Id = company.Id,
                Name = company.Name,
                Website = company.Website
            })
            .ToListAsync();

        return Ok(companies);
    }

    // GET: api/companies/1
    [HttpGet("{id}")]
    public async Task<ActionResult<CompanyDto>> GetCompany(int id)
    {
        var company = await context.Companies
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
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCompany(
        int id,
        UpdateCompanyDto updateCompanyDto)
    {
        var company = await context.Companies.FindAsync(id);

        if (company is null)
            return NotFound();

        company.Name = updateCompanyDto.Name;
        company.Website = updateCompanyDto.Website;

        await context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/companies/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCompany(int id)
    {
        var company = await context.Companies.FindAsync(id);

        if (company is null)
            return NotFound();

        context.Companies.Remove(company);

        await context.SaveChangesAsync();

        return NoContent();
    }
}
