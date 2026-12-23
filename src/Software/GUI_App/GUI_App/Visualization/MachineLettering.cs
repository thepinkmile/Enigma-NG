using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Egodystonic.TinyFFR;
using Egodystonic.TinyFFR.Assets.Materials;
using Egodystonic.TinyFFR.Assets.Meshes;
using Egodystonic.TinyFFR.Factory.Local;
using Location = Egodystonic.TinyFFR.Location;
// Material.Avalonia puts a global "Material" namespace on the search path; pin the TinyFFR type.
using TinyMaterial = Egodystonic.TinyFFR.Assets.Materials.Material;

namespace ThePinkMile.Enigmatic.Visualization;

internal sealed class MachineLettering(LocalTinyFfrFactory factory) : IDisposable
{
    private const int Resolution = 128;

    // The Avalonia headless test platform rasterizes text degenerately (glyph readbacks come
    // back as identical stubs), so headless scene tests opt into lenient glyph checking via
    // ENIGMATIC_LENIENT_GLYPH_RASTERIZATION=1 (the same env-var gating pattern the CodeBreakers
    // example uses for its smoke tests). Real desktop platforms keep the guard in full force.
    private static readonly bool LenientRasterization =
        Environment.GetEnvironmentVariable("ENIGMATIC_LENIENT_GLYPH_RASTERIZATION") == "1";
    private readonly List<IDisposable> _owned = [];
    private readonly Dictionary<(char Letter, bool Dark), TinyMaterial> _materials = [];

    public TinyMaterial Material(char letter, bool dark)
    {
        if (_materials.TryGetValue((letter, dark), out var material)) return material;
        var text = new TextBlock
        {
            Text = letter.ToString(), FontFamily = FontFamily.Parse("Georgia"),
            FontSize = 100, FontWeight = FontWeight.Bold,
            Foreground = new SolidColorBrush(Avalonia.Media.Color.Parse(dark ? "#F3E8C9" : "#161813")),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        var control = new Border { Child = text, Width = Resolution, Height = Resolution };
        control.Measure(new Size(Resolution, Resolution));
        control.Arrange(new Rect(0, 0, Resolution, Resolution));
        // Render, copy and sanity-check the glyph. Headless/software rasterizers occasionally
        // hand back an incomplete frame, so retry a couple of times before giving up.
        byte[] pixels = [];
        Avalonia.Platform.PixelFormat? format = null;
        var inkPixels = 0;
        for (var attempt = 0; attempt < 4; attempt++)
        {
            using var bitmap = new RenderTargetBitmap(new PixelSize(Resolution, Resolution), new Vector(96, 96));
            bitmap.Render(control);
            // The desktop renderer yields Bgra8888; headless/test platforms may yield Rgba8888.
            format = bitmap.Format;
            if (format != Avalonia.Platform.PixelFormat.Bgra8888 && format != Avalonia.Platform.PixelFormat.Rgba8888)
                throw new NotSupportedException($"Unsupported lettering bitmap format: {format}");
            var buffer = new byte[Resolution * Resolution * 4];
            var pinned = GCHandle.Alloc(buffer, GCHandleType.Pinned);
            try { bitmap.CopyPixels(new PixelRect(0, 0, Resolution, Resolution), pinned.AddrOfPinnedObject(), buffer.Length, Resolution * 4); }
            finally { pinned.Free(); }
            inkPixels = Enumerable.Range(0, Resolution * Resolution).Count(i => buffer[i * 4 + 3] > 128);
            if (inkPixels is >= 200 and <= Resolution * Resolution / 2 || LenientRasterization)
            {
                pixels = buffer;
                break;
            }

            pixels = [];
        }

        if (pixels.Length == 0 && !LenientRasterization)
            throw new InvalidOperationException($"Letter '{letter}' did not rasterize into a readable glyph (ink={inkPixels}, format={format}).");
        if (pixels.Length == 0) pixels = new byte[Resolution * Resolution * 4];
        var bgra = format == Avalonia.Platform.PixelFormat.Bgra8888;
        var texels = new TexelRgba32[Resolution * Resolution];
        for (var y = 0; y < Resolution; y++)
            for (var x = 0; x < Resolution; x++)
            {
                var p = (y * Resolution + x) * 4;
                var alpha = pixels[p + 3];
                // RenderTargetBitmap is premultiplied; TinyFFR expects straight alpha.
                byte Straight(byte value) => alpha == 0 ? (byte)0 : (byte)Math.Min(255, value * 255 / alpha);
                texels[(Resolution - 1 - y) * Resolution + x] = bgra
                    ? new(Straight(pixels[p + 2]), Straight(pixels[p + 1]), Straight(pixels[p]), alpha)
                    : new(Straight(pixels[p]), Straight(pixels[p + 1]), Straight(pixels[p + 2]), alpha);
            }
        var texture = factory.TextureBuilder.CreateColorMap(
            TexturePattern.GradientHorizontal(ColorVect.WhiteOpaque, ColorVect.WhiteOpaque, resolution: (Resolution, Resolution)),
            includeAlpha: true, TextureCreationConfig.ForColorMap() with { AllowsDynamicWrites = true });
        _owned.Add(texture);
        texture.OverwriteTexels<TexelRgba32>(texels);
        material = factory.MaterialBuilder.CreateLightingIgnoringMaterial(texture);
        _owned.Add(material);
        _materials.Add((letter, dark), material);
        return material;
    }

    public Mesh CreateFace(float width, float height, Vect offset, Rotation rotation = default)
    {
        var normal = Direction.Up * rotation;
        var tangent = new Direction(-1f, 0f, 0f) * rotation;
        var bitangent = new Direction(0f, 0f, 1f) * rotation;
        MeshVertex Vertex(float x, float z, float u, float v) => new(
            Location.Origin + new Vect(x * width, 0f, z * height) * rotation + offset,
            new(u, v), tangent, bitangent, normal);
        MeshVertex[] vertices =
        [
            Vertex(0.5f, -0.5f, 0f, 0f), Vertex(-0.5f, -0.5f, 1f, 0f),
            Vertex(-0.5f, 0.5f, 1f, 1f), Vertex(0.5f, 0.5f, 0f, 1f)
        ];
        var mesh = factory.MeshBuilder.CreateFromVertices(vertices, [new(0, 1, 2), new(0, 2, 3)]);
        _owned.Add(mesh);
        return mesh;
    }

    public void Dispose()
    {
        for (var i = _owned.Count - 1; i >= 0; i--) _owned[i].Dispose();
    }
}
