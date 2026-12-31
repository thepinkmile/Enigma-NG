using Microsoft.EntityFrameworkCore;
using ThePinkMile.Enigmatic.ContentApi;
using ThePinkMile.Enigmatic.ContentApi.Seeding;

// Enigma-NG Content REST API (skeleton).
//
// Hosts the app's CONTENT entities (profiles, locations, timeline events,
// machine configurations, topics) behind a versioned read-only REST surface on
// a SQLite + EF Core store, so educational content can be versioned
// independently of app releases. See TASK_LOG\ADR_CONTENT_API.md.
//
// Device/runtime data stays in EnigmaNG.HardwareApi; this service never owns
// hardware concerns. The app consumes it via IContentClient with an
// embedded-seed fallback (later wave) — the museum kiosk works fully offline.

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls(builder.Configuration["EnigmaNg:Url"] ?? "http://127.0.0.1:5218");

var configuredDb = builder.Configuration["EnigmaNg:ContentDb"];
var dbPath = !string.IsNullOrWhiteSpace(configuredDb)
    ? configuredDb
    : Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "EnigmaNG",
        "content.db");
Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

builder.Services.AddSqlite<ContentApiDbContext>($"Data Source={dbPath}");
builder.Services.AddSingleton<DataDirectorySeedLoader>();

var app = builder.Build();

// Schema upgrade on startup: migrations are schema-only; content changes travel
// through the seed importer, never migrations (ADR §4).
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ContentApiDbContext>();
    await db.Database.MigrateAsync();
}

// Seed import: `--seed <dir>` runs an import; a bare `--seed` (or
// EnigmaNg:SeedDirectory config) seeds only when the store is empty.
var seedArgIndex = Array.FindIndex(args, a => a.Equals("--seed", StringComparison.OrdinalIgnoreCase));
if (seedArgIndex >= 0)
{
    var configuredSeed = builder.Configuration["EnigmaNg:SeedDirectory"];
    var seedDir = seedArgIndex + 1 < args.Length && !args[seedArgIndex + 1].StartsWith('-')
        ? args[seedArgIndex + 1]
        : (string.IsNullOrWhiteSpace(configuredSeed) ? null : configuredSeed);
    if (string.IsNullOrWhiteSpace(seedDir))
    {
        app.Logger.LogError("--seed requires a directory argument or EnigmaNg:SeedDirectory configuration.");
        return 1;
    }

    await using (var scope = app.Services.CreateAsyncScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<ContentApiDbContext>();
        var loader = scope.ServiceProvider.GetRequiredService<DataDirectorySeedLoader>();
        var report = await loader.ImportAsync(db, seedDir);
        app.Logger.LogInformation("Seeded {Dir}: {P} profiles, {T} topics.", seedDir, report.Profiles, report.Topics);
    }

    if (seedArgIndex + 1 < args.Length && !args[seedArgIndex + 1].StartsWith('-'))
    {
        return 0; // one-shot seed mode: import and exit without serving.
    }
}

app.MapGet("/health", async (ContentApiDbContext db) => Results.Ok(new
{
    status = "ok",
    service = "ThePinkMile.Enigmatic.ContentApi",
    profiles = await db.Profiles.CountAsync(),
    locations = await db.Locations.CountAsync(),
    timelineEvents = await db.TimelineEvents.CountAsync(),
    configurations = await db.Configurations.CountAsync(),
    topics = await db.Topics.CountAsync(),
    topicReferences = await db.TopicReferences.CountAsync(),
}));

app.MapContentEndpoints();

app.Run();
return 0;