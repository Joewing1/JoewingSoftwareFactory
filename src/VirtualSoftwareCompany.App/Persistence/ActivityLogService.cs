using Microsoft.EntityFrameworkCore;
using VirtualSoftwareCompany.App.Domain;

namespace VirtualSoftwareCompany.App.Persistence;

/// <summary>
/// Application service for querying recent platform activity.
/// </summary>
public sealed class ActivityLogService(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<IReadOnlyList<ActivityLogEntry>> GetRecentAsync(
        int limit = 25,
        Guid? projectId = null,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        var query = db.ActivityLogEntries.AsNoTracking();
        if (projectId.HasValue)
        {
            query = query.Where(a => a.ProjectId == projectId.Value);
        }

        return await query
            .OrderByDescending(a => a.TimestampUtc)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }
}
