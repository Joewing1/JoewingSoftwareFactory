using System.ComponentModel.DataAnnotations;

namespace VirtualSoftwareCompany.App.Domain;

public enum ProjectStatus
{
    Discovery = 0,
    Planned = 1,
    Active = 2,
    Paused = 3,
    Completed = 4,
    Archived = 5
}

/// <summary>
/// Represents a software project managed by the Virtual Software Company Platform.
/// </summary>
public sealed class Project
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(200)]
    public string TechStack { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? WorkspacePath { get; set; }

    public ProjectStatus Status { get; set; } = ProjectStatus.Discovery;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
