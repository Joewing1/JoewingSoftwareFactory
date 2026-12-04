using System.Net;
using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using VirtualSoftwareCompany.App.Persistence;
using VirtualSoftwareCompany.App.Providers;

namespace VirtualSoftwareCompany.Tests;

public sealed class AgentAndProviderTests : IAsyncDisposable
{
    private readonly SqliteConnection _connection;
    private readonly TestDbContextFactory _factory;

    public AgentAndProviderTests()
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
    public async Task EnsureSeedDataAsync_SeedsFiveDefaultAgentsIdempotently()
    {
        var agentService = new AgentService(_factory);

        await agentService.EnsureSeedDataAsync();
        await agentService.EnsureSeedDataAsync();

        var agents = await agentService.GetAllAsync();

        Assert.Equal(5, agents.Count);
        Assert.Contains(agents, a => a.Name == "Director Agent");
        Assert.Contains(agents, a => a.Name == "Software Architect");
    }

    [Fact]
    public async Task CreateAndToggleAgent_PersistsChanges()
    {
        var agentService = new AgentService(_factory);

        var created = await agentService.CreateAsync("Database Specialist", "Schema", "Handles SQLite", "qwen2.5-coder");
        Assert.True(created.IsEnabled);

        var toggled = await agentService.ToggleEnabledAsync(created.Id);
        var agents = await agentService.GetAllAsync();

        Assert.True(toggled);
        Assert.False(agents.Single(a => a.Id == created.Id).IsEnabled);
    }

    [Fact]
    public async Task AssignAgentAsync_UpdatesTaskAndLogsActivity()
    {
        var projectService = new ProjectService(_factory);
        var taskService = new TaskService(_factory);
        var activityService = new ActivityLogService(_factory);

        var project = await projectService.CreateAsync("Platform");
        var task = await taskService.CreateAsync(project.Id, "Design schema");

        var assigned = await taskService.AssignAgentAsync(task.Id, "Software Architect");
        var tasks = await taskService.GetByProjectAsync(project.Id);
        var activity = await activityService.GetRecentAsync(10, project.Id);

        Assert.True(assigned);
        Assert.Equal("Software Architect", tasks[0].AssignedAgent);
        Assert.Contains(activity, a => a.EventType == "TaskAgentAssigned" && a.ProjectTaskId == task.Id);
    }

    [Fact]
    public async Task OllamaClient_WhenEndpointReturnsModels_ReturnsAvailableStatus()
    {
        var json = """{"models":[{"name":"llama3.2:latest"},{"name":"qwen2.5-coder:7b"}]}""";
        var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });

        var client = new OllamaLocalModelClient(new HttpClient(handler), BuildConfig());
        var status = await client.CheckStatusAsync();

        Assert.True(status.IsAvailable);
        Assert.Equal(["llama3.2:latest", "qwen2.5-coder:7b"], status.AvailableModels);
    }

    [Fact]
    public async Task OllamaClient_WhenUnreachable_ReturnsUnavailableWithoutThrowing()
    {
        var handler = new StubHttpMessageHandler(_ => throw new HttpRequestException("Connection refused"));
        var client = new OllamaLocalModelClient(new HttpClient(handler), BuildConfig());

        var status = await client.CheckStatusAsync();

        Assert.False(status.IsAvailable);
        Assert.Empty(status.AvailableModels);
        Assert.False(string.IsNullOrWhiteSpace(status.ErrorMessage));
    }

    private static IConfiguration BuildConfig() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["LocalModels:OllamaEndpoint"] = "http://localhost:11434"
            })
            .Build();

    public ValueTask DisposeAsync() => _connection.DisposeAsync();

    private sealed class TestDbContextFactory(DbContextOptions<AppDbContext> options) : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);
    }

    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responder(request));
    }
}
