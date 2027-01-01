using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using ThePinkMile.Enigmatic.Content;

namespace ThePinkMile.Enigmatic.Slices.Profiles;

/// <summary>
/// Display model for one profile: library-sourced name/role/full biography plus the
/// embedded portrait (filename under Assets/Images, or null for a placeholder) and its
/// licence attribution.
/// </summary>
/// <param name="Name">Full name.</param>
/// <param name="Role">Role / nationality label (library <c>What</c> lead clause).</param>
/// <param name="Bio">Full biography: headings and paragraphs from the content library.</param>
/// <param name="Image">Embedded portrait filename, or null for a placeholder.</param>
/// <param name="Attribution">Licence attribution shown under the biography (null when none required).</param>
public sealed record CipherProfile(
    string Name,
    string Role,
    IReadOnlyList<BioItem> Bio,
    string? Image = null,
    string? Attribution = null);

/// <summary>
/// Educational Profiles slice (wireframe 07): every figure from the <c>src\Data</c>
/// content library (30 profiles, c. 700 BC → 2021) with full biographies loaded at
/// runtime through <see cref="IContentClient"/> — the Content REST API when the
/// service is reachable, the embedded <c>Content/profiles.json</c> seed otherwise
/// (ADR_CONTENT_API.md §7). Portraits are the PD / CC / CC0 assets in
/// <c>src\Data\images</c> with manifest-correct attributions; disputed assets are
/// excluded by the generator.
/// </summary>
public sealed partial class ProfilesViewModel : ObservableObject
{
    private const double DefaultPhotoTrackWidth = 160;
    private const double MinPhotoTrackWidth = 96;
    private const double MaxPhotoTrackWidth = 560;

    private double _photoTrackWidth = DefaultPhotoTrackWidth;

    [NotifyPropertyChangedFor(nameof(HasImage), nameof(PhotoTrackWidth), nameof(PhotoHeight))]
    [ObservableProperty] private CipherProfile? _selected;

    /// <summary>Case-insensitive search over profile NAMES only (owner feedback C2,
    /// 2026-12-31); empty shows every profile. Role and biography text are deliberately
    /// not searched — matching on body content made the filter feel arbitrary.</summary>
    [ObservableProperty] private string _searchText = string.Empty;

    /// <summary>Profile list — embedded seed at startup, replaced by the Content REST API
    /// content when a client is injected and the refresh lands (ADR_CONTENT_API.md §7).</summary>
    [NotifyPropertyChangedFor(nameof(FilteredProfiles))]
    [ObservableProperty] private IReadOnlyList<CipherProfile> _profiles = [];

    private readonly IContentClient? _content;

    /// <summary>Which link of the fallback chain last served the profile content.</summary>
    public ContentSource ContentSource { get; private set; } = ContentSource.Embedded;

    /// <summary>Deep-link index (N-5, UX audit 2026-12-30): content-library id → profile,
    /// so the shell can select the profile a Topics chip promises instead of leaving the
    /// list rail on its default first entry. Rebuilt on every content refresh.</summary>
    private Dictionary<string, CipherProfile> _profilesById = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Profiles matching <see cref="SearchText"/> — drives the list rail.</summary>
    public IReadOnlyList<CipherProfile> FilteredProfiles
    {
        get
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                return Profiles;
            }

            return [.. Profiles.Where(p => p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase))];
        }
    }

    partial void OnSearchTextChanged(string value)
    {
        OnPropertyChanged(nameof(FilteredProfiles));

        // Keep the selection visible: fall back to the first match when the current
        // profile is filtered out.
        if (Selected is not null && !FilteredProfiles.Contains(Selected))
        {
            Selected = FilteredProfiles.FirstOrDefault();
        }
    }

    /// <summary>True when the selected profile carries an embedded portrait. Profiles without
    /// a portrait render no photo frame at all — the biography fills the pane instead.</summary>
    public bool HasImage => !string.IsNullOrEmpty(Selected?.Image);

    /// <summary>
    /// Portrait column width: the width the user dragged to (via the GridSplitter), or zero
    /// when the selected profile has no portrait so the content column takes the full pane.
    /// </summary>
    public GridLength PhotoTrackWidth
    {
        get => HasImage ? new GridLength(_photoTrackWidth, GridUnitType.Pixel) : default;
        set
        {
            var next = Math.Clamp(value.IsAbsolute ? value.Value : DefaultPhotoTrackWidth,
                MinPhotoTrackWidth, MaxPhotoTrackWidth);
            if (Math.Abs(next - _photoTrackWidth) < 0.5)
            {
                return;
            }

            _photoTrackWidth = next;
            OnPropertyChanged(nameof(PhotoTrackWidth));
            OnPropertyChanged(nameof(PhotoHeight));
        }
    }

    /// <summary>Portrait height, kept proportional to the user-resized width (default 160 → 200).</summary>
    public double PhotoHeight => Math.Round(_photoTrackWidth * 1.25);

    /// <summary>Embedded-seed construction (tests, harness, offline floor).</summary>
    public ProfilesViewModel()
        : this(null)
    {
    }

    /// <summary>Content-API construction (DI): seeds from the embedded corpus so the
    /// slice renders immediately, then refreshes from the Content REST API in the
    /// background. The refresh never throws — unreachable content falls back to the
    /// embedded copy (RestContentClient owns the chain).</summary>
    public ProfilesViewModel(IContentClient? content)
    {
        _content = content;
        var built = Build(out var byId);
        _profilesById = byId;
        Profiles = built;
        Selected = Profiles.Count > 0 ? Profiles[0] : null;
        if (_content is not null)
        {
            _ = RefreshSafelyAsync();
        }
    }

    /// <summary>Pulls the profile content through the injected client and swaps it in,
    /// preserving the selected profile by name. No-op without a client. When the
    /// Content API is unavailable there is no fallback content (owner decision
    /// 2026-12-31): the source is marked Unavailable and the shell's degraded state
    /// takes over; the last good content is left untouched.</summary>
    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        if (_content is null)
        {
            return;
        }

        var read = await _content.GetProfilesAsync(cancellationToken);
        if (read.Source != ContentSource.LiveApi)
        {
            ContentSource = ContentSource.Unavailable;
            return;
        }

        ContentSource = ContentSource.LiveApi;
        Apply(read.Items);
    }

    private async Task RefreshSafelyAsync()
    {
        try
        {
            await RefreshAsync();
        }
        catch (Exception)
        {
            // Content stays on the embedded seed; never crash the slice over content.
        }
    }

    private void Apply(IReadOnlyList<LibraryProfile> items)
    {
        var byId = new Dictionary<string, CipherProfile>(StringComparer.OrdinalIgnoreCase);
        var list = new List<CipherProfile>(items.Count);
        foreach (var p in items)
        {
            var profile = new CipherProfile(p.Name, p.Role, p.Bio, p.Image, p.Attribution);
            list.Add(profile);
            byId[p.Id] = profile;
        }

        var keepName = Selected?.Name;
        Profiles = list;
        _profilesById = byId;
        Selected = keepName is null
            ? list.FirstOrDefault()
            : list.FirstOrDefault(p => string.Equals(p.Name, keepName, StringComparison.OrdinalIgnoreCase))
              ?? list.FirstOrDefault();
    }

    /// <summary>
    /// Deep-link selection (N-5, UX audit 2026-12-30): selects the profile whose
    /// content-library id matches (case-insensitive), clearing a search that would hide
    /// it so the selection is visible in the list rail. Returns false when the id is not
    /// in the library (the shell only fires resolved chips, so this is a guard, not a path).
    /// </summary>
    public bool SelectById(string id)
    {
        if (string.IsNullOrEmpty(id) || !_profilesById.TryGetValue(id, out var target))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(SearchText) && !FilteredProfiles.Contains(target))
        {
            SearchText = string.Empty;
        }

        Selected = target;
        return true;
    }

    private static IReadOnlyList<CipherProfile> Build(out Dictionary<string, CipherProfile> byId)
    {
        byId = new Dictionary<string, CipherProfile>(StringComparer.OrdinalIgnoreCase);
        var list = new List<CipherProfile>();
        foreach (var p in ProfileLibrary.Load())
        {
            var profile = new CipherProfile(p.Name, p.Role, p.Bio, p.Image, p.Attribution);
            list.Add(profile);
            byId[p.Id] = profile;
        }

        return list;
    }
}