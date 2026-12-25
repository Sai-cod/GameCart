using GameCart.DTOs.Common;
using GameCart.DTOs.OperatingSystem;

namespace GameCart.Services.Interfaces;

public interface IOperatingSystemService
{
    Task<PagedResponseDto<OperatingSystemDto>> GetOperatingSystemsAsync(
        int page,
        int pageSize,
        string? search,
        string sortBy,
        bool descending);

    Task<OperatingSystemDto> GetOperatingSystemByIdAsync(int id);

    Task<OperatingSystemDto> CreateOperatingSystemAsync(
        CreateOperatingSystemDto createOperatingSystemDto);

    Task UpdateOperatingSystemAsync(
        int id,
        UpdateOperatingSystemDto updateOperatingSystemDto);

    Task DeleteOperatingSystemAsync(int id);
}