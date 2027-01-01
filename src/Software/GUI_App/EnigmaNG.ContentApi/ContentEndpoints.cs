using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ThePinkMile.Enigmatic.ContentApi.Seeding;

namespace ThePinkMile.Enigmatic.ContentApi;

/// <summary>
/// Read-only REST surface for content entities (ADR §6):
/// GET /api/content/{entity} and GET /api/content/{entity}/{id} with
/// ContentVersion-derived ETags and If-None-Match revalidation, so the app's
/// IContentClient can cache cheaply and content versions stay independent of
/// app releases. Unknown entity segments are rejected explicitly — no
/// reflection over arbitrary type names.
/// </summary>
public static class ContentEndpoints
{
    /// <summary>Registers the /api/content routes on the app.</summary>
    public static void MapContentEndpoints(this WebApplication app)
    {
        app.MapGet("/api/content/{entity}", async (string entity, ContentApiDbContext db, HttpRequest request, HttpContext http) =>
        {
            if (!IsKnownEntity(entity))
            {
                return Results.NotFound(new { error = $"Unknown content entity '{entity}'.", known = KnownEntities });
            }

            var (keys, items) = await LoadCollectionAsync(entity, db);
            var etag = ComputeCollectionEtag(keys);
            if (MatchesIfNoneMatch(request, etag))
            {
                return Results.StatusCode(StatusCodes.Status304NotModified);
            }

            http.Response.Headers.ETag = etag;
            return Results.Ok(items);
        });

        app.MapGet("/api/content/{entity}/{id}", async (string entity, string id, ContentApiDbContext db, HttpRequest request, HttpContext http) =>
        {
            if (!IsKnownEntity(entity))
            {
                return Results.NotFound(new { error = $"Unknown content entity '{entity}'.", known = KnownEntities });
            }

            var item = await LoadItemAsync(entity, id, db);
            if (item is null)
            {
                return Results.NotFound(new { error = $"No {entity} item with id '{id}'." });
            }

            var seedable = (ISeedable)item;
            var etag = ComputeItemEtag(seedable.ContentVersion, seedable.UpdatedUtc);
            if (MatchesIfNoneMatch(request, etag))
            {
                return Results.StatusCode(StatusCodes.Status304NotModified);
            }

            http.Response.Headers.ETag = etag;
            return Results.Ok(item);
        });
    }

    private static readonly string[] KnownEntities =
        ["profiles", "locations", "timeline", "configurations", "topics", "references", "links", "images"];

    private static bool IsKnownEntity(string entity) =>
        KnownEntities.Contains(entity, StringComparer.OrdinalIgnoreCase);

    /// <summary>Loads one collection plus the (id, ContentVersion) keys its ETag is
    /// derived from. ContentVersions are part of the key (ADR §6): a seed import
    /// that replaces content WITHOUT changing ids must still produce a new ETag,
    /// or revalidating clients stay stale forever — which would break the
    /// drop-in-a-new-.db content-update path.</summary>
    private static async Task<(IReadOnlyList<(string Id, int ContentVersion)> Keys, object Items)> LoadCollectionAsync(string entity, ContentApiDbContext db)
    {
        switch (entity.ToLowerInvariant())
        {
            case "profiles":
            {
                var rows = await db.Profiles.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
                return (rows.Select(p => (p.Id, p.ContentVersion)).ToArray(), rows);
            }

            case "locations":
            {
                var rows = await db.Locations.AsNoTracking().OrderBy(l => l.Name).ToListAsync();
                return (rows.Select(l => (l.Id, l.ContentVersion)).ToArray(), rows);
            }

            case "timeline":
            {
                var rows = await db.TimelineEvents.AsNoTracking()
                    .OrderBy(t => t.SortKey ?? "9999").ThenBy(t => t.Title).ToListAsync();
                return (rows.Select(t => (t.Id, t.ContentVersion)).ToArray(), rows);
            }

            case "configurations":
            {
                var rows = await db.Configurations.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
                return (rows.Select(c => (c.Id, c.ContentVersion)).ToArray(), rows);
            }

            case "topics":
            {
                var rows = await db.Topics.AsNoTracking()
                    .OrderBy(t => t.Title)
                    .ToListAsync();
                return (rows.Select(t => (t.Id, t.ContentVersion)).ToArray(), rows);
            }

            case "references":
            {
                // Citations are their own catalog table (DEC-111); consumers filter
                // by entityType/entityId client-side.
                var rows = await db.ContentReferences.AsNoTracking()
                    .OrderBy(r => r.EntityType)
                    .ThenBy(r => r.EntityId)
                    .ThenBy(r => r.Ordinal)
                    .ToListAsync();
                return (rows.Select(r => (r.Id, r.ContentVersion)).ToArray(), rows);
            }

            case "links":
            {
                var rows = await db.ContentLinks.AsNoTracking()
                    .OrderBy(l => l.SourceType)
                    .ThenBy(l => l.SourceId)
                    .ThenBy(l => l.Kind)
                    .ToListAsync();
                return (rows.Select(l => (l.Id, l.ContentVersion)).ToArray(), rows);
            }

            case "images":
            {
                // Image provenance metadata (attribution/licence), keyed by filename
                // (DEC-111); content rows join by image filename.
                var rows = await db.ContentImages.AsNoTracking()
                    .OrderBy(i => i.Id)
                    .ToListAsync();
                return (rows.Select(i => (i.Id, i.ContentVersion)).ToArray(), rows);
            }

            default:
                return ([], Array.Empty<object>()); // guarded by IsKnownEntity
        }
    }

    private static async Task<object?> LoadItemAsync(string entity, string id, ContentApiDbContext db)
    {
        switch (entity.ToLowerInvariant())
        {
            case "profiles":
                return await db.Profiles.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            case "locations":
                return await db.Locations.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
            case "timeline":
                return await db.TimelineEvents.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
            case "configurations":
                return await db.Configurations.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            case "topics":
                return await db.Topics.AsNoTracking()
                    .FirstOrDefaultAsync(t => t.Id == id);
            case "references":
                return await db.ContentReferences.AsNoTracking()
                    .FirstOrDefaultAsync(r => r.Id == id);
            case "links":
                return await db.ContentLinks.AsNoTracking()
                    .FirstOrDefaultAsync(l => l.Id == id);
            case "images":
                return await db.ContentImages.AsNoTracking()
                    .FirstOrDefaultAsync(i => i.Id == id);
            default:
                return null; // guarded by IsKnownEntity
        }
    }

    /// <summary>Collection ETag = hash of the ordered "id:ContentVersion" keys
    /// (ADR §6). Ids alone are NOT sufficient: content can change under stable ids
    /// (seed import, dropped-in .db), and the ETag must move with it.</summary>
    private static string ComputeCollectionEtag(IReadOnlyList<(string Id, int ContentVersion)> keys)
    {
        var payload = string.Join(';', keys
            .Select(k => $"{k.Id}:{k.ContentVersion}")
            .Order(StringComparer.Ordinal));
        return Quote(Hash(payload));
    }

    private static string ComputeItemEtag(int contentVersion, DateTime updatedUtc) =>
        Quote(Hash($"{contentVersion}:{updatedUtc:O}"));

    private static string Hash(string payload)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(payload));
        return Convert.ToBase64String(bytes);
    }

    private static string Quote(string hash) => $"\"{hash}\"";

    private static bool MatchesIfNoneMatch(HttpRequest request, string etag)
    {
        var header = request.Headers.IfNoneMatch.ToString();
        return header.Length > 0 && header.Contains(etag, StringComparison.Ordinal);
    }
}