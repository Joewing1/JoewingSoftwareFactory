using System.Text;
using Microsoft.EntityFrameworkCore;
using VirtualSoftwareCompany.App.Domain;

namespace VirtualSoftwareCompany.App.Persistence;

/// <summary>
/// Application service for conducting project discovery and converting approved briefs into projects.
/// </summary>
public sealed class DiscoveryService(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<IReadOnlyList<ProjectDiscovery>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        return await db.ProjectDiscoveries
            .AsNoTracking()
            .OrderByDescending(d => d.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<ProjectDiscovery> CreateAsync(
        string title,
        RequestClassification classification,
        string problemStatement,
        string? targetUsers = null,
        string? expectedOutcome = null,
        string? directObjectives = null,
        string? indirectObjectives = null,
        string? techPreferences = null,
        string? constraintsAndBudget = null,
        Guid? relatedProjectId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(problemStatement);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        string? relatedProjectName = null;
        if (relatedProjectId.HasValue)
        {
            relatedProjectName = await db.Projects
                .AsNoTracking()
                .Where(p => p.Id == relatedProjectId.Value)
                .Select(p => p.Name)
                .FirstOrDefaultAsync(cancellationToken);
        }

        var now = DateTime.UtcNow;
        var discovery = new ProjectDiscovery
        {
            Title = title.Trim(),
            Classification = classification,
            ProblemStatement = problemStatement.Trim(),
            TargetUsers = targetUsers?.Trim() ?? string.Empty,
            ExpectedOutcome = expectedOutcome?.Trim() ?? string.Empty,
            DirectObjectives = directObjectives?.Trim() ?? string.Empty,
            IndirectObjectives = indirectObjectives?.Trim() ?? string.Empty,
            TechPreferences = techPreferences?.Trim() ?? string.Empty,
            ConstraintsAndBudget = constraintsAndBudget?.Trim() ?? string.Empty,
            RelatedProjectId = relatedProjectName is null ? null : relatedProjectId,
            Status = DiscoveryStatus.ReadyForApproval,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        discovery.GeneratedBrief = BuildProjectBrief(discovery, relatedProjectName);

        db.ProjectDiscoveries.Add(discovery);
        db.ActivityLogEntries.Add(new ActivityLogEntry
        {
            ProjectId = discovery.RelatedProjectId,
            EventType = "DiscoveryCreated",
            Message = $"Descoberta \"{discovery.Title}\" ({discovery.Classification}) preparada per a revisió.",
            TimestampUtc = now
        });

        await db.SaveChangesAsync(cancellationToken);
        return discovery;
    }

    public async Task<Project?> ApproveAndCreateProjectAsync(Guid discoveryId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var discovery = await db.ProjectDiscoveries.FirstOrDefaultAsync(d => d.Id == discoveryId, cancellationToken);
        if (discovery is null)
        {
            return null;
        }

        if (discovery.CreatedProjectId.HasValue)
        {
            return await db.Projects
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == discovery.CreatedProjectId.Value, cancellationToken);
        }

        var now = DateTime.UtcNow;
        var project = new Project
        {
            Name = discovery.Title,
            Description = discovery.ProblemStatement,
            TechStack = discovery.TechPreferences,
            Status = ProjectStatus.Planned,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        db.Projects.Add(project);

        var starterTasks = new[]
        {
            new ProjectTask
            {
                ProjectId = project.Id,
                Title = "Revisar i validar requisits funcionals",
                Description = "Confirmar casos d'ús, objectius i criteris d'acceptació del Project Brief.",
                Priority = TaskPriority.High,
                AssignedAgent = "Functional Analyst",
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            },
            new ProjectTask
            {
                ProjectId = project.Id,
                Title = "Definir arquitectura i stack tecnològic",
                Description = string.IsNullOrWhiteSpace(discovery.TechPreferences)
                    ? "Comparar opcions i proposar una arquitectura modular senzilla."
                    : $"Avaluar preferència inicial ({discovery.TechPreferences}) i definir mòduls.",
                Priority = TaskPriority.High,
                AssignedAgent = "Software Architect",
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            },
            new ProjectTask
            {
                ProjectId = project.Id,
                Title = "Preparar entorn i proves inicials",
                Description = "Inicialitzar repositori, estructura base i verificació automàtica.",
                Priority = TaskPriority.Medium,
                AssignedAgent = "Developer Agent",
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            }
        };

        db.ProjectTasks.AddRange(starterTasks);

        discovery.Status = DiscoveryStatus.Approved;
        discovery.CreatedProjectId = project.Id;
        discovery.UpdatedAtUtc = now;

        db.ActivityLogEntries.Add(new ActivityLogEntry
        {
            ProjectId = project.Id,
            EventType = "DiscoveryApproved",
            Message = $"Descoberta \"{discovery.Title}\" aprovada -> Projecte creat amb 3 tasques inicials.",
            TimestampUtc = now
        });

        await db.SaveChangesAsync(cancellationToken);
        return project;
    }

    private static string BuildProjectBrief(ProjectDiscovery d, string? relatedProjectName)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"# Project Brief: {d.Title}");
        sb.AppendLine($"- Classificació: {d.Classification}");
        if (!string.IsNullOrWhiteSpace(relatedProjectName))
        {
            sb.AppendLine($"- Projecte relacionat: {relatedProjectName}");
        }
        sb.AppendLine();
        sb.AppendLine("## Problema i necessitat");
        sb.AppendLine(d.ProblemStatement);
        sb.AppendLine();
        sb.AppendLine("## Usuaris objectiu");
        sb.AppendLine(string.IsNullOrWhiteSpace(d.TargetUsers) ? "Pendent de concretar." : d.TargetUsers);
        sb.AppendLine();
        sb.AppendLine("## Resultat esperat");
        sb.AppendLine(string.IsNullOrWhiteSpace(d.ExpectedOutcome) ? "Pendent de concretar." : d.ExpectedOutcome);
        sb.AppendLine();
        sb.AppendLine("## Objectius");
        sb.AppendLine($"- Directes: {(string.IsNullOrWhiteSpace(d.DirectObjectives) ? "No especificats" : d.DirectObjectives)}");
        sb.AppendLine($"- Indirectes: {(string.IsNullOrWhiteSpace(d.IndirectObjectives) ? "No especificats" : d.IndirectObjectives)}");
        sb.AppendLine();
        sb.AppendLine("## Preferències tècniques i restriccions");
        sb.AppendLine($"- Tecnologia: {(string.IsNullOrWhiteSpace(d.TechPreferences) ? "Oberta a recomanació" : d.TechPreferences)}");
        sb.AppendLine($"- Restriccions / Pressupost: {(string.IsNullOrWhiteSpace(d.ConstraintsAndBudget) ? "Local-first, 0 € per defecte" : d.ConstraintsAndBudget)}");
        return sb.ToString().TrimEnd();
    }
}
