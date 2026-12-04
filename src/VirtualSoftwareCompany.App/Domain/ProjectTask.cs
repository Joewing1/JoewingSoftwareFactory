using System.ComponentModel.DataAnnotations;

namespace VirtualSoftwareCompany.App.Domain;

public enum ProjectTaskStatus
{
    Pending = 0,
    InProgress = 1,
    Blocked = 2,
    Completed = 3,
    Cancelled = 4
}

public enum TaskPriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}

/// <summary>
/// Represents a unit of work associated with a project.
/// </summary>
public sealed class ProjectTask
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ProjectId { get; set; }

    public Project? Project { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    public ProjectTaskStatus Status { get; set; } = ProjectTaskStatus.Pending;

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    [MaxLength(100)]
    public string? AssignedAgent { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
