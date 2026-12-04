using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using VirtualSoftwareCompany.App.Domain;
using VirtualSoftwareCompany.App.Persistence;

namespace VirtualSoftwareCompany.Tests;

public sealed class DiscoveryServiceTests : IAsyncDisposable
{
    private readonly SqliteConnection _connection;
    private readonly TestDbContextFactory _factory;

    public DiscoveryServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _factory = new TestDbContextFactory(options);

        using var db = _factory.CreateDbContext();
        db.Database.EnsureCreated();
    }

    [Fact]
    public async Task CreateAsync_GeneratesBriefAndLogsDiscoveryCreated()
    {
        var discoveryService = new DiscoveryService(_factory);
        var activityService = new ActivityLogService(_factory);

        var discovery = await discoveryService.CreateAsync(
            "LocalJobHunter",
            RequestClassification.NewProject,
            "Automate job search tracking locally.",
            "Job seekers",
            "Track applications in SQLite",
            "Organize applications",
            "Portfolio",
            ".NET 10",
            "0 EUR local");

        Assert.Equal(DiscoveryStatus.ReadyForApproval, discovery.Status);
        Assert.Contains("# Project Brief: LocalJobHunter", discovery.GeneratedBrief);
        Assert.Contains("Automate job search tracking locally.", discovery.GeneratedBrief);

        var activity = await activityService.GetRecentAsync(10);
        Assert.Contains(activity, a => a.EventType == "DiscoveryCreated");
    }

    [Fact]
    public async Task ApproveAndCreateProjectAsync_CreatesProjectWithThreeStarterTasks()
    {
        var discoveryService = new DiscoveryService(_factory);
        var taskService = new TaskService(_factory);
        var activityService = new ActivityLogService(_factory);

        var discovery = await discoveryService.CreateAsync(
            "CareerCVStudio",
            RequestClassification.NewProject,
            "Build tailored CVs locally.",
            techPreferences: ".NET 10 + Blazor");

        var project = await discoveryService.ApproveAndCreateProjectAsync(discovery.Id);

        Assert.NotNull(project);
        Assert.Equal("CareerCVStudio", project.Name);
        Assert.Equal(ProjectStatus.Planned, project.Status);

        var tasks = await taskService.GetByProjectAsync(project.Id);
        Assert.Equal(3, tasks.Count);
        Assert.Contains(tasks, t => t.AssignedAgent == "Functional Analyst");
        Assert.Contains(tasks, t => t.AssignedAgent == "Software Architect");
        Assert.Contains(tasks, t => t.AssignedAgent == "Developer Agent");

        var allDiscoveries = await discoveryService.GetAllAsync();
        var updatedDiscovery = Assert.Single(allDiscoveries);
        Assert.Equal(DiscoveryStatus.Approved, updatedDiscovery.Status);
        Assert.Equal(project.Id, updatedDiscovery.CreatedProjectId);

        // Idempotent second call returns same project without duplicating tasks
        var secondCall = await discoveryService.ApproveAndCreateProjectAsync(discovery.Id);
        Assert.NotNull(secondCall);
        Assert.Equal(project.Id, secondCall.Id);
        Assert.Equal(3, (await taskService.GetByProjectAsync(project.Id)).Count);

        var activity = await activityService.GetRecentAsync(10, project.Id);
        Assert.Contains(activity, a => a.EventType == "DiscoveryApproved");
    }

    [Fact]
    public async Task ApproveAndCreateProjectAsync_WhenMissing_ReturnsNull()
    {
        var discoveryService = new DiscoveryService(_factory);

        var result = await discoveryService.ApproveAndCreateProjectAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    public ValueTask DisposeAsync() => _connection.DisposeAsync();

    private sealed class TestDbContextFactory(DbContextOptions<AppDbContext> options) : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);
    }
}
