extern alias contentapi;

using System.Net;
using contentapi::ThePinkMile.Enigmatic.ContentApi;
using contentapi::ThePinkMile.Enigmatic.ContentApi.Entities;
using contentapi::ThePinkMile.Enigmatic.ContentApi.Seeding;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ThePinkMile.Enigmatic.Integration.Tests;

/// <summary>
/// Pins the ContentApi content-graph seeding (owner amendments 2026-12-31, DEC-111):
/// deduplicated locations, unified citations table linked to any entity type,
/// cross-entity Related links, profile lifecycle columns, and version-stable
/// re-imports (the "drop in a new .db" content model depends on ContentVersion
/// semantics being honest).
/// </summary>
public sealed class ContentApiSeedTests : IDisposable
{
    private readonly string _root;
    private readonly string _dbPath;

    public ContentApiSeedTests()
    {
        _root = Path.Combine(Path.GetTempPath(), "enigma-ng-contentapi-seed-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_root);
        _dbPath = Path.Combine(_root, "content.db");
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_root))
            {
                Directory.Delete(_root, recursive: true);
            }
        }
        catch (IOException)
        {
            // Best-effort cleanup; the temp directory is OS-managed.
        }
    }

    private const string StracheyDoc = """
        # Oliver Strachey

        | Field | Value |
        | --- | --- |
        | Who | Oliver Strachey CBE |
        | What | British cryptanalyst |
        | When | 3 November 1874 – 14 May 1960 |
        | Where | Bletchley Park, Buckinghamshire (51.9975°N, 0.7406°W) |
        | Related | [Caesar cipher](../topics/caesar-cipher.md), [Ghost target](../topics/ghost-topic.md) |

        ## Biography

        Broke Enigma traffic.
        """;

    private const string KnoxDoc = """
        # Dilly Knox

        | Field | Value |
        | --- | --- |
        | Who | William Tutte's mentor |
        | What | Classicist cryptanalyst |
        | When | 1884 |
        | Where | Bletchley Park, Buckinghamshire (51.9975°N, 0.7406°W) |

        ## Biography

        Classical cryptanalysis pioneer.
        """;

    private const string CaesarTopicDoc = """
        # Caesar cipher

        | Field | Value |
        | --- | --- |
        | What | The oldest known cipher |
        | When | c. 50 BC |
        | Where | Rome |
        | Related | [Oliver Strachey](../profiles/oliver-strachey.md) |

        ## The cipher

        A shift of 3.

        ## Sources

        - [Wikipedia: Caesar cipher](https://en.wikipedia.org/wiki/Caesar_cipher)
        - Crypto Museum: substitution ciphers
        """;

    private const string ReferencesJson = """
        {
          "machines": {
            "enigma-i-wehrmacht": [
              { "citation": "Crypto Museum — Enigma I", "url": "https://cryptomuseum.com/i", "note": "wirings" },
              { "citation": "Wikipedia: Enigma machine", "url": "https://en.wikipedia.org/wiki/Enigma_machine", "license": "CC BY-SA 4.0" }
            ],
            "enigma-m4-naval": [
              { "citation": "Crypto Museum — M4", "url": "https://cryptomuseum.com/m4" }
            ]
          }
        }
        """;

    private const string ReferencesJsonWithoutM4 = """
        {
          "machines": {
            "enigma-i-wehrmacht": [
              { "citation": "Crypto Museum — Enigma I", "url": "https://cryptomuseum.com/i", "note": "wirings" },
              { "citation": "Wikipedia: Enigma machine", "url": "https://en.wikipedia.org/wiki/Enigma_machine", "license": "CC BY-SA 4.0" }
            ]
          }
        }
        """;

    private const string ImageManifest = """
        # Image manifest

        Licence tracking for every image in the corpus (owner decision 2026-12-31).

        ## People

        | Filename | Subject | Licence | Attribution | Commons Source |
        | --- | --- | --- | --- | --- |
        | oliver-strachey.jpg | Oliver Strachey | CC BY-SA 4.0 | Photo: Bletchley Park Trust | [Commons](https://commons.wikimedia.org/wiki/File:Strachey.jpg) |
        | dilly-knox.jpg | Dilly Knox | PD-1945 | None required | None |

        Prose between tables is not harvested.

        | Excluded | Reason |
        | --- | --- |
        | something.jpg | Not an image table |
        """;

    // Canonical location registry fixture (owner ruling 2027-01-01: locations are
    // seeded from src\Data\locations.json, not extracted per document).
    private const string LocationsJson = """
        {
          "updatedUtc": "2027-01-01",
          "locations": [
            {
              "slug": "bletchley-park",
              "name": "Bletchley Park, Buckinghamshire",
              "latitude": 51.9975,
              "longitude": -0.7406,
              "sourceUrl": "https://www.openstreetmap.org/way/235892598",
              "source": "OSM Nominatim (2027-01-01)",
              "verification": "Verified",
              "note": "test fixture",
              "aliases": ["bletchley park", "bletchley"]
            }
          ]
        }
        """;

    private void WriteCorpus(string? stracheyOverride = null, string? references = null)
    {
        Directory.CreateDirectory(Path.Combine(_root, "profiles"));
        Directory.CreateDirectory(Path.Combine(_root, "topics"));
        Directory.CreateDirectory(Path.Combine(_root, "history"));
        Directory.CreateDirectory(Path.Combine(_root, "images"));
        File.WriteAllText(Path.Combine(_root, "profiles", "oliver-strachey.md"), stracheyOverride ?? StracheyDoc);
        File.WriteAllText(Path.Combine(_root, "profiles", "dilly-knox.md"), KnoxDoc);
        File.WriteAllText(Path.Combine(_root, "topics", "caesar-cipher.md"), CaesarTopicDoc);
        File.WriteAllText(Path.Combine(_root, "history", "references.json"), references ?? ReferencesJson);
        File.WriteAllText(Path.Combine(_root, "images", "manifest.md"), ImageManifest);
        File.WriteAllText(Path.Combine(_root, "locations.json"), LocationsJson);
    }

    private ContentApiDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<ContentApiDbContext>()
            .UseSqlite($"Data Source={_dbPath}")
            .Options;
        var db = new ContentApiDbContext(options);
        db.Database.Migrate();
        return db;
    }

    private DataDirectorySeedLoader CreateLoader() =>
        new(NullLogger<DataDirectorySeedLoader>.Instance);

    [Fact]
    public async Task Seed_Import_Builds_The_Content_Graph()
    {
        WriteCorpus();
        await using var db = CreateDb();

        var report = await CreateLoader().ImportAsync(db, _root);

        Assert.Equal(2, report.Profiles);
        Assert.Equal(1, report.Topics);
        Assert.Equal(1, report.Locations); // deduplicated: both profiles sit at Bletchley Park
        Assert.Equal(5, report.ContentReferences); // 2 topic + 3 machine citations
        Assert.Equal(2, report.ContentImages); // manifest tables harvested, prose and other tables skipped

        // Image attribution metadata (owner decision 2026-12-31): keyed by filename,
        // Commons source parsed out of the manifest's markdown link.
        var stracheyImage = await db.ContentImages.SingleAsync(i => i.Id == "oliver-strachey.jpg");
        Assert.Equal("CC BY-SA 4.0", stracheyImage.License);
        Assert.Equal("Photo: Bletchley Park Trust", stracheyImage.Attribution);
        Assert.Equal("https://commons.wikimedia.org/wiki/File:Strachey.jpg", stracheyImage.SourceUrl);
        var knoxImage = await db.ContentImages.SingleAsync(i => i.Id == "dilly-knox.jpg");
        Assert.Equal("None required", knoxImage.Attribution); // sentinel stored verbatim; the app filters it
        Assert.Null(knoxImage.SourceUrl);
        Assert.DoesNotContain(await db.ContentImages.ToListAsync(), i => i.Id == "something.jpg");

        // Profile lifecycle columns (When-span fallback + Related CSV).
        var strachey = await db.Profiles.SingleAsync(p => p.Id == "oliver-strachey");
        Assert.Equal("3 November 1874", strachey.BirthDate);
        Assert.Equal("14 May 1960", strachey.DeathDate);
        var knox = await db.Profiles.SingleAsync(p => p.Id == "dilly-knox");
        Assert.Null(knox.BirthDate); // single date, no span — honest null, not a guess
        Assert.Null(knox.DeathDate);

        // Deduplicated location: one row, coordinates parsed.
        var location = Assert.Single(await db.Locations.ToListAsync());
        Assert.Contains("Bletchley Park", location.Name);
        Assert.Equal(51.9975, location.Latitude, 4);

        // Citations: unified table, linked to their entity (topic + configuration).
        var topicRefs = await db.ContentReferences
            .Where(r => r.EntityType == "topic" && r.EntityId == "caesar-cipher")
            .OrderBy(r => r.Ordinal)
            .ToListAsync();
        Assert.Equal(2, topicRefs.Count);
        Assert.Equal("https://en.wikipedia.org/wiki/Caesar_cipher", topicRefs[0].Url);
        var configRefs = await db.ContentReferences
            .Where(r => r.EntityType == "configuration")
            .ToListAsync();
        Assert.Equal(3, configRefs.Count);
        Assert.Contains(configRefs, r => r.License == "CC BY-SA 4.0");

        // Cross-entity links: resolvable Related targets become rows; the ghost
        // target (no such entity) is skipped rather than dangling.
        var links = await db.ContentLinks.ToListAsync();
        Assert.Contains(links, l =>
            l.SourceType == "profile" && l.SourceId == "oliver-strachey" &&
            l.TargetType == "topic" && l.TargetId == "caesar-cipher" && l.Kind == "related");
        Assert.DoesNotContain(links, l => l.TargetId == "ghost-topic");
        Assert.Contains(links, l =>
            l.SourceType == "topic" && l.SourceId == "caesar-cipher" &&
            l.TargetType == "profile" && l.TargetId == "oliver-strachey");
    }

    [Fact]
    public async Task Reimport_Is_Version_Stable_And_Prunes_Removed_Content()
    {
        WriteCorpus();
        await using (var db = CreateDb())
        {
            await CreateLoader().ImportAsync(db, _root);
        }

        // Second import of an unchanged corpus: no version churn (ContentVersion
        // stays the signal the app's ETag revalidation rides on).
        await using (var db = CreateDb())
        {
            var before = await db.Profiles.ToDictionaryAsync(p => p.Id, p => p.ContentVersion);
            await CreateLoader().ImportAsync(db, _root);
            var after = await db.Profiles.ToDictionaryAsync(p => p.Id, p => p.ContentVersion);
            Assert.Equal(before["oliver-strachey"], after["oliver-strachey"]);
        }

        // Changed corpus: the edited row bumps, the untouched row does not; the
        // machine removed from references.json loses its citation rows.
        WriteCorpus(
            stracheyOverride: StracheyDoc.Replace("Broke Enigma traffic.", "Broke traffic."),
            references: ReferencesJsonWithoutM4);

        await using var changed = CreateDb();
        var knoxBefore = (await changed.Profiles.SingleAsync(p => p.Id == "dilly-knox")).ContentVersion;
        await CreateLoader().ImportAsync(changed, _root);

        var strachey = await changed.Profiles.SingleAsync(p => p.Id == "oliver-strachey");
        var knox = await changed.Profiles.SingleAsync(p => p.Id == "dilly-knox");
        Assert.True(strachey.ContentVersion > 1); // edited row bumped
        Assert.Equal(knoxBefore, knox.ContentVersion); // untouched row did not
        Assert.DoesNotContain(await changed.ContentReferences.ToListAsync(), r => r.EntityId == "enigma-m4-naval");
        Assert.Equal(2, await changed.ContentReferences.CountAsync(r => r.EntityType == "configuration"));
    }
}

/// <summary>
/// Endpoint-surface tests over the real ContentApi host (WebApplicationFactory),
/// including the collection-ETag regression: the ETag must follow ContentVersion,
/// not just row ids — otherwise a seed import that replaces content under stable
/// ids leaves revalidating clients stale forever (ADR §6, DEC-111).
/// </summary>
public sealed class ContentApiEndpointTests : IDisposable
{
    private readonly string _root;
    private readonly string _dbPath;
    private readonly Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<contentapi::Program> _factory;

    public ContentApiEndpointTests()
    {
        _root = Path.Combine(Path.GetTempPath(), "enigma-ng-contentapi-endpoint-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_root);
        _dbPath = Path.Combine(_root, "content.db");
        _factory = new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<contentapi::Program>()
            .WithWebHostBuilder(builder => builder.UseSetting("EnigmaNg:ContentDb", _dbPath));
    }

    public void Dispose()
    {
        _factory.Dispose();
        try
        {
            if (Directory.Exists(_root))
            {
                Directory.Delete(_root, recursive: true);
            }
        }
        catch (IOException)
        {
        }
    }

    private async Task SeedProfileAsync(string id, string name, int contentVersion)
    {
        var options = new DbContextOptionsBuilder<ContentApiDbContext>()
            .UseSqlite($"Data Source={_dbPath}")
            .Options;
        await using var db = new ContentApiDbContext(options);
        await db.Database.MigrateAsync(); // idempotent: the host migrates too
        db.Profiles.Add(new Profile { Id = id, Name = name, ContentVersion = contentVersion });
        await db.SaveChangesAsync();
    }

    private async Task BumpProfileAsync(string id, string name, int contentVersion)
    {
        var options = new DbContextOptionsBuilder<ContentApiDbContext>()
            .UseSqlite($"Data Source={_dbPath}")
            .Options;
        await using var db = new ContentApiDbContext(options);
        var row = await db.Profiles.SingleAsync(p => p.Id == id);
        row.Name = name;
        row.ContentVersion = contentVersion;
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task CollectionEtag_Follows_ContentVersion_Not_Just_RowIds()
    {
        await SeedProfileAsync("p1", "First", 1);
        var client = _factory.CreateClient();

        var first = await client.GetAsync("/api/content/profiles");
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var etag1 = first.Headers.ETag?.ToString();
        Assert.False(string.IsNullOrEmpty(etag1));

        // Same id, changed content + bumped ContentVersion (the seed-import shape).
        await BumpProfileAsync("p1", "Second", 2);
        var second = await client.GetAsync("/api/content/profiles");
        var etag2 = second.Headers.ETag?.ToString();

        Assert.NotEqual(etag1, etag2); // regression: ids-only hashing kept this equal

        // Revalidation against the current ETag is a cheap 304.
        using var revalidate = new HttpRequestMessage(HttpMethod.Get, "/api/content/profiles");
        revalidate.Headers.TryAddWithoutValidation("If-None-Match", etag2);
        var notModified = await client.SendAsync(revalidate);
        Assert.Equal<HttpStatusCode>(HttpStatusCode.NotModified, notModified.StatusCode);
    }

    [Fact]
    public async Task Images_Entity_Exposes_Attribution_Metadata()
    {
        var options = new DbContextOptionsBuilder<ContentApiDbContext>()
            .UseSqlite($"Data Source={_dbPath}").Options;
        await using (var db = new ContentApiDbContext(options))
        {
            await db.Database.MigrateAsync();
            db.ContentImages.Add(new ContentImage
            {
                Id = "oliver-strachey.jpg",
                Subject = "Oliver Strachey",
                License = "CC BY-SA 4.0",
                Attribution = "Photo: Bletchley Park Trust",
                SourceUrl = "https://commons.wikimedia.org/wiki/File:Strachey.jpg",
            });
            await db.SaveChangesAsync();
        }

        var client = _factory.CreateClient();
        var collection = await client.GetAsync("/api/content/images");
        Assert.Equal(HttpStatusCode.OK, collection.StatusCode);
        var rows = await collection.Content.ReadFromJsonAsync<List<ContentImage>>();
        var image = Assert.Single(rows!);
        Assert.Equal("oliver-strachey.jpg", image.Id);
        Assert.Equal("Photo: Bletchley Park Trust", image.Attribution);

        var item = await client.GetAsync("/api/content/images/oliver-strachey.jpg");
        Assert.Equal(HttpStatusCode.OK, item.StatusCode);
    }

    [Fact]
    public async Task Item_And_Unknown_Entity_Behaviour()
    {
        await SeedProfileAsync("p1", "First", 1);
        var client = _factory.CreateClient();

        var item = await client.GetAsync("/api/content/profiles/p1");
        Assert.Equal(HttpStatusCode.OK, item.StatusCode);
        var body = await item.Content.ReadFromJsonAsync<Profile>();
        Assert.Equal("First", body!.Name);
        var itemEtag = item.Headers.ETag?.ToString();

        using var revalidate = new HttpRequestMessage(HttpMethod.Get, "/api/content/profiles/p1");
        revalidate.Headers.TryAddWithoutValidation("If-None-Match", itemEtag);
        Assert.Equal<HttpStatusCode>(HttpStatusCode.NotModified, (await client.SendAsync(revalidate)).StatusCode);

        var missing = await client.GetAsync("/api/content/profiles/nope");
        Assert.Equal<HttpStatusCode>(HttpStatusCode.NotFound, missing.StatusCode);

        var unknownEntity = await client.GetAsync("/api/content/gadgets");
        Assert.Equal<HttpStatusCode>(HttpStatusCode.NotFound, unknownEntity.StatusCode);
    }
}