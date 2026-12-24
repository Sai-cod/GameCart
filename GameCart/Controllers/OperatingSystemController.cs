
using GameCart.Data;
using GameCart.DTOs.OperatingSystem;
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
    public async Task<ActionResult<IEnumerable<OperatingSystemDto>>> GetOperatingSystems()
    {
        var operatingSystems = await context.OperatingSystems
            .Select(os => new OperatingSystemDto
            {
                Id = os.Id,
                Name = os.Name
            })
            .ToListAsync();

        return Ok(operatingSystems);
    }

    // GET: api/operatingsystems/1
    [HttpGet("{id}")]
    public async Task<ActionResult<OperatingSystemDto>> GetOperatingSystem(int id)
    {
        var operatingSystem = await context.OperatingSystems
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
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOperatingSystem(
        int id,
        UpdateOperatingSystemDto updateOperatingSystemDto)
    {
        var operatingSystem = await context.OperatingSystems.FindAsync(id);

        if (operatingSystem is null)
            return NotFound();

        operatingSystem.Name = updateOperatingSystemDto.Name;

        await context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/operatingsystems/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOperatingSystem(int id)
    {
        var operatingSystem = await context.OperatingSystems.FindAsync(id);

        if (operatingSystem is null)
            return NotFound();

        context.OperatingSystems.Remove(operatingSystem);

        await context.SaveChangesAsync();

        return NoContent();
    }
}
