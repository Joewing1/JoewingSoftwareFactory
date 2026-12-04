using Microsoft.EntityFrameworkCore;
using VirtualSoftwareCompany.App.Domain;

namespace VirtualSoftwareCompany.App.Persistence;

/// <summary>
/// Application service for creating, querying and updating project tasks.
/// </summary>
public sealed class TaskService(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<IReadOnlyList<ProjectTask>> GetByProjectAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        return await db.ProjectTasks
            .AsNoTracking()
            .Where(t => t.ProjectId == projectId)
            .OrderByDescending(t => t.Priority)
            .ThenByDescending(t => t.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ProjectTask>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        return await db.ProjectTasks
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<ProjectTask> CreateAsync(
        Guid projectId,
        string title,
        string? description = null,
        TaskPriority priority = TaskPriority.Medium,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var project = await db.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken)
            ?? throw new InvalidOperationException($"Project {projectId} was not found.");

        var now = DateTime.UtcNow;
        var task = new ProjectTask
        {
            ProjectId = projectId,
            Title = title.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Priority = priority,
            Status = ProjectTaskStatus.Pending,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        db.ProjectTasks.Add(task);
        db.ActivityLogEntries.Add(new ActivityLogEntry
        {
            ProjectId = projectId,
            ProjectTaskId = task.Id,
            EventType = "TaskCreated",
            Message = $"Tasca \"{task.Title}\" creada al projecte \"{project.Name}\".",
            TimestampUtc = now
        });

        await db.SaveChangesAsync(cancellationToken);
        return task;
    }

    public async Task<bool> UpdateStatusAsync(Guid taskId, ProjectTaskStatus status, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var task = await db.ProjectTasks.FirstOrDefaultAsync(t => t.Id == taskId, cancellationToken);
        if (task is null)
        {
            return false;
        }

        var previous = task.Status;
        task.Status = status;
        task.UpdatedAtUtc = DateTime.UtcNow;

        db.ActivityLogEntries.Add(new ActivityLogEntry
        {
            ProjectId = task.ProjectId,
            ProjectTaskId = task.Id,
            EventType = "TaskStatusChanged",
            Message = $"Tasca \"{task.Title}\": {previous} -> {status}.",
            TimestampUtc = task.UpdatedAtUtc
        });

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> AssignAgentAsync(Guid taskId, string? agentName, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var task = await db.ProjectTasks.FirstOrDefaultAsync(t => t.Id == taskId, cancellationToken);
        if (task is null)
        {
            return false;
        }

        var normalized = string.IsNullOrWhiteSpace(agentName) ? null : agentName.Trim();
        task.AssignedAgent = normalized;
        task.UpdatedAtUtc = DateTime.UtcNow;

        db.ActivityLogEntries.Add(new ActivityLogEntry
        {
            ProjectId = task.ProjectId,
            ProjectTaskId = task.Id,
            EventType = "TaskAgentAssigned",
            Message = normalized is null
                ? $"Tasca \"{task.Title}\": agent desassignat."
                : $"Tasca \"{task.Title}\" assignada a \"{normalized}\".",
            TimestampUtc = task.UpdatedAtUtc
        });

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
