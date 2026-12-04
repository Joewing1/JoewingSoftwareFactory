using Microsoft.EntityFrameworkCore;
using VirtualSoftwareCompany.App.Domain;

namespace VirtualSoftwareCompany.App.Persistence;

/// <summary>
/// Application service for creating and querying projects in local persistence.
/// </summary>
public sealed class ProjectService(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        return await db.Projects
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        return await db.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Project> CreateAsync(
        string name,
        string? description = null,
        string? techStack = null,
        string? workspacePath = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var now = DateTime.UtcNow;
        var project = new Project
        {
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            TechStack = techStack?.Trim() ?? string.Empty,
            WorkspacePath = string.IsNullOrWhiteSpace(workspacePath) ? null : workspacePath.Trim(),
            Status = ProjectStatus.Discovery,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        db.Projects.Add(project);
        await db.SaveChangesAsync(cancellationToken);
        return project;
    }

    public async Task<bool> UpdateStatusAsync(Guid id, ProjectStatus status, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var project = await db.Projects.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (project is null)
        {
            return false;
        }

        project.Status = status;
        project.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
