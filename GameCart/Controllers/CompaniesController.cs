
using GameCart.DTOs.Company;
using GameCart.DTOs.Common;
using GameCart.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameCart.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CompaniesController(ICompanyService companyService)
    : ControllerBase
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
        var companies = await companyService.GetCompaniesAsync(
            page,
            pageSize,
            search,
            sortBy,
            descending);

        return Ok(companies);
    }

    // GET: api/companies/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CompanyDto>> GetCompany(int id)
    {
        var company = await companyService.GetCompanyByIdAsync(id);

        return Ok(company);
    }

    // POST: api/companies
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CompanyDto>> CreateCompany(
        CreateCompanyDto createCompanyDto)
    {
        var company = await companyService.CreateCompanyAsync(
            createCompanyDto);

        return CreatedAtAction(
            nameof(GetCompany),
            new { id = company.Id },
            company);
    }

    // PUT: api/companies/1
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateCompany(
        int id,
        UpdateCompanyDto updateCompanyDto)
    {
        await companyService.UpdateCompanyAsync(
            id,
            updateCompanyDto);

        return NoContent();
    }

    // DELETE: api/companies/1
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCompany(int id)
    {
        await companyService.DeleteCompanyAsync(id);

        return NoContent();
    }
}
