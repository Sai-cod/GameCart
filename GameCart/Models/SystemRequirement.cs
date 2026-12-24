namespace GameCart.Models;

public class SystemRequirement
{
    public int Id { get; set; }

    public int GameId { get; set; }

    public int OperatingSystemId { get; set; }

    public SystemRequirementLevel Level { get; set; }

    public string Processor { get; set; } = null!;

    public int MemoryGB { get; set; }

    public string Graphics { get; set; } = null!;

    public int StorageGB { get; set; }

    // Navigation Properties
    public Game Game { get; set; } = null!;

    public GameOperatingSystem OperatingSystem { get; set; } = null!;
}