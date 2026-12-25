// One pane of Liquid Glass: its shape and state (GlassPane), what the glass is made of (GlassMaterial), and the drawing
// that carries both to the render thread (GlassDrawing).

using Avalonia;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using SkiaSharp;

namespace Halqa.App.Controls.Glass;

internal enum GlassKind
{
    /// <summary>A donut slice.</summary>
    Wedge = 0,
    /// <summary>A whole ring (a donut with one slice, or none).</summary>
    Ring = 1,
    /// <summary>A disc: the hub and the progress plate. <see cref="GlassPane.Bulge"/> lets it lean out like a drop.</summary>
    Disc = 2,
    /// <summary>A rounded rectangle.</summary>
    Card = 3,
}

internal readonly record struct GlassPane
{
    public GlassKind Kind { get; init; }
    public Point Center { get; init; }
    public double InnerRadius { get; init; }
    public double OuterRadius { get; init; }
    public double Mid { get; init; }
    public double Span { get; init; }
    public double HalfGap { get; init; }
    public double Corner { get; init; }
    public Vector HalfSize { get; init; }

    /// <summary>Where a disc's second drop sits, from its centre; none at (0, 0).</summary>
    public Vector Bulge { get; init; }

    /// <summary>From the pane's own coordinates to pixels of the backdrop.</summary>
    public Matrix ToPicture { get; init; }

    public Color Accent { get; init; }

    /// <summary>How far the glass has taken on <see cref="Accent"/> (0 to 1).</summary>
    public double AccentAmount { get; init; }

    /// <summary>The light under the pointer.</summary>
    public Point Glow { get; init; }
    public double GlowAmount { get; init; }

    /// <summary>One device pixel in the pane's coordinates.</summary>
    public double PixelSize { get; init; }

    public Rect Bounds => Kind == GlassKind.Card
        ? new Rect(Center.X - HalfSize.X, Center.Y - HalfSize.Y, HalfSize.X * 2, HalfSize.Y * 2)
        : new Rect(Center.X - OuterRadius, Center.Y - OuterRadius, OuterRadius * 2, OuterRadius * 2)
            .Inflate(Kind == GlassKind.Disc ? OuterRadius * 0.5 : 1);
}

/// <param name="Bevel">How wide the rounded edge is.</param>
/// <param name="Refraction">How far the very edge moves what is behind it.</param>
/// <param name="Dispersion">How much further blue moves than red.</param>
/// <param name="Tint">Red, green, blue (0 to 1) and how much of it is mixed in.</param>
/// <param name="Darkest">What black behind the glass becomes: raised on light glass, under dark text.</param>
/// <param name="Brightest">What white behind the glass comes close to: lowered on dark glass, under light text.</param>
/// <param name="Shine">How bright the light on the edge is.</param>
/// <param name="EdgeShade">How dark the edge is where no light falls: light glass on white needs it to be seen.</param>
internal sealed record GlassMaterial(float Bevel, float Refraction, float Dispersion, float[] Tint, float Darkest, float Brightest,
    float Shine, float EdgeShade)
{
    /// <summary>
    /// <paramref name="frost"/> is the donut's opacity setting: at its least the glass is nearly clear, at its most well
    /// tinted. The range of brightness stays, so labels read at any setting.
    /// </summary>
    public static GlassMaterial For(bool dark, double frost)
    {
        var f = (float)Math.Clamp(frost, 0, 1);
        return dark
            ? new GlassMaterial(20, 34, 0.10f, [0.075f, 0.080f, 0.110f, 0.04f + 0.24f * f], 0, 0.42f, 0.80f, 0)
            : new GlassMaterial(20, 34, 0.10f, [0.985f, 0.990f, 1.000f, 0.04f + 0.26f * f], 0.62f, 1, 0.90f, 0.22f);
    }
}

/// <summary>Draws one pane. <paramref name="outline"/> (null for a disc, whose edge the shader draws) is not kept.</summary>
internal sealed class GlassDrawing : ICustomDrawOperation
{
    private readonly GlassPane _pane;
    private readonly GlassMaterial _material;
    private readonly GlassBackdrop? _backdrop;
    private readonly SKPath? _outline;
    private readonly float _opacity;
    private int _disposed;

    public GlassDrawing(in GlassPane pane, GlassMaterial material, GlassBackdrop? backdrop, SKPath? outline, double opacity)
    {
        _pane = pane;
        _material = material;
        _backdrop = backdrop is not null && backdrop.Hold() ? backdrop : null;
        _outline = outline;
        _opacity = (float)opacity;
        Bounds = pane.Bounds;
    }

    public Rect Bounds { get; }
    public bool HitTest(Point p) => _outline?.Contains((float)p.X, (float)p.Y)
        ?? (p - _pane.Center) is var from && from.X * from.X + from.Y * from.Y <= _pane.OuterRadius * _pane.OuterRadius;
    public bool Equals(ICustomDrawOperation? other) => ReferenceEquals(this, other);

    public void Render(ImmediateDrawingContext context)
    {
        if (context.TryGetFeature(typeof(ISkiaSharpApiLeaseFeature)) is not ISkiaSharpApiLeaseFeature feature)
            return;
        using var lease = feature.Lease();
        using var shader = GlassShader.Create(_pane, _material, _backdrop, _opacity * (float)lease.CurrentOpacity);
        if (shader is null)
            return;
        using var paint = new SKPaint { Shader = shader, IsAntialias = true };
        if (_outline is not null)
        {
            lease.SkCanvas.DrawPath(_outline, paint);
        }
        else
        {
            var b = Bounds;
            lease.SkCanvas.DrawRect(new SKRect((float)b.Left, (float)b.Top, (float)b.Right, (float)b.Bottom), paint);
        }
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 0)
            _backdrop?.Release();
    }
}
