using Microsoft.EntityFrameworkCore;
using VirtualSoftwareCompany.App.Components;
using VirtualSoftwareCompany.App.Persistence;
using VirtualSoftwareCompany.App.Providers;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=data/vsc.db";

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<ActivityLogService>();
builder.Services.AddScoped<AgentService>();
builder.Services.AddScoped<DiscoveryService>();
builder.Services.AddHttpClient<ILocalModelClient, OllamaLocalModelClient>();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

Directory.CreateDirectory(Path.Combine(app.Environment.ContentRootPath, "data"));
await using (var scope = app.Services.CreateAsyncScope())
{
    var dbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
    await using var db = await dbFactory.CreateDbContextAsync();
    await db.Database.EnsureCreatedAsync();
    await db.Database.ExecuteSqlRawAsync("""
        CREATE TABLE IF NOT EXISTS "ProjectDiscoveries" (
            "Id" TEXT NOT NULL CONSTRAINT "PK_ProjectDiscoveries" PRIMARY KEY,
            "Title" TEXT NOT NULL,
            "Classification" INTEGER NOT NULL,
            "ProblemStatement" TEXT NOT NULL,
            "TargetUsers" TEXT NOT NULL,
            "ExpectedOutcome" TEXT NOT NULL,
            "DirectObjectives" TEXT NOT NULL,
            "IndirectObjectives" TEXT NOT NULL,
            "TechPreferences" TEXT NOT NULL,
            "ConstraintsAndBudget" TEXT NOT NULL,
            "RelatedProjectId" TEXT NULL,
            "GeneratedBrief" TEXT NOT NULL,
            "Status" INTEGER NOT NULL,
            "CreatedProjectId" TEXT NULL,
            "CreatedAtUtc" TEXT NOT NULL,
            "UpdatedAtUtc" TEXT NOT NULL
        );
        CREATE INDEX IF NOT EXISTS "IX_ProjectDiscoveries_CreatedAtUtc" ON "ProjectDiscoveries" ("CreatedAtUtc");
        """);

    var agentService = scope.ServiceProvider.GetRequiredService<AgentService>();
    await agentService.EnsureSeedDataAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
