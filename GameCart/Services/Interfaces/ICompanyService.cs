
using GameCart.DTOs.Company;
using GameCart.DTOs.Common;

namespace GameCart.Services.Interfaces;

public interface ICompanyService
{
    Task<PagedResponseDto<CompanyDto>> GetCompaniesAsync(
        int page,
        int pageSize,
        string? search,
        string sortBy,
        bool descending);

    Task<CompanyDto> GetCompanyByIdAsync(int id);

    Task<CompanyDto> CreateCompanyAsync(
        CreateCompanyDto createCompanyDto);

    Task UpdateCompanyAsync(
        int id,
        UpdateCompanyDto updateCompanyDto);

    Task DeleteCompanyAsync(int id);
}
