
using GameCart.Data;
using GameCart.DTOs.SystemRequirement;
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
    public async Task<ActionResult<IEnumerable<SystemRequirementDto>>> GetSystemRequirements()
    {
        var requirements = await _context.SystemRequirements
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

        return Ok(requirements);
    }

    // GET: api/systemrequirements/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<SystemRequirementDto>> GetSystemRequirement(int id)
    {
        var requirement = await _context.SystemRequirements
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

        if (requirement == null)
        {
            return NotFound();
        }

        return Ok(requirement);
    }

    // POST: api/systemrequirements
    [HttpPost]
    public async Task<ActionResult<SystemRequirementDto>> CreateSystemRequirement(
        CreateSystemRequirementDto createSystemRequirementDto)
    {
        var gameExists = await _context.Games
            .AnyAsync(g => g.Id == createSystemRequirementDto.GameId);

        if (!gameExists)
        {
            return BadRequest("The specified game does not exist.");
        }

        var operatingSystemExists = await _context.OperatingSystems
            .AnyAsync(os => os.Id == createSystemRequirementDto.OperatingSystemId);

        if (!operatingSystemExists)
        {
            return BadRequest("The specified operating system does not exist.");
        }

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

    // PUT: api/systemrequirements/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSystemRequirement(
        int id,
        UpdateSystemRequirementDto updateSystemRequirementDto)
    {
        var requirement = await _context.SystemRequirements
            .FindAsync(id);

        if (requirement == null)
        {
            return NotFound();
        }

        var operatingSystemExists = await _context.OperatingSystems
            .AnyAsync(os => os.Id == updateSystemRequirementDto.OperatingSystemId);

        if (!operatingSystemExists)
        {
            return BadRequest("The specified operating system does not exist.");
        }

        requirement.OperatingSystemId = updateSystemRequirementDto.OperatingSystemId;
        requirement.Level = updateSystemRequirementDto.Level;
        requirement.Processor = updateSystemRequirementDto.Processor;
        requirement.MemoryGB = updateSystemRequirementDto.MemoryGB;
        requirement.Graphics = updateSystemRequirementDto.Graphics;
        requirement.StorageGB = updateSystemRequirementDto.StorageGB;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/systemrequirements/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSystemRequirement(int id)
    {
        var requirement = await _context.SystemRequirements
            .FindAsync(id);

        if (requirement == null)
        {
            return NotFound();
        }

        _context.SystemRequirements.Remove(requirement);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}
