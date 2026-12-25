// The picture behind a piece of Liquid Glass: the desktop as it was the moment before the donut showed, or a painted
// stand-in on the settings pages. Kept twice: a touch softened (what the glass bends at its rim) and deeply blurred at
// a quarter of the size (what shows through its middle).
//
// The render thread draws with it while the UI thread may already have let go of it, so it counts its users.

using Avalonia;
using Halqa.Platform.Windows;
using SkiaSharp;

namespace Halqa.App.Controls.Glass;

public sealed class GlassBackdrop : IDisposable
{
    /// <summary>The deep blur is this much smaller than the picture.</summary>
    internal const int DeepShrink = 4;

    private const float SoftSigma = 1.1f;

    private readonly SKImage _soft;
    private readonly SKImage _deep;
    private int _users = 1;
    private int _disposed;

    private GlassBackdrop(SKImage soft, SKImage deep, PixelPoint? origin, double luminance)
    {
        _soft = soft;
        _deep = deep;
        Origin = origin;
        Luminance = luminance;
    }

    /// <summary>Where the picture's corner is on the desktop, in pixels; null for a stand-in, which starts at the donut's own corner.</summary>
    public PixelPoint? Origin { get; }

    /// <summary>How bright the picture is on average (0 to 1).</summary>
    public double Luminance { get; }

    internal SKImage Soft => _soft;
    internal SKImage Deep => _deep;

    /// <summary>Takes the desktop in that rectangle (physical pixels). Null where that isn't possible: the glass is then only tinted.</summary>
    public static GlassBackdrop? OfDesktop(PixelRect area, double scaling)
    {
        if (!OperatingSystem.IsWindows())
            return null;
        if (ScreenGrab.Take(area.X, area.Y, area.Width, area.Height) is not { } pixels)
            return null;
        // The fourth byte of screen pixels is unused (often 0): read as opaque.
        var info = new SKImageInfo(pixels.Width, pixels.Height, SKColorType.Bgra8888, SKAlphaType.Opaque);
        using var picture = SKImage.FromPixelCopy(info, pixels.Bgrx);
        return picture is null ? null : From(picture, area.Position, scaling);
    }

    /// <summary>A stand-in for the desktop, painted by <paramref name="paint"/> at that size.</summary>
    public static GlassBackdrop? Painted(int width, int height, Action<SKCanvas> paint)
    {
        using var surface = SKSurface.Create(new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Opaque));
        if (surface is null)
            return null;
        paint(surface.Canvas);
        using var picture = surface.Snapshot();
        return From(picture, null, 1);
    }

    private static GlassBackdrop? From(SKImage picture, PixelPoint? origin, double scaling)
    {
        var soft = Blurred(picture, picture.Width, picture.Height, SoftSigma * (float)scaling);
        if (soft is null)
            return null;
        var small = (Width: Math.Max(1, picture.Width / DeepShrink), Height: Math.Max(1, picture.Height / DeepShrink));
        // 8 px of blur at 100 % scaling: text behind the glass dissolves, shapes and colours stay.
        var deep = Blurred(picture, small.Width, small.Height, (float)(8 * scaling / DeepShrink));
        if (deep is null)
        {
            soft.Dispose();
            return null;
        }
        return new GlassBackdrop(soft, deep, origin, AverageLuminance(deep));
    }

    private static SKImage? Blurred(SKImage picture, int width, int height, float sigma)
    {
        using var surface = SKSurface.Create(new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Opaque));
        if (surface is null)
            return null;
        using var filter = SKImageFilter.CreateBlur(sigma, sigma, SKShaderTileMode.Clamp);
        using var paint = new SKPaint { ImageFilter = filter };
        surface.Canvas.DrawImage(picture, new SKRect(0, 0, width, height),
            new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear), paint);
        return surface.Snapshot();
    }

    private static double AverageLuminance(SKImage image)
    {
        using var pixels = image.PeekPixels();
        if (pixels is null)
            return 0.5;
        var span = pixels.GetPixelSpan<byte>();
        double sum = 0;
        var count = 0;
        for (var i = 0; i + 3 < span.Length; i += 4 * 7)
        {
            sum += 0.0722 * span[i] + 0.7152 * span[i + 1] + 0.2126 * span[i + 2];
            count++;
        }
        return count == 0 ? 0.5 : sum / count / 255;
    }

    /// <summary>One more user (a drawing on its way to the render thread). False when it is already gone.</summary>
    internal bool Hold()
    {
        while (true)
        {
            var users = Volatile.Read(ref _users);
            if (users <= 0)
                return false;
            if (Interlocked.CompareExchange(ref _users, users + 1, users) == users)
                return true;
        }
    }

    internal void Release()
    {
        if (Interlocked.Decrement(ref _users) != 0)
            return;
        _soft.Dispose();
        _deep.Dispose();
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 0)
            Release();
    }
}
