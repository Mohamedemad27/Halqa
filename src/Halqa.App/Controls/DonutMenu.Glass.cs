// The donut made of Liquid Glass (Settings → Theme → Liquid Glass): the slices, the hub, a group's ring and the plate of
// the progress ring are panes that bend and blur what is behind them (Controls/Glass) instead of flat fills. Everything
// else (labels, hit testing, springs, flipping) is the same donut.
//
// Two things only glass does: the hub leans towards the slice in the pointer's way like a drop about to join it, and a
// soft light follows the pointer.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Halqa.App.Controls.Glass;
using Halqa.App.Services;
using SkiaSharp;

namespace Halqa.App.Controls;

public sealed partial class DonutMenu
{
    public static readonly StyledProperty<bool> GlassProperty =
        AvaloniaProperty.Register<DonutMenu, bool>(nameof(Glass));

    public static readonly StyledProperty<GlassBackdrop?> BackdropProperty =
        AvaloniaProperty.Register<DonutMenu, GlassBackdrop?>(nameof(Backdrop));

    /// <summary>Draws the donut in Liquid Glass (Styles/Glass.axaml sets it with the theme style).</summary>
    public bool Glass { get => GetValue(GlassProperty); set => SetValue(GlassProperty, value); }

    /// <summary>What is behind the donut, for the glass to bend. Null: the glass is only tinted. Its owner disposes it.</summary>
    public GlassBackdrop? Backdrop { get => GetValue(BackdropProperty); set => SetValue(BackdropProperty, value); }

    /// <summary>A stand-in backdrop (<see cref="GlassBackdrop.Origin"/> null): where the donut lies on it.</summary>
    public Vector BackdropOffset { get; set; }

    private const double HubLean = 0.46;
    private const double GlowStrength = 0.13;

    private bool DrawsGlass => Glass && GlassShader.IsAvailable;

    private readonly Dictionary<(Point C, double R1, double R2, double Mid, double Span, double Corner), SKPath> _glassOutlines = new();

    /// <summary>
    /// The body of a slice: glass, or the plain fill with its outline and the accent over it.
    /// <paramref name="transform"/> is the one already pushed on <paramref name="context"/>.
    /// </summary>
    private void DrawSliceBody(DrawingContext context, Point center, double r1, double r2, double mid, double span, Matrix transform,
        bool enabled, double emphasis, double accentOpacity = 0.82)
    {
        emphasis = enabled ? Math.Clamp(emphasis, 0, 1) : 0;
        if (DrawsGlass)
        {
            var whole = span >= 2 * Math.PI - 0.001;
            var outline = GlassOutline(center, r1, r2, mid, span);
            context.Custom(new GlassDrawing(Pane(transform) with
            {
                Kind = whole ? GlassKind.Ring : GlassKind.Wedge,
                Center = center,
                InnerRadius = r1,
                OuterRadius = r2,
                Mid = mid,
                Span = span,
                HalfGap = GapPixels / 2,
                Corner = SliceCornerRadius,
                Accent = GlassAccent(),
                AccentAmount = emphasis * Math.Min(accentOpacity * 1.13, 1),
            }, Material(enabled ? SliceOpacity : SliceOpacity * 0.55), Backdrop, outline, 1));
            return;
        }
        var wedge = CreateWedge(center, r1, r2, mid, span);
        context.DrawGeometry(WithOpacity(SliceBrush, SliceOpacity * (enabled ? 1 : 0.55)), BorderPen(), wedge);
        // The accent fades in and out with the highlight (no floor: a floor made it vanish with a jump).
        if (emphasis > 0.01)
            context.DrawGeometry(WithOpacity(AccentBrush, accentOpacity * emphasis), null, wedge);
    }

    /// <summary>The hub or the progress plate. <paramref name="lean"/>: how it reaches out (glass only).</summary>
    private void DrawDisc(DrawingContext context, Point center, double radius, Matrix transform, Vector lean = default, double cancel = 0)
    {
        if (!DrawsGlass)
        {
            context.DrawEllipse(CenterBrush, BorderPen(), center, radius, radius);
            return;
        }
        context.Custom(new GlassDrawing(Pane(transform) with
        {
            Kind = GlassKind.Disc,
            Center = center,
            OuterRadius = radius,
            Bulge = lean * radius * HubLean,
            Accent = (DangerBrush as ISolidColorBrush)?.Color ?? Colors.IndianRed,
            AccentAmount = cancel * CancelTint,
        }, Material(1), Backdrop, null, 1));
    }

    /// <summary>Where the lit slices are, as one direction: length 1 towards a slice that is fully lit.</summary>
    private Vector HubLeanVector()
    {
        if (!DrawsGlass || !Motion.Enabled || IsFlipping || IsEditMode)
            return default;
        double x = 0, y = 0;
        for (var i = 0; i < _hover.Length && i < Count; i++)
        {
            var lit = Math.Clamp(_hover[i].Value, 0, 1.15);
            var towards = DonutGeometry.PointAt(new Point(0, 0), lit, DonutGeometry.MidAngle(i, Count));
            (x, y) = (x + towards.X, y + towards.Y);
        }
        return new Vector(x, y);
    }

    private GlassPane Pane(Matrix transform)
    {
        var lit = 0.0;
        for (var i = 0; i < _hover.Length; i++)
            lit = Math.Max(lit, _hover[i].Value);
        var scaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
        return new GlassPane
        {
            ToPicture = ToPicture(transform),
            PixelSize = 1 / scaling,
            Glow = (_externalHighlight >= 0 || _externalCenterHot ? _lastExternalAt : _lastPointer) ?? default,
            GlowAmount = _progressMode ? 0 : GlowStrength * Math.Clamp(lit, 0, 1),
        };
    }

    /// <summary>From the coordinates under <paramref name="transform"/> to the backdrop's pixels.</summary>
    private Matrix ToPicture(Matrix transform)
    {
        if (Backdrop?.Origin is not { } origin)
            return transform * Matrix.CreateTranslation(BackdropOffset);
        if (TopLevel.GetTopLevel(this) is not Window window || this.TransformToVisual(window) is not { } toWindow)
            return transform;
        var scaling = window.RenderScaling;
        return transform * toWindow * Matrix.CreateScale(scaling, scaling) *
               Matrix.CreateTranslation(window.Position.X - origin.X, window.Position.Y - origin.Y);
    }

    private GlassMaterial Material(double frost) => GlassMaterial.For(ActualThemeVariant != ThemeVariant.Light, frost);

    /// <summary>The accent, darkened until the white label on a lit slice reads, with room for the light on top of it.</summary>
    private Color GlassAccent()
    {
        var accent = (AccentBrush as ISolidColorBrush)?.Color ?? Colors.MediumPurple;
        if (_glassAccent is { } known && known.From == accent)
            return known.To;
        // Darkened by lightness and made richer for it: mixed with black, a colour turns to mud behind glass.
        var hsl = accent.ToHsl();
        var saturation = hsl.S < 0.08 ? hsl.S : Math.Min(1, hsl.S * 1.35);
        var dark = accent;
        for (var lightness = hsl.L; lightness > 0.1; lightness -= 0.01)
        {
            dark = new HslColor(1, hsl.H, saturation, lightness).ToRgb();
            if (SoftPalette.ContrastRatio(dark, Colors.White) >= AccentContrast)
                break;
        }
        _glassAccent = (accent, dark);
        return dark;
    }

    private const double AccentContrast = 6.2;
    private (Color From, Color To)? _glassAccent;

    /// <summary>Glass shows the pointer's light: it moves without the lit slice changing.</summary>
    private void FollowPointerLight()
    {
        if (DrawsGlass && !_progressMode)
            InvalidateVisual();
    }

    private SKPath GlassOutline(Point c, double r1, double r2, double mid, double span)
    {
        var corner = SliceCornerRadius;
        var key = (c, r1, r2, mid, span, corner);
        if (_glassOutlines.TryGetValue(key, out var cached))
            return cached;
        // Not disposed: the render thread may still be drawing with one.
        if (_glassOutlines.Count >= MaxCachedWedges)
            _glassOutlines.Clear();
        return _glassOutlines[key] = BuildGlassOutline(c, r1, r2, mid, span, corner);
    }

    private static SKPath BuildGlassOutline(Point c, double r1, double r2, double mid, double span, double corner)
    {
        var path = new SKPath();
        if (span >= 2 * Math.PI - 0.001)
        {
            path.FillType = SKPathFillType.EvenOdd;
            path.AddCircle((float)c.X, (float)c.Y, (float)r2);
            path.AddCircle((float)c.X, (float)c.Y, (float)r1);
            return path;
        }
        var outline = DonutGeometry.Wedge(c, r1, r2, mid, span, GapPixels, corner);
        path.MoveTo((float)outline.Start.X, (float)outline.Start.Y);
        foreach (var step in outline.Steps)
        {
            if (step.IsArc)
                path.ArcTo((float)step.ArcRadius, (float)step.ArcRadius, 0,
                    step.IsLargeArc ? SKPathArcSize.Large : SKPathArcSize.Small,
                    step.Clockwise ? SKPathDirection.Clockwise : SKPathDirection.CounterClockwise,
                    (float)step.To.X, (float)step.To.Y);
            else
                path.LineTo((float)step.To.X, (float)step.To.Y);
        }
        path.Close();
        return path;
    }
}
