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
/// runtime from the embedded <c>Content/profiles.json</c> (see ProfileLibrary).
/// Portraits are the PD / CC / CC0 assets in <c>src\Data\images</c> with manifest-
/// correct attributions; disputed assets are excluded by the generator.
/// </summary>
public sealed partial class ProfilesViewModel : ObservableObject
{
    private const double DefaultPhotoTrackWidth = 160;
    private const double MinPhotoTrackWidth = 96;
    private const double MaxPhotoTrackWidth = 560;

    private double _photoTrackWidth = DefaultPhotoTrackWidth;

    [NotifyPropertyChangedFor(nameof(HasImage), nameof(PhotoTrackWidth), nameof(PhotoHeight))]
    [ObservableProperty] private CipherProfile? _selected;

    /// <summary>Case-insensitive search over name and role; empty shows every profile.</summary>
    [ObservableProperty] private string _searchText = string.Empty;

    public IReadOnlyList<CipherProfile> Profiles { get; } = Build();

    /// <summary>Profiles matching <see cref="SearchText"/> — drives the list rail.</summary>
    public IReadOnlyList<CipherProfile> FilteredProfiles
    {
        get
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                return Profiles;
            }

            return
            [
                .. Profiles.Where(p =>
                    p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.Role.Contains(SearchText, StringComparison.OrdinalIgnoreCase)),
            ];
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

    public ProfilesViewModel() => Selected = Profiles[0];

    private static IReadOnlyList<CipherProfile> Build() =>
    [
        ..ProfileLibrary.Load().Select(p => new CipherProfile(
            p.Name,
            p.Role,
            p.Bio,
            p.Image,
            p.Attribution)),
    ];
}