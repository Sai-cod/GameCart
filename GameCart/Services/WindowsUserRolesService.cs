
using GameCart.Data;
using GameCart.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Services;

public sealed class WindowsUserRoleService(
    GameCartContext context) : IWindowsUserRoleService
{
    public async Task<string?> GetRoleAsync(string windowsUsername)
    {
        return await context.WindowsUserRoles
            .AsNoTracking()
            .Where(x =>
                x.WindowsUsername == windowsUsername &&
                x.IsActive)
            .Select(x => x.Role)
            .SingleOrDefaultAsync();
    }
}
