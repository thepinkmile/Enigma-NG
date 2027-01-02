extern alias contentapi;

using contentapi::ThePinkMile.Enigmatic.ContentApi;
using contentapi::ThePinkMile.Enigmatic.ContentApi.Entities;
using contentapi::ThePinkMile.Enigmatic.ContentApi.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ThePinkMile.Enigmatic.Integration.Tests;

/// <summary>
/// Pins the geo/registry fix wave (owner rulings 2027-01-01, location research
/// report): WhereGeoParser accepts the corpus hemisphere convention AND the legacy
/// double-sign form (normalising instead of silently dropping, raw text preserved);
/// the canonical location registry (src\Data\locations.json shape) resolves Where
/// text to one entry per real place — multi-place Where strings resolve to their
/// individual places, near-duplicate Bletchley variants converge on one slug, and
/// the seed import prunes legacy per-document rows.
/// </summary>
public sealed class ContentApiGeoSeedTests : IDisposable
{
    private readonly string _root;
    private readonly string _dbPath;

    public ContentApiGeoSeedTests()
    {
        _root = Path.Combine(Path.GetTempPath(), "enigma-ng-geo-seed-tests", Guid.NewGuid().ToString("N"));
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

    // Fixture registry mirroring the src\Data\locations.json shape with the entries
    // the test Where strings reference.
    private const string LocationsJson = """
        {
          "updatedUtc": "2027-01-01",
          "locations": [
            { "slug": "bletchley-park", "name": "Bletchley Park, Buckinghamshire", "latitude": 51.9975, "longitude": -0.7411, "sourceUrl": "https://www.openstreetmap.org/way/235892598", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["bletchley park", "bletchley"] },
            { "slug": "maida-vale", "name": "Maida Vale, London", "latitude": 51.5299, "longitude": -0.1857, "sourceUrl": "https://nominatim.openstreetmap.org/search?q=Maida+Vale", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["maida vale"] },
            { "slug": "wilmslow", "name": "Wilmslow, Cheshire", "latitude": 53.3261, "longitude": -2.2328, "sourceUrl": "https://nominatim.openstreetmap.org/search?q=Wilmslow", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["wilmslow"] },
            { "slug": "cheltenham", "name": "Cheltenham, Gloucestershire", "latitude": 51.8996, "longitude": -2.0712, "sourceUrl": "https://nominatim.openstreetmap.org/search?q=Cheltenham", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["cheltenham"] },
            { "slug": "gloucester", "name": "Gloucester, England", "latitude": 51.8654, "longitude": -2.2458, "sourceUrl": "https://nominatim.openstreetmap.org/search?q=Gloucester", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["gloucester", "gloucestershire"] },
            { "slug": "eastcote", "name": "Eastcote, London (ex-RAF station, GCHQ)", "latitude": 51.5767, "longitude": -0.3965, "sourceUrl": "https://nominatim.openstreetmap.org/search?q=Eastcote", "source": "OSM Nominatim (2027-01-01)", "verification": "Approximate", "note": "fixture", "aliases": ["eastcote"] },
            { "slug": "poznan", "name": "Pozna\u0144, Poland", "latitude": 52.4007, "longitude": 16.9197, "sourceUrl": "https://nominatim.openstreetmap.org/search?q=Poznan", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["poznan"] },
            { "slug": "washington-dc", "name": "Washington, D.C.", "latitude": 38.8951, "longitude": -77.0364, "sourceUrl": "https://nominatim.openstreetmap.org/search?q=Washington", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["washington"] },
            { "slug": "midway-atoll", "name": "Midway Atoll", "latitude": 28.2337, "longitude": -177.3679, "sourceUrl": "https://nominatim.openstreetmap.org/search?q=Midway", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["midway"] },
            { "slug": "berlin", "name": "Berlin, Germany", "latitude": 52.5174, "longitude": 13.3951, "sourceUrl": "https://nominatim.openstreetmap.org/search?q=Berlin", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["berlin"] },
            { "slug": "berlin-tempelhof", "name": "Berlin-Tempelhof (ChiMaAG factory)", "latitude": 52.4633, "longitude": 13.3864, "sourceUrl": "https://nominatim.openstreetmap.org/search?q=Tempelhof", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["tempelhof", "chimaag"] },
            { "slug": "the-hague", "name": "The Hague, Netherlands", "latitude": 52.08, "longitude": 4.3113, "sourceUrl": "https://nominatim.openstreetmap.org/search?q=The+Hague", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["the hague", "den haag"] },
            { "slug": "delft", "name": "Delft, Netherlands", "latitude": 52.0114, "longitude": 4.3584, "sourceUrl": "https://nominatim.openstreetmap.org/search?q=Delft", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["delft"] },
            { "slug": "pyry-kabaty", "name": "Pyry / Kabaty Woods, near Warsaw", "latitude": 52.1321, "longitude": 21.0651, "sourceUrl": "https://nominatim.openstreetmap.org/search?q=Kabaty", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["pyry", "kabaty"] },
            { "slug": "warsaw", "name": "Warsaw, Poland", "latitude": 52.2334, "longitude": 21.0711, "sourceUrl": "https://nominatim.openstreetmap.org/search?q=Warsaw", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["warsaw"] }
          ]
        }
        """;

    private static LocationRegistry Registry() => LocationRegistry.Parse(LocationsJson);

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

    // ---- WhereGeoParser: every format variant from the research report ----

    [Fact]
    public void Hemisphere_Convention_Pair_Parses_Normalised_With_Raw_Preserved()
    {
        var match = Assert.Single(WhereGeoParser.Scan("Bletchley Park, Buckinghamshire (51.9975°N, 0.7406°W)"));
        Assert.True(match.IsValid);
        Assert.Equal(51.9975, match.Latitude, 9);
        Assert.Equal(-0.7406, match.Longitude, 9);
        Assert.Equal("51.9975°N, 0.7406°W", match.Raw); // original raw text preserved verbatim
    }

    [Fact]
    public void Double_Sign_Legacy_Form_Normalises_Instead_Of_Dropping()
    {
        // The P1 research finding: "38.89°N, -77.03°W" previously failed the regex
        // entirely (no location, no pin). Now: parsed, normalised to the hemisphere
        // convention, raw preserved.
        var dc = Assert.Single(WhereGeoParser.Scan("Washington, D.C., USA (38.89°N, -77.03°W)"));
        Assert.True(dc.IsValid);
        Assert.Equal(38.89, dc.Latitude, 9);
        Assert.Equal(-77.03, dc.Longitude, 9);
        Assert.Contains("-77.03°W", dc.Raw, StringComparison.Ordinal);

        // Southern-hemisphere double sign behaves the same (sign from the letter wins).
        var sydney = Assert.Single(WhereGeoParser.Scan("(-33.87°S, 151.21°E)"));
        Assert.True(sydney.IsValid);
        Assert.Equal(-33.87, sydney.Latitude, 9);
        Assert.Equal(151.21, sydney.Longitude, 9);
    }

    [Fact]
    public void Multiple_Pairs_Parse_In_Order_Of_Appearance()
    {
        var matches = WhereGeoParser.Scan(
            "Born: Maida Vale, London, UK (51.5230°N, 0.1919°W); primary work: Bletchley Park, " +
            "Buckinghamshire, UK (51.9981°N, 0.7411°W); died: Wilmslow, Cheshire, UK (53.3270°N, 2.2300°W)");
        Assert.Equal(3, matches.Count);
        Assert.All(matches, m => Assert.True(m.IsValid));
        Assert.Equal(51.523, matches[0].Latitude, 4);
        Assert.Equal(51.9981, matches[1].Latitude, 4);
        Assert.Equal(53.327, matches[2].Latitude, 4);
    }

    [Fact]
    public void Out_Of_Range_Pairs_Are_Rejected_With_A_Reason_Never_Silently_Dropped()
    {
        var lat = Assert.Single(WhereGeoParser.Scan("Nowhere (95°N, 10°E)"));
        Assert.False(lat.IsValid);
        Assert.NotNull(lat.RejectionReason);

        var lon = Assert.Single(WhereGeoParser.Scan("Nowhere (28.2°N, -181°W)"));
        Assert.False(lon.IsValid);
        Assert.NotNull(lon.RejectionReason);

        // FirstValidPair skips rejected pairs rather than consuming them.
        var (nullLat, nullLon) = WhereGeoParser.FirstValidPair("Nowhere (95°N, 10°E)");
        Assert.Null(nullLat);
        Assert.Null(nullLon);
    }

    [Fact]
    public void Bracketed_Curator_Annotations_Are_Not_Data()
    {
        // The corrected-content format records the original raw value in brackets;
        // the annotation pair must never become a coordinate or a location.
        var match = Assert.Single(WhereGeoParser.Scan(
            "Midway Atoll (28.2337°N, 177.3679°W) [corrected 2027-01-01: raw 28.2°N, -178.5°W — ~100 km too far west]"));
        Assert.True(match.IsValid);
        Assert.Equal(28.2337, match.Latitude, 4);
        Assert.Equal(-177.3679, match.Longitude, 4);
    }

    [Fact]
    public void Degree_Symbol_And_Wsp_Around_The_Comma_Are_Optional()
    {
        var match = Assert.Single(WhereGeoParser.Scan("Site (51.9975 N,0.7406 W)"));
        Assert.True(match.IsValid);
        Assert.Equal(51.9975, match.Latitude, 4);
        Assert.Equal(-0.7406, match.Longitude, 4);
    }

    [Fact]
    public void LooksLikeCoordinates_Flags_Coordinate_Looking_Text_For_Warning()
    {
        Assert.True(WhereGeoParser.LooksLikeCoordinates("approx. 38°N, 5°E"));
        Assert.False(WhereGeoParser.LooksLikeCoordinates("Battle of the Atlantic"));
    }

    // ---- LocationRegistry resolution: dedup, multi-place, ambiguity ----

    [Fact]
    public void Multi_Place_Where_Resolves_To_Its_Individual_Places()
    {
        // P2 regression: the old extractor produced ONE junk row named after the
        // whole concatenation. Now each place resolves individually, in order.
        var resolved = Registry().ResolveWhere(
            "Born: Maida Vale, London, UK (51.5230°N, 0.1919°W); primary work: Bletchley Park, " +
            "Buckinghamshire, UK (51.9981°N, 0.7411°W); died: Wilmslow, Cheshire, UK (53.3270°N, 2.2300°W)");
        Assert.Equal(["maida-vale", "bletchley-park", "wilmslow"], resolved.Select(l => l.Slug));
    }

    [Fact]
    public void Bletchley_Variants_Converge_On_One_Slug()
    {
        var registry = Registry();
        foreach (var where in new[]
        {
            "Bletchley Park, Bletchley, Buckinghamshire, England (51.9975°N, 0.7406°W)",
            "Hut 6, Bletchley Park, Buckinghamshire, England (51.9981°N, 0.7411°W)",
            "*The Cottage*, Bletchley Park, Buckinghamshire (51.9975°N, 0.7406°W)",
            "Bletchley Park: Milton Keynes, England (52.0015°N, 0.7404°W)",
        })
        {
            var resolved = Assert.Single(registry.ResolveWhere(where));
            Assert.Equal("bletchley-park", resolved.Slug);
        }
    }

    [Fact]
    public void Nearest_Canonical_Coordinate_Wins_When_Two_Places_Share_A_Clause()
    {
        // "Eastcote, then Cheltenham (51.9008°N, 2.0927°W)" — the pair belongs to
        // Cheltenham; free text alone cannot tell, the registry coordinate can.
        var resolved = Assert.Single(Registry().ResolveWhere(
            "post-war GCHQ: Eastcote, then Cheltenham (51.9008°N, 2.0927°W)"));
        Assert.Equal("cheltenham", resolved.Slug);

        // "... Cheltenham, Gloucestershire, England (51.8994°N, 2.0783°W)" — the
        // county suffix must not steal the pair from the town.
        var county = Assert.Single(Registry().ResolveWhere(
            "later: Cheltenham, Gloucestershire, England (51.8994°N, 2.0783°W)"));
        Assert.Equal("cheltenham", county.Slug);
    }

    [Fact]
    public void Coordinates_Without_A_Named_Place_Resolve_To_Nothing()
    {
        // E5: the Różycki loss point is unverified and unnamed in registry terms —
        // no guess, no row.
        Assert.Empty(Registry().ResolveWhere("died: Mediterranean Sea (approx. 38°N, 5°E)"));
    }

    [Fact]
    public void Diacritics_And_Punctuation_Are_Matching_Insensitive()
    {
        var resolved = Assert.Single(Registry().ResolveWhere("Born: Poznań, Poland (52.4064°N, 16.9252°E)"));
        Assert.Equal("poznan", resolved.Slug);
    }

    [Fact]
    public void Annotation_Originals_Do_Not_Create_Second_Locations()
    {
        // E7 canonicalised line: the raw-value annotation mentions Tempelhof twice
        // but the clause resolves to exactly one place.
        var resolved = Registry().ResolveWhere(
            "Berlin, Germany — ChiMaAG factory: Berlin-Tempelhof (52.4633°N, 13.3864°E) [canonicalised 2027-01-01: raw 52.4538°N, 13.4067°E]");
        Assert.Equal(["berlin-tempelhof"], resolved.Select(l => l.Slug));
    }

    [Fact]
    public void Split_City_Clause_Resolves_Both_Cities()
    {
        // E6: the split Delft/The Hague line resolves to both entries.
        var resolved = Registry().ResolveWhere(
            "worked: Delft and The Hague, Netherlands (The Hague: 52.0800°N, 4.3113°E; Delft: 52.0114°N, 4.3584°E) [split 2027-01-01: raw single point 52.0705°N, 4.3007°E was The Hague]");
        Assert.Equal(["the-hague", "delft"], resolved.Select(l => l.Slug));
    }

    [Fact]
    public void Duplicate_Slugs_In_The_Registry_File_Are_Rejected()
    {
        var json = """
            { "locations": [
              { "slug": "x", "name": "X", "latitude": 1, "longitude": 1, "aliases": [] },
              { "slug": "x", "name": "X2", "latitude": 2, "longitude": 2, "aliases": [] }
            ] }
            """;
        Assert.ThrowsAny<System.Text.Json.JsonException>(() => LocationRegistry.Parse(json));
    }

    // ---- Seed import: registry rows converge, legacy rows prune ----

    [Fact]
    public async Task Seed_Registry_Rows_Converge_Duplicates_And_Prune_Legacy_Rows()
    {
        // One row per registry entry, regardless of how many documents mention them.
        const string MiniRegistryJson = """
            {
              "updatedUtc": "2027-01-01",
              "locations": [
                { "slug": "bletchley-park", "name": "Bletchley Park, Buckinghamshire", "latitude": 51.9975, "longitude": -0.7411, "sourceUrl": "https://www.openstreetmap.org/way/235892598", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["bletchley park", "bletchley"] },
                { "slug": "maida-vale", "name": "Maida Vale, London", "latitude": 51.5299, "longitude": -0.1857, "sourceUrl": "https://nominatim.openstreetmap.org/search?q=Maida+Vale", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["maida vale"] },
                { "slug": "wilmslow", "name": "Wilmslow, Cheshire", "latitude": 53.3261, "longitude": -2.2328, "sourceUrl": "https://nominatim.openstreetmap.org/search?q=Wilmslow", "source": "OSM Nominatim (2027-01-01)", "verification": "Verified", "note": "fixture", "aliases": ["wilmslow"] }
              ]
            }
            """;

        Directory.CreateDirectory(Path.Combine(_root, "profiles"));
        File.WriteAllText(Path.Combine(_root, "locations.json"), MiniRegistryJson);
        File.WriteAllText(Path.Combine(_root, "profiles", "alpha-bletchley.md"), """
            # Alpha

            | Field | Value |
            | --- | --- |
            | Who | Alpha |
            | Where | Bletchley Park, Buckinghamshire (51.9975°N, 0.7406°W) |
            """);
        File.WriteAllText(Path.Combine(_root, "profiles", "beta-hut6.md"), """
            # Beta

            | Field | Value |
            | --- | --- |
            | Who | Beta |
            | Where | Hut 6, Bletchley Park, Buckinghamshire, England (51.9981°N, 0.7411°W) |
            """);
        File.WriteAllText(Path.Combine(_root, "profiles", "gamma-turing.md"), """
            # Gamma

            | Field | Value |
            | --- | --- |
            | Who | Gamma |
            | Where | Born: Maida Vale, London, UK (51.5230°N, 0.1919°W); died: Wilmslow, Cheshire, UK (53.3270°N, 2.2300°W) |
            """);

        await using var db = CreateDb();

        // Legacy per-document junk row (the pre-fix shape) must be pruned by the
        // registry-driven import — this is the Bletchley convergence.
        db.Locations.Add(new MachineLocation
        {
            Id = "bletchley-park-bletchley-buckinghamshire-england",
            Name = "Bletchley Park, Bletchley, Buckinghamshire, England",
            Latitude = 51.9975,
            Longitude = -0.7406,
        });
        await db.SaveChangesAsync();

        var report = await CreateLoader().ImportAsync(db, _root);

        // One row per registry entry (3), regardless of how many documents mention them.
        Assert.Equal(3, report.Locations);
        var locations = await db.Locations.ToListAsync();
        Assert.Equal(3, locations.Count);
        Assert.DoesNotContain(locations, l => l.Id.StartsWith("bletchley-park-bletchley"));

        var bletchley = await db.Locations.SingleAsync(l => l.Id == "bletchley-park");
        Assert.Equal("Bletchley Park, Buckinghamshire", bletchley.Name);
        Assert.Equal(51.9975, bletchley.Latitude, 4);
        Assert.Equal(-0.7411, bletchley.Longitude, 4);
        // First referencing document (alphabetical) wins attribution.
        Assert.Equal("profiles/alpha-bletchley.md", bletchley.SourceFile);

        // Multi-place profile: both places referenced, first pair feeds the entity.
        var gamma = await db.Profiles.SingleAsync(p => p.Id == "gamma-turing");
        Assert.Equal(51.523, gamma.Latitude!.Value, 4);
        Assert.Equal(-0.1919, gamma.Longitude!.Value, 4);
        Assert.Equal("profiles/gamma-turing.md", (await db.Locations.SingleAsync(l => l.Id == "maida-vale")).SourceFile);
        Assert.Equal("profiles/gamma-turing.md", (await db.Locations.SingleAsync(l => l.Id == "wilmslow")).SourceFile);
    }

    [Fact]
    public async Task Seed_Double_Sign_Where_Feeds_Entity_Coordinates_Instead_Of_Null()
    {
        Directory.CreateDirectory(Path.Combine(_root, "profiles"));
        File.WriteAllText(Path.Combine(_root, "locations.json"), LocationsJson);
        File.WriteAllText(Path.Combine(_root, "profiles", "rowlett-like.md"), """
            # Rowlett-like

            | Field | Value |
            | --- | --- |
            | Who | Rowlett-like |
            | Where | worked: Signal Intelligence Service, Washington, D.C., USA (38.89°N, -77.03°W) |
            """);

        await using var db = CreateDb();
        await CreateLoader().ImportAsync(db, _root);

        // Regression: the double-sign row previously yielded NO location at all.
        var profile = await db.Profiles.SingleAsync(p => p.Id == "rowlett-like");
        Assert.Equal(38.89, profile.Latitude!.Value, 4);
        Assert.Equal(-77.03, profile.Longitude!.Value, 4);
        var washington = await db.Locations.SingleAsync(l => l.Id == "washington-dc");
        Assert.Equal("profiles/rowlett-like.md", washington.SourceFile);
    }
}