using System.ComponentModel.DataAnnotations;

namespace VirtualSoftwareCompany.App.Domain;

public enum RequestClassification
{
    NewProject = 0,
    ExistingProjectFeature = 1,
    CrossProjectIntegration = 2,
    TechnicalImprovement = 3,
    ResearchOrFeasibility = 4,
    PendingIdea = 5
}

public enum DiscoveryStatus
{
    Draft = 0,
    ReadyForApproval = 1,
    Approved = 2,
    Rejected = 3
}

/// <summary>
/// Captures functional discovery inputs and the generated Project Brief before creating a project.
/// </summary>
public sealed class ProjectDiscovery
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    public RequestClassification Classification { get; set; } = RequestClassification.NewProject;

    [Required]
    [MaxLength(2000)]
    public string ProblemStatement { get; set; } = string.Empty;

    [MaxLength(500)]
    public string TargetUsers { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string ExpectedOutcome { get; set; } = string.Empty;

    [MaxLength(500)]
    public string DirectObjectives { get; set; } = string.Empty;

    [MaxLength(500)]
    public string IndirectObjectives { get; set; } = string.Empty;

    [MaxLength(300)]
    public string TechPreferences { get; set; } = string.Empty;

    [MaxLength(500)]
    public string ConstraintsAndBudget { get; set; } = string.Empty;

    public Guid? RelatedProjectId { get; set; }

    [MaxLength(4000)]
    public string GeneratedBrief { get; set; } = string.Empty;

    public DiscoveryStatus Status { get; set; } = DiscoveryStatus.ReadyForApproval;

    public Guid? CreatedProjectId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
