using GameCart.Data;
using GameCart.DTOs.Common;
using GameCart.DTOs.OperatingSystem;
using GameCart.Exceptions;
using GameCart.Models;
using GameCart.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Services;

public sealed class OperatingSystemService(GameCartContext context)
    : IOperatingSystemService
{
    public async Task<PagedResponseDto<OperatingSystemDto>>
        GetOperatingSystemsAsync(
            int page,
            int pageSize,
            string? search,
            string sortBy,
            bool descending)
    {
        // Validate pagination parameters
        if (page < 1)
            throw new InvalidRequestException(
                "Page must be greater than 0.");

        if (pageSize < 1 || pageSize > 100)
            throw new InvalidRequestException(
                "Page size must be between 1 and 100.");

        // Base query
        IQueryable<GameOperatingSystem> query =
            context.OperatingSystems.AsNoTracking();

        // Search by name
        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchTerm = search.Trim();

            query = query.Where(os =>
                os.Name.Contains(searchTerm));
        }

        // Total records before pagination
        int totalRecords = await query.CountAsync();

        // Sorting
        IOrderedQueryable<GameOperatingSystem> orderedQuery =
            (sortBy ?? "name").Trim().ToLowerInvariant() switch
            {
                "id" => descending
                    ? query.OrderByDescending(os => os.Id)
                    : query.OrderBy(os => os.Id),

                "name" => descending
                    ? query.OrderByDescending(os => os.Name)
                    : query.OrderBy(os => os.Name),

                _ => descending
                    ? query.OrderByDescending(os => os.Name)
                    : query.OrderBy(os => os.Name)
            };

        // Secondary sorting
        orderedQuery = orderedQuery.ThenBy(os => os.Id);

        // Pagination and DTO projection
        var operatingSystems = await orderedQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(os => new OperatingSystemDto
            {
                Id = os.Id,
                Name = os.Name
            })
            .ToListAsync();

        return new PagedResponseDto<OperatingSystemDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize),
            Data = operatingSystems
        };
    }

    public async Task<OperatingSystemDto> GetOperatingSystemByIdAsync(
        int id)
    {
        if (id <= 0)
            throw new InvalidRequestException(
                "Invalid operating system ID.");

        var operatingSystem = await context.OperatingSystems
            .AsNoTracking()
            .Where(os => os.Id == id)
            .Select(os => new OperatingSystemDto
            {
                Id = os.Id,
                Name = os.Name
            })
            .FirstOrDefaultAsync();

        if (operatingSystem is null)
            throw new ResourceNotFoundException(
                "Operating system not found.");

        return operatingSystem;
    }

    public async Task<OperatingSystemDto> CreateOperatingSystemAsync(
        CreateOperatingSystemDto createOperatingSystemDto)
    {
        var operatingSystem = new GameOperatingSystem
        {
            Name = createOperatingSystemDto.Name
        };

        context.OperatingSystems.Add(operatingSystem);

        await context.SaveChangesAsync();

        return new OperatingSystemDto
        {
            Id = operatingSystem.Id,
            Name = operatingSystem.Name
        };
    }

    public async Task UpdateOperatingSystemAsync(
        int id,
        UpdateOperatingSystemDto updateOperatingSystemDto)
    {
        if (id <= 0)
            throw new InvalidRequestException(
                "Invalid operating system ID.");

        var operatingSystem = await context.OperatingSystems
            .FindAsync(id);

        if (operatingSystem is null)
            throw new ResourceNotFoundException(
                "Operating system not found.");

        operatingSystem.Name = updateOperatingSystemDto.Name;

        await context.SaveChangesAsync();
    }

    public async Task DeleteOperatingSystemAsync(int id)
    {
        if (id <= 0)
            throw new InvalidRequestException(
                "Invalid operating system ID.");

        var operatingSystem = await context.OperatingSystems
            .FindAsync(id);

        if (operatingSystem is null)
            throw new ResourceNotFoundException(
                "Operating system not found.");

        context.OperatingSystems.Remove(operatingSystem);

        await context.SaveChangesAsync();
    }
}