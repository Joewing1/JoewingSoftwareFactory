using System.ComponentModel.DataAnnotations;

namespace VirtualSoftwareCompany.App.Domain;

/// <summary>
/// Represents an AI agent profile registered in the platform catalog.
/// </summary>
public sealed class AgentDefinition
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Role { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? PreferredModel { get; set; }

    public bool IsEnabled { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
