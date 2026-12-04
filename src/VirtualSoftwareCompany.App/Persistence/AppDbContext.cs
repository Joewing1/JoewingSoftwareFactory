using Microsoft.EntityFrameworkCore;
using VirtualSoftwareCompany.App.Domain;

namespace VirtualSoftwareCompany.App.Persistence;

/// <summary>
/// Entity Framework Core database context for local-first state persistence.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectTask> ProjectTasks => Set<ProjectTask>();
    public DbSet<ActivityLogEntry> ActivityLogEntries => Set<ActivityLogEntry>();
    public DbSet<AgentDefinition> Agents => Set<AgentDefinition>();
    public DbSet<ProjectDiscovery> ProjectDiscoveries => Set<ProjectDiscovery>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(120);
            entity.Property(p => p.Description).HasMaxLength(2000);
            entity.Property(p => p.TechStack).HasMaxLength(200);
            entity.Property(p => p.WorkspacePath).HasMaxLength(500);
            entity.HasIndex(p => p.CreatedAtUtc);
        });

        modelBuilder.Entity<ProjectTask>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Title).IsRequired().HasMaxLength(200);
            entity.Property(t => t.Description).HasMaxLength(2000);
            entity.Property(t => t.AssignedAgent).HasMaxLength(100);
            entity.HasIndex(t => t.ProjectId);
            entity.HasIndex(t => t.Status);

            entity.HasOne(t => t.Project)
                .WithMany()
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ActivityLogEntry>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.EventType).IsRequired().HasMaxLength(80);
            entity.Property(a => a.Message).IsRequired().HasMaxLength(500);
            entity.Property(a => a.Actor).IsRequired().HasMaxLength(100);
            entity.HasIndex(a => a.TimestampUtc);
            entity.HasIndex(a => a.ProjectId);
        });

        modelBuilder.Entity<AgentDefinition>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Name).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Role).IsRequired().HasMaxLength(120);
            entity.Property(a => a.Description).HasMaxLength(500);
            entity.Property(a => a.PreferredModel).HasMaxLength(100);
            entity.HasIndex(a => a.Name).IsUnique();
        });

        modelBuilder.Entity<ProjectDiscovery>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Title).IsRequired().HasMaxLength(150);
            entity.Property(d => d.ProblemStatement).IsRequired().HasMaxLength(2000);
            entity.Property(d => d.TargetUsers).HasMaxLength(500);
            entity.Property(d => d.ExpectedOutcome).HasMaxLength(1000);
            entity.Property(d => d.DirectObjectives).HasMaxLength(500);
            entity.Property(d => d.IndirectObjectives).HasMaxLength(500);
            entity.Property(d => d.TechPreferences).HasMaxLength(300);
            entity.Property(d => d.ConstraintsAndBudget).HasMaxLength(500);
            entity.Property(d => d.GeneratedBrief).HasMaxLength(4000);
            entity.HasIndex(d => d.CreatedAtUtc);
        });
    }
}
