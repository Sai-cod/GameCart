using GameCart.Data;
using GameCart.DTOs.SystemRequirement;
using GameCart.DTOs.Common;
using GameCart.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SystemRequirementsController : ControllerBase
{
    private readonly GameCartContext _context;

    public SystemRequirementsController(GameCartContext context)
    {
        _context = context;
    }

    // GET: api/systemrequirements
    [HttpGet]
    public async Task<ActionResult<PagedResponseDto<SystemRequirementDto>>>
        GetSystemRequirements(
            int page = 1,
            int pageSize = 10,
            string? search = null,
            string sortBy = "id",
            bool descending = false)
    {
        // Validate pagination parameters
        if (page < 1)
            return BadRequest("Page must be greater than 0.");

        if (pageSize < 1 || pageSize > 100)
            return BadRequest("Page size must be between 1 and 100.");

        // Base query
        IQueryable<SystemRequirement> query =
            _context.SystemRequirements.AsNoTracking();

        // Search by processor or graphics
        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchTerm = search.Trim();

            query = query.Where(sr =>
                sr.Processor.Contains(searchTerm) ||
                sr.Graphics.Contains(searchTerm));
        }

        // Get total records before pagination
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

        // Prepare paginated response
        var response = new PagedResponseDto<SystemRequirementDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize),
            Data = requirements
        };

        return Ok(response);
    }

    // GET: api/systemrequirements/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<SystemRequirementDto>>
        GetSystemRequirement(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid system requirement ID.");

        var requirement = await _context.SystemRequirements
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
            return NotFound();

        return Ok(requirement);
    }

    // POST: api/systemrequirements
    [HttpPost]
    public async Task<ActionResult<SystemRequirementDto>>
        CreateSystemRequirement(
            CreateSystemRequirementDto createSystemRequirementDto)
    {
        var gameExists = await _context.Games
            .AnyAsync(g => g.Id == createSystemRequirementDto.GameId);

        if (!gameExists)
            return BadRequest("The specified game does not exist.");

        var operatingSystemExists = await _context.OperatingSystems
            .AnyAsync(os =>
                os.Id == createSystemRequirementDto.OperatingSystemId);

        if (!operatingSystemExists)
            return BadRequest("The specified operating system does not exist.");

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

        _context.SystemRequirements.Add(requirement);

        await _context.SaveChangesAsync();

        var requirementDto = new SystemRequirementDto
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

        return CreatedAtAction(
            nameof(GetSystemRequirement),
            new { id = requirement.Id },
            requirementDto);
    }

    // PUT: api/systemrequirements/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateSystemRequirement(
        int id,
        UpdateSystemRequirementDto updateSystemRequirementDto)
    {
        if (id <= 0)
            return BadRequest("Invalid system requirement ID.");

        var requirement = await _context.SystemRequirements
            .FindAsync(id);

        if (requirement is null)
            return NotFound();

        var operatingSystemExists = await _context.OperatingSystems
            .AnyAsync(os =>
                os.Id == updateSystemRequirementDto.OperatingSystemId);

        if (!operatingSystemExists)
            return BadRequest("The specified operating system does not exist.");

        requirement.OperatingSystemId =
            updateSystemRequirementDto.OperatingSystemId;

        requirement.Level = updateSystemRequirementDto.Level;
        requirement.Processor = updateSystemRequirementDto.Processor;
        requirement.MemoryGB = updateSystemRequirementDto.MemoryGB;
        requirement.Graphics = updateSystemRequirementDto.Graphics;
        requirement.StorageGB = updateSystemRequirementDto.StorageGB;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/systemrequirements/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteSystemRequirement(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid system requirement ID.");

        var requirement = await _context.SystemRequirements
            .FindAsync(id);

        if (requirement is null)
            return NotFound();

        _context.SystemRequirements.Remove(requirement);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}