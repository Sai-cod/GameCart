
using GameCart.DTOs.Common;
using GameCart.DTOs.SystemRequirement;
using GameCart.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameCart.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SystemRequirementsController(
    ISystemRequirementService systemRequirementService) : ControllerBase
{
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
        var requirements =
            await systemRequirementService.GetSystemRequirementsAsync(
                page,
                pageSize,
                search,
                sortBy,
                descending);

        return Ok(requirements);
    }

    // GET: api/systemrequirements/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<SystemRequirementDto>>
        GetSystemRequirement(int id)
    {
        var requirement =
            await systemRequirementService.GetSystemRequirementByIdAsync(id);

        return Ok(requirement);
    }

    // POST: api/systemrequirements
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SystemRequirementDto>>
        CreateSystemRequirement(
            CreateSystemRequirementDto createSystemRequirementDto)
    {
        var requirement =
            await systemRequirementService.CreateSystemRequirementAsync(
                createSystemRequirementDto);

        return CreatedAtAction(
            nameof(GetSystemRequirement),
            new { id = requirement.Id },
            requirement);
    }

    // PUT: api/systemrequirements/1
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateSystemRequirement(
        int id,
        UpdateSystemRequirementDto updateSystemRequirementDto)
    {
        await systemRequirementService.UpdateSystemRequirementAsync(
            id,
            updateSystemRequirementDto);

        return NoContent();
    }

    // DELETE: api/systemrequirements/1
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteSystemRequirement(int id)
    {
        await systemRequirementService.DeleteSystemRequirementAsync(id);

        return NoContent();
    }
}
