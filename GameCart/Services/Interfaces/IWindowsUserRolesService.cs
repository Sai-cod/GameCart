
namespace GameCart.Services.Interfaces;

public interface IWindowsUserRoleService
{
    Task<string?> GetRoleAsync(string windowsUsername);
}
