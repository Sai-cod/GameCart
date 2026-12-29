
using GameCart.DTOs.Common;
using GameCart.DTOs.OperatingSystem;
using GameCart.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameCart.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OperatingSystemsController(
    IOperatingSystemService operatingSystemService) : ControllerBase
{
    // GET: api/operatingsystems
    [HttpGet]
    public async Task<ActionResult<PagedResponseDto<OperatingSystemDto>>>
        GetOperatingSystems(
            int page = 1,
            int pageSize = 10,
            string? search = null,
            string sortBy = "name",
            bool descending = false)
    {
        var operatingSystems =
            await operatingSystemService.GetOperatingSystemsAsync(
                page,
                pageSize,
                search,
                sortBy,
                descending);

        return Ok(operatingSystems);
    }

    // GET: api/operatingsystems/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OperatingSystemDto>>
        GetOperatingSystem(int id)
    {
        var operatingSystem =
            await operatingSystemService.GetOperatingSystemByIdAsync(id);

        return Ok(operatingSystem);
    }

    // POST: api/operatingsystems
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<OperatingSystemDto>>
        CreateOperatingSystem(
            CreateOperatingSystemDto createOperatingSystemDto)
    {
        var operatingSystem =
            await operatingSystemService.CreateOperatingSystemAsync(
                createOperatingSystemDto);

        return CreatedAtAction(
            nameof(GetOperatingSystem),
            new { id = operatingSystem.Id },
            operatingSystem);
    }

    // PUT: api/operatingsystems/1
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateOperatingSystem(
        int id,
        UpdateOperatingSystemDto updateOperatingSystemDto)
    {
        await operatingSystemService.UpdateOperatingSystemAsync(
            id,
            updateOperatingSystemDto);

        return NoContent();
    }

    // DELETE: api/operatingsystems/1
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteOperatingSystem(int id)
    {
        await operatingSystemService.DeleteOperatingSystemAsync(id);

        return NoContent();
    }
}
