using GameCart.DTOs.Common;
using GameCart.DTOs.SystemRequirement;

namespace GameCart.Services.Interfaces;

public interface ISystemRequirementService
{
    Task<PagedResponseDto<SystemRequirementDto>>
        GetSystemRequirementsAsync(
            int page,
            int pageSize,
            string? search,
            string sortBy,
            bool descending);

    Task<SystemRequirementDto> GetSystemRequirementByIdAsync(int id);

    Task<SystemRequirementDto> CreateSystemRequirementAsync(
        CreateSystemRequirementDto createSystemRequirementDto);

    Task UpdateSystemRequirementAsync(
        int id,
        UpdateSystemRequirementDto updateSystemRequirementDto);

    Task DeleteSystemRequirementAsync(int id);
}