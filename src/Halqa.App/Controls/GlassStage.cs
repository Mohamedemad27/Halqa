// Stands in for the desktop behind the donut on the Theme page while the style is Liquid Glass: a painted wallpaper in the
// accent's colours, with a few sharp shapes on it, so the glass has something to bend. The donut inside gets the same
// picture as its backdrop.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using Halqa.App.Controls.Glass;
using Halqa.App.Services;
using SkiaSharp;

namespace Halqa.App.Controls;

public sealed class GlassStage : Decorator
{
    public static readonly StyledProperty<Color> AccentProperty =
        AvaloniaProperty.Register<GlassStage, Color>(nameof(Accent), Colors.MediumPurple);

    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<GlassStage, bool>(nameof(IsActive));

    static GlassStage() => AffectsArrange<GlassStage>(AccentProperty, IsActiveProperty);

    public Color Accent { get => GetValue(AccentProperty); set => SetValue(AccentProperty, value); }

    /// <summary>Off, nothing is painted and the donut has no backdrop.</summary>
    public bool IsActive { get => GetValue(IsActiveProperty); set => SetValue(IsActiveProperty, value); }

    private GlassBackdrop? _picture;
    private (Size Size, Color Accent) _painted;

    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);
        Paint(size);
        return size;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        Replace(null);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        InvalidateArrange();
    }

    private void Paint(Size size)
    {
        if (!IsActive || size.Width < 1 || size.Height < 1)
        {
            Replace(null);
            return;
        }
        if (_picture is null || _painted != (size, Accent))
        {
            Replace(GlassBackdrop.Painted((int)Math.Ceiling(size.Width), (int)Math.Ceiling(size.Height),
                canvas => Wallpaper(canvas, (float)size.Width, (float)size.Height, Accent)));
            _painted = (size, Accent);
        }
        if (Child is DonutMenu donut)
        {
            donut.BackdropOffset = donut.Bounds.Position - default(Point);
            donut.InvalidateVisual();
        }
    }

    private void Replace(GlassBackdrop? picture)
    {
        var before = _picture;
        _picture = picture;
        if (Child is DonutMenu donut)
            donut.Backdrop = picture;
        before?.Dispose();
        InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (_picture is { } picture)
            context.Custom(new PictureDrawing(new Rect(Bounds.Size), picture));
    }

    /// <summary>A wallpaper: the accent, its neighbours as large soft lights, and thin bright arcs.</summary>
    private static void Wallpaper(SKCanvas canvas, float w, float h, Color accent)
    {
        static SKColor Of(Color c, byte a = 255) => new(c.R, c.G, c.B, a);
        canvas.Clear(Of(SoftPalette.Shade(accent, -0.55)));
        void Light(float x, float y, float r, SKColor color)
        {
            using var paint = new SKPaint
            {
                Shader = SKShader.CreateRadialGradient(new SKPoint(x * w, y * h), r * w, [color, color.WithAlpha(0)], SKShaderTileMode.Clamp),
            };
            canvas.DrawRect(0, 0, w, h, paint);
        }
        Light(0.12f, 0.15f, 0.75f, Of(SoftPalette.Shade(accent, 0.25)));
        Light(0.95f, 0.30f, 0.60f, new SKColor(0x1D, 0xC9, 0x9A));
        Light(0.85f, 0.95f, 0.65f, new SKColor(0xFF, 0x6B, 0x8B));
        Light(0.10f, 0.95f, 0.50f, new SKColor(0xFF, 0xB3, 0x4A));
        using var line = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 3, Color = SKColors.White.WithAlpha(150) };
        for (var i = 0; i < 9; i++)
            canvas.DrawCircle(w * 1.05f, h * -0.05f, w * (0.18f + i * 0.14f), line);
    }

    private sealed class PictureDrawing : ICustomDrawOperation
    {
        private readonly GlassBackdrop? _picture;
        private int _disposed;

        public PictureDrawing(Rect bounds, GlassBackdrop picture)
        {
            Bounds = bounds;
            _picture = picture.Hold() ? picture : null;
        }

        public Rect Bounds { get; }
        public bool HitTest(Point p) => false;
        public bool Equals(ICustomDrawOperation? other) => ReferenceEquals(this, other);

        public void Render(ImmediateDrawingContext context)
        {
            if (_picture is null || context.TryGetFeature(typeof(ISkiaSharpApiLeaseFeature)) is not ISkiaSharpApiLeaseFeature feature)
                return;
            using var lease = feature.Lease();
            lease.SkCanvas.DrawImage(_picture.Soft, 0, 0, new SKSamplingOptions(SKFilterMode.Linear));
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0)
                _picture?.Release();
        }
    }
}
