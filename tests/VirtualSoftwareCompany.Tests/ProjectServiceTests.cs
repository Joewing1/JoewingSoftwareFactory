using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using VirtualSoftwareCompany.App.Domain;
using VirtualSoftwareCompany.App.Persistence;

namespace VirtualSoftwareCompany.Tests;

public sealed class ProjectServiceTests : IAsyncDisposable
{
    private readonly SqliteConnection _connection;
    private readonly TestDbContextFactory _factory;

    public ProjectServiceTests()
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
    public async Task CreateAndRetrieveProject_PersistsFields()
    {
        var service = new ProjectService(_factory);

        var created = await service.CreateAsync(
            "  CareerCVStudio  ",
            "CV builder platform",
            ".NET 10 + Blazor",
            @"C:\Development\CareerCVStudio");

        var loaded = await service.GetByIdAsync(created.Id);

        Assert.NotNull(loaded);
        Assert.Equal("CareerCVStudio", loaded.Name);
        Assert.Equal("CV builder platform", loaded.Description);
        Assert.Equal(".NET 10 + Blazor", loaded.TechStack);
        Assert.Equal(@"C:\Development\CareerCVStudio", loaded.WorkspacePath);
        Assert.Equal(ProjectStatus.Discovery, loaded.Status);
    }

    [Fact]
    public async Task CreateProject_WithBlankName_ThrowsArgumentException()
    {
        var service = new ProjectService(_factory);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync("   "));
    }

    [Fact]
    public async Task UpdateStatusAsync_ChangesStatusAndReturnsTrue()
    {
        var service = new ProjectService(_factory);
        var created = await service.CreateAsync("LocalJobHunter");

        var updated = await service.UpdateStatusAsync(created.Id, ProjectStatus.Active);
        var loaded = await service.GetByIdAsync(created.Id);

        Assert.True(updated);
        Assert.NotNull(loaded);
        Assert.Equal(ProjectStatus.Active, loaded.Status);
    }

    [Fact]
    public async Task UpdateStatusAsync_WhenMissing_ReturnsFalse()
    {
        var service = new ProjectService(_factory);

        var updated = await service.UpdateStatusAsync(Guid.NewGuid(), ProjectStatus.Archived);

        Assert.False(updated);
    }

    public ValueTask DisposeAsync() => _connection.DisposeAsync();

    private sealed class TestDbContextFactory(DbContextOptions<AppDbContext> options) : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);
    }
}
