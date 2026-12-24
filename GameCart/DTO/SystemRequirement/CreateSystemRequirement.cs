using System.ComponentModel.DataAnnotations;
using GameCart.Models;

namespace GameCart.DTOs.SystemRequirement;

public class CreateSystemRequirementDto
{
    [Range(1, int.MaxValue)]
    public int GameId { get; set; }

    [Range(1, int.MaxValue)]
    public int OperatingSystemId { get; set; }

    [EnumDataType(typeof(SystemRequirementLevel))]
    public SystemRequirementLevel Level { get; set; }

    [StringLength(200)]
    public string Processor { get; set; } = string.Empty;

    [Range(1, 1024)]
    public int MemoryGB { get; set; }

    [StringLength(200)]
    public string Graphics { get; set; } = string.Empty;

    [Range(1, 10000)]
    public int StorageGB { get; set; }
}