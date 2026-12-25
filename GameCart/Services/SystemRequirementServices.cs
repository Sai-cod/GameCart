using GameCart.Data;
using GameCart.DTOs.Common;
using GameCart.DTOs.SystemRequirement;
using GameCart.Exceptions;
using GameCart.Models;
using GameCart.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Services;

public sealed class SystemRequirementService(GameCartContext context)
    : ISystemRequirementService
{
    public async Task<PagedResponseDto<SystemRequirementDto>>
        GetSystemRequirementsAsync(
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
        IQueryable<SystemRequirement> query =
            context.SystemRequirements.AsNoTracking();

        // Search by processor or graphics
        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchTerm = search.Trim();

            query = query.Where(sr =>
                sr.Processor.Contains(searchTerm) ||
                sr.Graphics.Contains(searchTerm));
        }

        // Total records before pagination
        int totalRecords = await query.CountAsync();

        // Sorting
        IOrderedQueryable<SystemRequirement> orderedQuery =
            (sortBy ?? "id").Trim().ToLowerInvariant() switch
            {
                "id" => descending
                    ? query.OrderByDescending(sr => sr.Id)
                    : query.OrderBy(sr => sr.Id),

                "gameid" => descending
                    ? query.OrderByDescending(sr => sr.GameId)
                    : query.OrderBy(sr => sr.GameId),

                "operatingsystemid" => descending
                    ? query.OrderByDescending(sr => sr.OperatingSystemId)
                    : query.OrderBy(sr => sr.OperatingSystemId),

                "memorygb" => descending
                    ? query.OrderByDescending(sr => sr.MemoryGB)
                    : query.OrderBy(sr => sr.MemoryGB),

                "storagegb" => descending
                    ? query.OrderByDescending(sr => sr.StorageGB)
                    : query.OrderBy(sr => sr.StorageGB),

                "processor" => descending
                    ? query.OrderByDescending(sr => sr.Processor)
                    : query.OrderBy(sr => sr.Processor),

                "graphics" => descending
                    ? query.OrderByDescending(sr => sr.Graphics)
                    : query.OrderBy(sr => sr.Graphics),

                "level" => descending
                    ? query.OrderByDescending(sr => sr.Level)
                    : query.OrderBy(sr => sr.Level),

                _ => descending
                    ? query.OrderByDescending(sr => sr.Id)
                    : query.OrderBy(sr => sr.Id)
            };

        // Secondary sorting for consistent results
        orderedQuery = orderedQuery.ThenBy(sr => sr.Id);

        // Pagination and DTO projection
        var requirements = await orderedQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(sr => new SystemRequirementDto
            {
                Id = sr.Id,
                GameId = sr.GameId,
                OperatingSystemId = sr.OperatingSystemId,
                Level = sr.Level,
                Processor = sr.Processor,
                MemoryGB = sr.MemoryGB,
                Graphics = sr.Graphics,
                StorageGB = sr.StorageGB
            })
            .ToListAsync();

        return new PagedResponseDto<SystemRequirementDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize),
            Data = requirements
        };
    }

    public async Task<SystemRequirementDto> GetSystemRequirementByIdAsync(
        int id)
    {
        if (id <= 0)
            throw new InvalidRequestException(
                "Invalid system requirement ID.");

        var requirement = await context.SystemRequirements
            .AsNoTracking()
            .Where(sr => sr.Id == id)
            .Select(sr => new SystemRequirementDto
            {
                Id = sr.Id,
                GameId = sr.GameId,
                OperatingSystemId = sr.OperatingSystemId,
                Level = sr.Level,
                Processor = sr.Processor,
                MemoryGB = sr.MemoryGB,
                Graphics = sr.Graphics,
                StorageGB = sr.StorageGB
            })
            .FirstOrDefaultAsync();

        if (requirement is null)
            throw new ResourceNotFoundException(
                "System requirement not found.");

        return requirement;
    }

    public async Task<SystemRequirementDto> CreateSystemRequirementAsync(
        CreateSystemRequirementDto createSystemRequirementDto)
    {
        // Check whether the game exists
        bool gameExists = await context.Games
            .AnyAsync(g => g.Id == createSystemRequirementDto.GameId);

        if (!gameExists)
            throw new InvalidRequestException(
                "The specified game does not exist.");

        // Check whether the operating system exists
        bool operatingSystemExists = await context.OperatingSystems
            .AnyAsync(os =>
                os.Id == createSystemRequirementDto.OperatingSystemId);

        if (!operatingSystemExists)
            throw new InvalidRequestException(
                "The specified operating system does not exist.");

        var requirement = new SystemRequirement
        {
            GameId = createSystemRequirementDto.GameId,
            OperatingSystemId = createSystemRequirementDto.OperatingSystemId,
            Level = createSystemRequirementDto.Level,
            Processor = createSystemRequirementDto.Processor,
            MemoryGB = createSystemRequirementDto.MemoryGB,
            Graphics = createSystemRequirementDto.Graphics,
            StorageGB = createSystemRequirementDto.StorageGB
        };

        context.SystemRequirements.Add(requirement);

        await context.SaveChangesAsync();

        return new SystemRequirementDto
        {
            Id = requirement.Id,
            GameId = requirement.GameId,
            OperatingSystemId = requirement.OperatingSystemId,
            Level = requirement.Level,
            Processor = requirement.Processor,
            MemoryGB = requirement.MemoryGB,
            Graphics = requirement.Graphics,
            StorageGB = requirement.StorageGB
        };
    }

    public async Task UpdateSystemRequirementAsync(
        int id,
        UpdateSystemRequirementDto updateSystemRequirementDto)
    {
        if (id <= 0)
            throw new InvalidRequestException(
                "Invalid system requirement ID.");

        var requirement = await context.SystemRequirements
            .FindAsync(id);

        if (requirement is null)
            throw new ResourceNotFoundException(
                "System requirement not found.");

        // Validate the operating system
        bool operatingSystemExists = await context.OperatingSystems
            .AnyAsync(os =>
                os.Id == updateSystemRequirementDto.OperatingSystemId);

        if (!operatingSystemExists)
            throw new InvalidRequestException(
                "The specified operating system does not exist.");

        requirement.OperatingSystemId =
            updateSystemRequirementDto.OperatingSystemId;

        requirement.Level = updateSystemRequirementDto.Level;
        requirement.Processor = updateSystemRequirementDto.Processor;
        requirement.MemoryGB = updateSystemRequirementDto.MemoryGB;
        requirement.Graphics = updateSystemRequirementDto.Graphics;
        requirement.StorageGB = updateSystemRequirementDto.StorageGB;

        await context.SaveChangesAsync();
    }

    public async Task DeleteSystemRequirementAsync(int id)
    {
        if (id <= 0)
            throw new InvalidRequestException(
                "Invalid system requirement ID.");

        var requirement = await context.SystemRequirements
            .FindAsync(id);

        if (requirement is null)
            throw new ResourceNotFoundException(
                "System requirement not found.");

        context.SystemRequirements.Remove(requirement);

        await context.SaveChangesAsync();
    }
}