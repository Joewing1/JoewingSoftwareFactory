using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using VirtualSoftwareCompany.App.Domain;
using VirtualSoftwareCompany.App.Persistence;

namespace VirtualSoftwareCompany.Tests;

public sealed class TaskAndActivityTests : IAsyncDisposable
{
    private readonly SqliteConnection _connection;
    private readonly TestDbContextFactory _factory;

    public TaskAndActivityTests()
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
    public async Task CreateTask_PersistsTaskAndLogsActivity()
    {
        var projectService = new ProjectService(_factory);
        var taskService = new TaskService(_factory);
        var activityService = new ActivityLogService(_factory);

        var project = await projectService.CreateAsync("DemoProject");
        var task = await taskService.CreateAsync(project.Id, "  Setup CI  ", "Add build check", TaskPriority.High);

        var tasks = await taskService.GetByProjectAsync(project.Id);
        var activity = await activityService.GetRecentAsync(10, project.Id);

        Assert.Single(tasks);
        Assert.Equal("Setup CI", tasks[0].Title);
        Assert.Equal(TaskPriority.High, tasks[0].Priority);
        Assert.Equal(ProjectTaskStatus.Pending, tasks[0].Status);

        Assert.Contains(activity, a => a.EventType == "ProjectCreated" && a.ProjectId == project.Id);
        Assert.Contains(activity, a => a.EventType == "TaskCreated" && a.ProjectTaskId == task.Id);
    }

    [Fact]
    public async Task CreateTask_WhenProjectMissing_ThrowsInvalidOperationException()
    {
        var taskService = new TaskService(_factory);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            taskService.CreateAsync(Guid.NewGuid(), "Orphan task"));
    }

    [Fact]
    public async Task UpdateTaskStatus_PersistsStatusAndLogsActivity()
    {
        var projectService = new ProjectService(_factory);
        var taskService = new TaskService(_factory);
        var activityService = new ActivityLogService(_factory);

        var project = await projectService.CreateAsync("DemoProject");
        var task = await taskService.CreateAsync(project.Id, "Implement login");

        var updated = await taskService.UpdateStatusAsync(task.Id, ProjectTaskStatus.Completed);
        var tasks = await taskService.GetByProjectAsync(project.Id);
        var activity = await activityService.GetRecentAsync(10, project.Id);

        Assert.True(updated);
        Assert.Equal(ProjectTaskStatus.Completed, tasks[0].Status);
        Assert.Contains(activity, a => a.EventType == "TaskStatusChanged" && a.ProjectTaskId == task.Id);
    }

    public ValueTask DisposeAsync() => _connection.DisposeAsync();

    private sealed class TestDbContextFactory(DbContextOptions<AppDbContext> options) : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);
    }
}
