using System.Globalization;
using Avalonia.Headless.XUnit;
using ThePinkMile.Enigmatic.Controls;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Verifies the embedded-image pipeline: every portrait referenced by the educational slices
/// must resolve from the app's avares bundle (EnigmaNG.Desktop.csproj links src\Data\images as
/// Assets/Images/*). A regression here is silent at runtime (the converter swallows failures
/// and shows a placeholder), so it is pinned by a test.
/// </summary>
[Trait("Slice", "Chrome")]
[Trait("Batch", "B2")]
public sealed class EmbeddedImageTests
{
    [AvaloniaFact]
    public void Known_Portrait_Loads_From_Avares_Bundle()
    {
        var result = EmbeddedImageConverter.Instance.Convert(
            "alan-turing.jpg", typeof(object), null, CultureInfo.InvariantCulture);

        Assert.NotNull(result);
    }

    [AvaloniaFact]
    public void Every_Slice_Portrait_Resolves()
    {
        // Portraits referenced by Profiles / History / Map slices.
        var referenced = new[]
        {
            "julius-caesar.jpg", "al-kindi-manuscript.png", "leon-battista-alberti.jpg",
            "trithemius.jpg", "blaise-de-vigenere.jpg", "charles-babbage.jpg",
            "charles-wheatstone.jpg", "arthur-scherbius.jpg", "marian-rejewski.jpg",
            "jerzy-rozycki.jpg", "henryk-zygalski.jpg", "alan-turing.jpg",
            "hugh-alexander.jpg", "winston-churchill.jpg", "colin-grazier-memorial.jpg",
            "william-friedman.jpg", "enigma-i-Wehrmacht.jpg", "bletchley-park-mansion.jpg",
        };

        foreach (var file in referenced)
        {
            var result = EmbeddedImageConverter.Instance.Convert(
                file, typeof(object), null, CultureInfo.InvariantCulture);
            Assert.True(result is not null, $"Embedded image '{file}' did not resolve from the avares bundle.");
        }
    }

    [AvaloniaFact]
    public void Missing_Image_Returns_Null_For_Placeholder_Fallback()
    {
        var result = EmbeddedImageConverter.Instance.Convert(
            "no-such-file.jpg", typeof(object), null, CultureInfo.InvariantCulture);

        Assert.Null(result);
    }
}
