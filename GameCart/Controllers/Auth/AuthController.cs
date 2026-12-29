
using GameCart.Services;
using GameCart.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameCart.Controllers.Auth;

[ApiController]
[Route("api/auth")]
public class AuthController(
    IWindowsUserRoleService windowsUserRoleService,
    IJwtTokenService jwtTokenService) : ControllerBase
{
    [HttpGet("windows-token")]
    [Authorize(AuthenticationSchemes = NegotiateDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetWindowsToken()
    {
        // Get authenticated Windows username
        var windowsUsername = User.Identity?.Name;

        if (string.IsNullOrWhiteSpace(windowsUsername))
        {
            return Unauthorized(new
            {
                message = "Windows authentication failed."
            });
        }

        // Retrieve role from SQL Server
        var role = await windowsUserRoleService.GetRoleAsync(
            windowsUsername);

        if (role is null)
        {
            return Forbid();
        }

        // Generate JWT
        var token = jwtTokenService.GenerateToken(
            windowsUsername,
            role);

        return Ok(new
        {
            accessToken = token,
            tokenType = "Bearer",
            expiresIn = 3600,
            username = windowsUsername,
            role
        });
    }

    [HttpGet("admin-only")]
    [Authorize(Roles = "Admin")]
    public IActionResult AdminOnly()
    {
        return Ok(new
        {
            message = "Welcome Admin! You have access to this endpoint."
        });
    }
}
