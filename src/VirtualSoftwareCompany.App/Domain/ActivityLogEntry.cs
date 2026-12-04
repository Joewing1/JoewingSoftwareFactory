using System.ComponentModel.DataAnnotations;

namespace VirtualSoftwareCompany.App.Domain;

/// <summary>
/// Immutable audit/activity event recorded by the platform.
/// </summary>
public sealed class ActivityLogEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid? ProjectId { get; set; }

    public Guid? ProjectTaskId { get; set; }

    [Required]
    [MaxLength(80)]
    public string EventType { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Message { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Actor { get; set; } = "User";

    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}
