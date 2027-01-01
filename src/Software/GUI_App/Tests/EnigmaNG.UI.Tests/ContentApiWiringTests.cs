using System.Net;
using System.Text;
using Avalonia.Headless.XUnit;
using ThePinkMile.Enigmatic.Content;
using ThePinkMile.Enigmatic.HardwareContracts;
using ThePinkMile.Enigmatic.Shell;
using ThePinkMile.Enigmatic.Slices.Configuration;
using ThePinkMile.Enigmatic.Slices.Configurations;
using ThePinkMile.Enigmatic.Slices.Dashboard;
using ThePinkMile.Enigmatic.Slices.Hardware;
using ThePinkMile.Enigmatic.Slices.History;
using ThePinkMile.Enigmatic.Slices.LiveModel;
using ThePinkMile.Enigmatic.Slices.Map;
using ThePinkMile.Enigmatic.Slices.Profiles;
using ThePinkMile.Enigmatic.Slices.Settings;
using ThePinkMile.Enigmatic.Slices.Timeline;
using ThePinkMile.Enigmatic.Slices.Topics;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Pins the ContentApi app-side wiring (ADR_CONTENT_API.md §7 as amended by the
/// owner 2026-12-31, DEC-111): slices read content through <see cref="IContentClient"/>
/// with NO fallback chain — live API content is mapped and swapped in; an unavailable
/// API marks the read Unavailable, flips <see cref="IContentClient.AvailabilityChanged"/>,
/// drives the dashboard's degraded state and disables the Educational navigation.
/// </summary>
public sealed class ContentApiWiringTests
{
    private const string ProfilesPayload = """
        [{"id":"oliver-strachey","name":"Oliver Strachey","summary":"Table-top cryptanalyst",
          "whenText":"1899-1983","whereText":"Bletchley Park","imagePath":"../images/oliver-strachey.jpg",
          "bodyMarkdown":"# Early life\n\nBorn in Liverpool.\n\n## Bletchley\n\nBroke Enigma traffic."},
         {"id":"dilly-knox","name":"Dilly Knox","summary":"Classicist cryptanalyst",
          "whenText":"1884","whereText":"Bletchley Park","imagePath":"../images/dilly-knox.jpg",
          "bodyMarkdown":"## Career\n\nClassical cryptanalysis pioneer."}]
        """;

    private const string ImagesPayload = """
        [{"id":"oliver-strachey.jpg","subject":"Oliver Strachey","license":"CC BY-SA 4.0",
          "attribution":"Photo: Bletchley Park Trust","sourceUrl":"https://commons.wikimedia.org/wiki/File:Strachey.jpg"},
         {"id":"dilly-knox.jpg","subject":"Dilly Knox","license":"PD-1945",
          "attribution":"None required","sourceUrl":null}]
        """;

    private const string TopicsPayload = """
        [{"id":"polish-cipher-bureau","title":"The Polish Cipher Bureau","summary":"Before Bletchley",
          "whenText":"1919-1939","whereText":"Warsaw","sectionsJson":"[]","imagePath":null,
          "bodyMarkdown":"## The team\n\nRigorously trained.\n\n## Sources\n\n- Some source\n"}]
        """;

    private const string ReferencesPayload = """
        [{"id":"topic:polish-cipher-bureau#1","entityType":"topic","entityId":"polish-cipher-bureau","ordinal":1,
          "citation":"Wikipedia: Cipher bureau","url":"https://en.wikipedia.org/wiki/Cipher_bureau","license":null,"note":null},
         {"id":"configuration:enigma-i-wehrmacht#1","entityType":"configuration","entityId":"enigma-i-wehrmacht","ordinal":1,
          "citation":"Crypto Museum","url":"https://cryptomuseum.com","license":"CC0","note":"wirings"}]
        """;

    private const string LinksPayload = """
        [{"id":"topic:polish-cipher-bureau-related-profile:oliver-strachey","sourceType":"topic",
          "sourceId":"polish-cipher-bureau","kind":"related","targetType":"profile","targetId":"oliver-strachey"}]
        """;

    // --- RestContentClient: live mapping ---

    [AvaloniaFact]
    public void LiveProfiles_Map_To_LibraryShapes_With_Bio_And_Image_Filename()
    {
        var client = CreateClient(request => request.RequestUri!.AbsolutePath switch
        {
            "/api/content/profiles" => Json(ProfilesPayload),
            "/api/content/images" => Json(ImagesPayload),
            _ => throw new InvalidOperationException(request.RequestUri.AbsolutePath),
        });

        var read = client.GetProfilesAsync().GetAwaiter().GetResult();

        Assert.Equal(ContentSource.LiveApi, read.Source);
        Assert.Equal(2, read.Items.Count);
        var profile = Assert.Single(read.Items, p => p.Id == "oliver-strachey");
        Assert.Equal("Oliver Strachey", profile.Name);
        Assert.Equal("Table-top cryptanalyst", profile.Role);
        Assert.Equal("oliver-strachey.jpg", profile.Image);
        Assert.Equal(
            new[] { "Early life", "Born in Liverpool.", "Bletchley", "Broke Enigma traffic." },
            profile.Bio.Select(b => b.Text).ToArray());
        Assert.Equal(new[] { true, false, true, false }, profile.Bio.Select(b => b.Heading).ToArray());
    }

    [AvaloniaFact]
    public void LiveProfiles_Carry_Image_Attribution_Joined_By_Filename()
    {
        // Owner decision 2026-12-31: attribution/licence metadata lives in the API's
        // images table; API-sourced profiles keep their attribution via the join.
        var client = CreateClient(request => request.RequestUri!.AbsolutePath switch
        {
            "/api/content/profiles" => Json(ProfilesPayload),
            "/api/content/images" => Json(ImagesPayload),
            _ => throw new InvalidOperationException(request.RequestUri.AbsolutePath),
        });

        var read = client.GetProfilesAsync().GetAwaiter().GetResult();

        Assert.Equal("Photo: Bletchley Park Trust", read.Items.Single(p => p.Id == "oliver-strachey").Attribution);
        // The manifest's "None required" sentinel renders as no attribution line.
        Assert.Null(read.Items.Single(p => p.Id == "dilly-knox").Attribution);
    }

    [AvaloniaFact]
    public void FailedImagesRead_Keeps_Profiles_Unattributed()
    {
        // Attribution is metadata, not content: a failed images read must not drop
        // the profiles the API did serve (availability still flips — FetchAsync).
        var client = CreateClient(request => request.RequestUri!.AbsolutePath == "/api/content/images"
            ? throw new HttpRequestException("images endpoint down")
            : Json(ProfilesPayload));

        var read = client.GetProfilesAsync().GetAwaiter().GetResult();

        Assert.Equal(ContentSource.LiveApi, read.Source);
        Assert.Equal(2, read.Items.Count);
        Assert.All(read.Items, p => Assert.Null(p.Attribution));
    }

    [AvaloniaFact]
    public void LiveTopics_Carry_StructuredReferences_Links_And_BodySections()
    {
        var client = CreateClient(request => request.RequestUri!.AbsolutePath switch
        {
            "/api/content/topics" => Json(TopicsPayload),
            "/api/content/references" => Json(ReferencesPayload),
            "/api/content/links" => Json(LinksPayload),
            "/api/content/profiles" => Json(ProfilesPayload),
            _ => throw new InvalidOperationException(request.RequestUri.AbsolutePath),
        });

        var read = client.GetTopicsAsync().GetAwaiter().GetResult();

        Assert.Equal(ContentSource.LiveApi, read.Source);
        var topic = Assert.Single(read.Items);
        Assert.Equal("The Polish Cipher Bureau", topic.Title);
        var section = Assert.Single(topic.Sections);
        Assert.Equal("The team", section.Heading);
        Assert.Equal(new[] { "Rigorously trained." }, section.Paragraphs.ToArray());

        var reference = Assert.Single(topic.References);
        Assert.Equal("Wikipedia: Cipher bureau", reference.Citation);
        Assert.Equal("https://en.wikipedia.org/wiki/Cipher_bureau", reference.Url);

        // Cross-entity chip from the links table, labelled from the fetched corpus.
        var link = Assert.Single(topic.Related);
        Assert.Equal("profile", link.Kind);
        Assert.Equal("oliver-strachey", link.Target);
        Assert.Equal("Oliver Strachey", link.Label);
    }

    [AvaloniaFact]
    public void LiveConfigurationCitations_Filter_The_References_Table()
    {
        var client = CreateClient(request => Json(ReferencesPayload));

        var read = client.GetConfigurationCitationsAsync().GetAwaiter().GetResult();

        Assert.Equal(ContentSource.LiveApi, read.Source);
        var citation = Assert.Single(read.Items); // the topic citation is filtered out
        Assert.Equal("enigma-i-wehrmacht", citation.DefinitionId);
        Assert.Equal("Crypto Museum", citation.Citation);
        Assert.Equal("CC0", citation.License);
    }

    // --- RestContentClient: no fallback, availability signal ---

    [AvaloniaFact]
    public void UnavailableApi_Reports_Unavailable_With_Empty_Items_And_Fires_Event()
    {
        var client = CreateClient(_ => throw new HttpRequestException("connection refused"));
        var flips = new List<bool>();
        client.AvailabilityChanged += available => flips.Add(available);

        var profiles = client.GetProfilesAsync().GetAwaiter().GetResult();
        var topics = client.GetTopicsAsync().GetAwaiter().GetResult();
        var citations = client.GetConfigurationCitationsAsync().GetAwaiter().GetResult();

        Assert.All(new[] { profiles.Source, topics.Source, citations.Source }, source =>
            Assert.Equal(ContentSource.Unavailable, source));
        Assert.All(new object[] { profiles.Items, topics.Items, citations.Items }, items =>
            Assert.Empty((System.Collections.IEnumerable)items));
        Assert.False(client.IsAvailable);
        Assert.Equal(new[] { false }, flips); // one flip, not one per read
    }

    [AvaloniaFact]
    public void Availability_Flips_Back_On_Recovery()
    {
        var served = false;
        var client = CreateClient(_ =>
        {
            if (!served)
            {
                throw new HttpRequestException("connection refused");
            }

            return Json(ProfilesPayload);
        });
        var flips = new List<bool>();
        client.AvailabilityChanged += available => flips.Add(available);

        Assert.Equal(ContentSource.Unavailable, client.GetProfilesAsync().GetAwaiter().GetResult().Source);
        served = true;
        var recovered = client.GetProfilesAsync().GetAwaiter().GetResult();

        Assert.Equal(ContentSource.LiveApi, recovered.Source);
        Assert.True(client.IsAvailable);
        Assert.Equal(new[] { false, true }, flips);
    }

    // --- Slice view-models ---

    [AvaloniaFact]
    public void ProfilesViewModel_Replaces_Content_And_Preserves_Selection()
    {
        var embedded = ProfileLibrary.Load();
        var keep = embedded[1];
        var fake = new FakeContentClient();
        fake.Profiles = new ContentRead<LibraryProfile>(
            [
                new LibraryProfile { Id = keep.Id, Name = keep.Name, Role = "API role", Bio = [new BioItem { Text = "API bio" }] },
                new LibraryProfile { Id = "api-only", Name = "API Only", Bio = [new BioItem { Text = "b" }] },
            ],
            ContentSource.LiveApi);

        var vm = new ProfilesViewModel(fake);
        vm.Selected = vm.Profiles.First(p => p.Name == keep.Name);
        vm.RefreshAsync().GetAwaiter().GetResult();

        Assert.Equal(ContentSource.LiveApi, vm.ContentSource);
        Assert.Equal(2, vm.Profiles.Count);
        Assert.Equal("API role", vm.Selected!.Role); // selection preserved by name, content swapped
        Assert.Equal("API bio", vm.Selected.Bio[0].Text);
    }

    [AvaloniaFact]
    public void ProfilesViewModel_Marks_Unavailable_Without_Fallback_Content()
    {
        var fake = new FakeContentClient
        {
            Profiles = new ContentRead<LibraryProfile>([], ContentSource.Unavailable),
        };
        var vm = new ProfilesViewModel(fake);
        var embeddedCount = vm.Profiles.Count;

        vm.RefreshAsync().GetAwaiter().GetResult();

        Assert.Equal(ContentSource.Unavailable, vm.ContentSource);
        Assert.Equal(embeddedCount, vm.Profiles.Count); // fixture content untouched, nothing swapped in
    }

    [AvaloniaFact]
    public void TopicsViewModel_Replaces_Topics_And_Profiles()
    {
        var fake = new FakeContentClient();
        fake.Topics = new ContentRead<TopicDoc>(
            [new TopicDoc
            {
                Id = "api-topic",
                Title = "API Topic",
                Related = [new TopicLink("API Person", "api-profile", "profile")],
                References = [new TopicReference { Ordinal = 1, Citation = "Src" }],
            }],
            ContentSource.LiveApi);
        fake.Profiles = new ContentRead<LibraryProfile>(
            [new LibraryProfile { Id = "api-profile", Name = "API Person" }],
            ContentSource.LiveApi);

        var vm = new TopicsViewModel(fake);
        vm.RefreshAsync().GetAwaiter().GetResult();

        Assert.Equal(ContentSource.LiveApi, vm.ContentSource);
        var topic = Assert.Single(vm.Topics);
        Assert.Equal("API Topic", topic.Title);
        Assert.Same(topic, vm.Selected);
        // Deep-link chips resolve against the refreshed profile list.
        Assert.Contains(vm.ResolvedRelated, r => r.DisplayLabel == "Profile: API Person");
    }

    [AvaloniaFact]
    public void HistoryViewModel_Overrides_Citations_From_References_Table()
    {
        var fake = new FakeContentClient();
        fake.Citations = new ContentRead<ConfigurationCitation>(
            [new ConfigurationCitation("enigma-i-wehrmacht", "API Citation", "https://example.test", "CC0", null)],
            ContentSource.LiveApi);

        var vm = new HistoryViewModel(fake);
        var firstId = vm.Selected!.DefinitionId;
        vm.RefreshAsync().GetAwaiter().GetResult();

        Assert.Equal(ContentSource.LiveApi, vm.ContentSource);
        Assert.Equal(firstId, vm.Selected!.DefinitionId); // selection preserved

        var overridden = vm.Machines.Single(m => m.DefinitionId == "enigma-i-wehrmacht");
        var citation = Assert.Single(overridden.References);
        Assert.Equal("API Citation", citation.Citation);
        Assert.Equal("CC0", citation.License);

        // Machines without API citations keep the embedded references.json copy.
        var embeddedCopy = vm.Machines.Single(m => m.DefinitionId == firstId);
        Assert.Null(embeddedCopy.ReferenceOverride);
        Assert.NotEmpty(embeddedCopy.References);
    }

    // --- Degraded system state (owner decision 2026-12-31) ---

    [AvaloniaFact]
    public void DashboardViewModel_Shows_ContentApi_Degraded_State()
    {
        var fake = new FakeContentClient();
        var vm = new DashboardViewModel(new StubHardwareClient(), content: fake);
        Assert.False(vm.IsContentApiDegraded);

        fake.RaiseAvailability(false);
        Assert.True(vm.IsContentApiDegraded);
        Assert.Contains("unavailable", vm.ContentApiStatusText, StringComparison.OrdinalIgnoreCase);

        fake.RaiseAvailability(true);
        Assert.False(vm.IsContentApiDegraded);
    }

    [AvaloniaFact]
    public void Shell_Disables_Educational_Navigation_When_ContentApi_Unavailable()
    {
        var fake = new FakeContentClient();
        var shell = CreateShell(fake);
        shell.Navigate(SliceId.Topics);
        Assert.True(shell.IsEducationalNavEnabled);

        fake.RaiseAvailability(false);

        Assert.False(shell.IsEducationalNavEnabled);
        Assert.False(shell.EducationalSectionOpen);
        Assert.Equal(SliceId.Dashboard, shell.ActiveSlice); // returned from the dead section

        fake.RaiseAvailability(true);
        Assert.True(shell.IsEducationalNavEnabled);
    }

    // --- Test doubles ---

    private static RestContentClient CreateClient(Func<HttpRequestMessage, HttpResponseMessage> handler) =>
        new(new HttpClient(new StubHttpHandler(handler)), new ContentApiConnectionSettings { BaseUrl = "http://test.local" });

    private static HttpResponseMessage Json(string payload) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json"),
        };

    private static ShellViewModel CreateShell(FakeContentClient content)
    {
        var hardware = new StubHardwareClient { Detected = false };
        return new ShellViewModel(
            hardware,
            new DashboardViewModel(hardware),
            new HistoryViewModel(),
            new ConfigurationViewModel(hardware),
            new LiveModelViewModel(),
            new TimelineViewModel(),
            new MapViewModel(),
            new ProfilesViewModel(),
            new ConfigurationsViewModel(),
            new TopicsViewModel(),
            new SettingsViewModel(),
            content);
    }

    private sealed class StubHttpHandler(Func<HttpRequestMessage, HttpResponseMessage> response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(response(request));
    }

    private sealed class FakeContentClient : IContentClient
    {
        public event Action<bool>? AvailabilityChanged;

        public bool IsAvailable { get; private set; } = true;

        public ContentRead<LibraryProfile> Profiles { get; set; } = new([], ContentSource.Embedded);
        public ContentRead<TopicDoc> Topics { get; set; } = new([], ContentSource.Embedded);
        public ContentRead<ConfigurationCitation> Citations { get; set; } = new([], ContentSource.Embedded);

        public void RaiseAvailability(bool available)
        {
            IsAvailable = available;
            AvailabilityChanged?.Invoke(available);
        }

        public Task<ContentRead<LibraryProfile>> GetProfilesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(Profiles);

        public Task<ContentRead<TopicDoc>> GetTopicsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(Topics);

        public Task<ContentRead<ConfigurationCitation>> GetConfigurationCitationsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(Citations);
    }
}

/// <summary>In-memory hardware client so shell tests never touch a real port
/// (mirrors the SmokeUiTests stub).</summary>
file sealed class StubHardwareClient : IHardwareClient
{
    public bool Detected { get; set; }

    public Task<bool> ProbeAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(Detected);

    public Task<HardwareStatus?> GetStatusAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<HardwareStatus?>(null);

    public Task<IReadOnlyList<TelemetryReading>> GetTelemetryAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<TelemetryReading>>(Array.Empty<TelemetryReading>());

    public Task<SystemStats?> GetSystemStatsAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<SystemStats?>(null);

    public Task<EncoderStatus?> GetEncoderStatusAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<EncoderStatus?>(null);

    public Task<IReadOnlyList<DeviceEvent>> GetRecentEventsAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<DeviceEvent>>(Array.Empty<DeviceEvent>());

    public Task<string?> GetConfigurationAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<string?>(null);

    public Task<bool> SetConfigurationAsync(string definitionJson, CancellationToken cancellationToken = default) =>
        Task.FromResult(true);

    public Task<ProgrammingStatus> GetProgrammingStatusAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(new ProgrammingStatus(false, 0, null));

    public Task<ProgrammingStatus> StartProgrammingAsync(string target, CancellationToken cancellationToken = default) =>
        Task.FromResult(new ProgrammingStatus(false, 0, null));
}