using Microsoft.EntityFrameworkCore;
using VirtualSoftwareCompany.App.Domain;

namespace VirtualSoftwareCompany.App.Persistence;

/// <summary>
/// Application service for managing the platform's agent catalog.
/// </summary>
public sealed class AgentService(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<IReadOnlyList<AgentDefinition>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        return await db.Agents
            .AsNoTracking()
            .OrderBy(a => a.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task EnsureSeedDataAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        if (await db.Agents.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTime.UtcNow;
        var defaults = new[]
        {
            new AgentDefinition
            {
                Name = "Director Agent",
                Role = "Coordination & Discovery",
                Description = "Entén la necessitat, planifica fases i coordina els agents especialitzats.",
                PreferredModel = "llama3.2",
                CreatedAtUtc = now
            },
            new AgentDefinition
            {
                Name = "Functional Analyst",
                Role = "Requirements & User Stories",
                Description = "Defineix requisits funcionals, User Stories i criteris d'acceptació.",
                PreferredModel = "llama3.2",
                CreatedAtUtc = now
            },
            new AgentDefinition
            {
                Name = "Software Architect",
                Role = "Architecture & Tech Selection",
                Description = "Avalua alternatives tecnològiques i dissenya una arquitectura modular.",
                PreferredModel = "qwen2.5-coder",
                CreatedAtUtc = now
            },
            new AgentDefinition
            {
                Name = "Developer Agent",
                Role = "Implementation & Unit Tests",
                Description = "Implementa canvis incrementals i escriu proves automàtiques.",
                PreferredModel = "qwen2.5-coder",
                CreatedAtUtc = now
            },
            new AgentDefinition
            {
                Name = "QA & Security Reviewer",
                Role = "Verification & Security Review",
                Description = "Revisa qualitat, proves i bones pràctiques de seguretat abans d'integrar.",
                PreferredModel = "llama3.2",
                CreatedAtUtc = now
            }
        };

        db.Agents.AddRange(defaults);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<AgentDefinition> CreateAsync(
        string name,
        string role,
        string? description = null,
        string? preferredModel = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(role);

        var agent = new AgentDefinition
        {
            Name = name.Trim(),
            Role = role.Trim(),
            Description = description?.Trim() ?? string.Empty,
            PreferredModel = string.IsNullOrWhiteSpace(preferredModel) ? null : preferredModel.Trim(),
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        db.Agents.Add(agent);
        db.ActivityLogEntries.Add(new ActivityLogEntry
        {
            EventType = "AgentRegistered",
            Message = $"Agent \"{agent.Name}\" ({agent.Role}) registrat al catàleg.",
            TimestampUtc = agent.CreatedAtUtc
        });
        await db.SaveChangesAsync(cancellationToken);
        return agent;
    }

    public async Task<bool> ToggleEnabledAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var agent = await db.Agents.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        if (agent is null)
        {
            return false;
        }

        agent.IsEnabled = !agent.IsEnabled;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
