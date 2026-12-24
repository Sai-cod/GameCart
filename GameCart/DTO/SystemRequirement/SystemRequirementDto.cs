using GameCart.Models;

namespace GameCart.DTOs.SystemRequirement;

public class SystemRequirementDto
{
    public int Id { get; set; }

    public int GameId { get; set; }

    public int OperatingSystemId { get; set; }

    public SystemRequirementLevel Level { get; set; }

    public string Processor { get; set; } = string.Empty;

    public int MemoryGB { get; set; }

    public string Graphics { get; set; } = string.Empty;

    public int StorageGB { get; set; }
}