
namespace GameCart.Models;

public class WindowsUserRole
{
    public int Id { get; set; }

    public string WindowsUsername { get; set; } = null!;

    public string Role { get; set; } = null!;

    public bool IsActive { get; set; } = true;
}
