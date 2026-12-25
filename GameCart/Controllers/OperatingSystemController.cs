
using GameCart.Data;
using GameCart.DTOs.OperatingSystem;
using GameCart.DTOs.Common;
using GameCart.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OperatingSystemsController(GameCartContext context) : ControllerBase
{
    // GET: api/operatingsystems
    [HttpGet]
    public async Task<ActionResult<PagedResponseDto<OperatingSystemDto>>> GetOperatingSystems(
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
        IQueryable<GameOperatingSystem> query = context.OperatingSystems
            .AsNoTracking();

        // 3. Search operating systems by name
        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchTerm = search.Trim();

            query = query.Where(os =>
                os.Name.Contains(searchTerm));
        }

        // 4. Get total records before pagination
        int totalRecords = await query.CountAsync();

        // 5. Apply sorting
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

        // 6. Add secondary sorting
        orderedQuery = orderedQuery.ThenBy(os => os.Id);

        // 7. Apply pagination and project into DTOs
        var operatingSystems = await orderedQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(os => new OperatingSystemDto
            {
                Id = os.Id,
                Name = os.Name
            })
            .ToListAsync();

        // 8. Construct paginated response
        var response = new PagedResponseDto<OperatingSystemDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize),
            Data = operatingSystems
        };

        return Ok(response);
    }

    // GET: api/operatingsystems/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OperatingSystemDto>> GetOperatingSystem(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid operating system ID.");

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
            return NotFound();

        return Ok(operatingSystem);
    }

    // POST: api/operatingsystems
    [HttpPost]
    public async Task<ActionResult<OperatingSystemDto>> CreateOperatingSystem(
        CreateOperatingSystemDto createOperatingSystemDto)
    {
        var operatingSystem = new GameOperatingSystem
        {
            Name = createOperatingSystemDto.Name
        };

        context.OperatingSystems.Add(operatingSystem);

        await context.SaveChangesAsync();

        var operatingSystemDto = new OperatingSystemDto
        {
            Id = operatingSystem.Id,
            Name = operatingSystem.Name
        };

        return CreatedAtAction(
            nameof(GetOperatingSystem),
            new { id = operatingSystem.Id },
            operatingSystemDto);
    }

    // PUT: api/operatingsystems/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateOperatingSystem(
        int id,
        UpdateOperatingSystemDto updateOperatingSystemDto)
    {
        if (id <= 0)
            return BadRequest("Invalid operating system ID.");

        var operatingSystem = await context.OperatingSystems.FindAsync(id);

        if (operatingSystem is null)
            return NotFound();

        operatingSystem.Name = updateOperatingSystemDto.Name;

        await context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/operatingsystems/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteOperatingSystem(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid operating system ID.");

        var operatingSystem = await context.OperatingSystems.FindAsync(id);

        if (operatingSystem is null)
            return NotFound();

        context.OperatingSystems.Remove(operatingSystem);

        await context.SaveChangesAsync();

        return NoContent();
    }
}
