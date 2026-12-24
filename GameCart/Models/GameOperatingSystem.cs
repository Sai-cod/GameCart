namespace GameCart.Models;

public class GameOperatingSystem
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    // Navigation Property
    public ICollection<SystemRequirement> SystemRequirements { get; set; }
        = new List<SystemRequirement>();
}