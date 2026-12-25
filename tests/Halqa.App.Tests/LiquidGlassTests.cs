// The Liquid Glass style: the shader compiles, the donut and the pages render in it (pictures in bin/.../screenshots),
// and text keeps its contrast whatever is behind the glass.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using Halqa.App.Controls;
using Halqa.App.Controls.Glass;
using Halqa.App.Services;
using Halqa.App.ViewModels;
using Halqa.App.Views;
using Halqa.Core.Localization;
using Halqa.Core.Settings;
using SkiaSharp;

namespace Halqa.App.Tests;

public class LiquidGlassTests
{
    private const int Side = 420;

    [Fact]
    public void Shader_compiles() => Assert.True(GlassShader.IsAvailable, GlassShader.Errors);

    [Fact]
    public void Glass_is_the_default_style() => Assert.Equal(ThemeStyle.LiquidGlass, new ThemeSettings().Style);

    [AvaloniaTheory]
    [InlineData("dark", "wallpaper")]
    [InlineData("light", "wallpaper")]
    [InlineData("dark", "text")]
    [InlineData("light", "text")]
    [InlineData("dark", "white")]
    [InlineData("light", "black")]
    public void Donut_renders(string variant, string behind)
    {
        using var picture = Render(variant == "dark", behind, donut =>
        {
            donut.SetExternalHit(new DonutHit(DonutHitKind.Segment, 3), new Point(Side / 2.0 + 40, Side / 2.0 + 90));
            donut.FinishAnimations();
        }, $"glass-{variant}-{behind}.png");
        Assert.NotNull(picture);
    }

    /// <summary>
    /// Between a slice's label and its rim, on the brightest and darkest desktop: the text colour reads (WCAG AA) on what
    /// the glass makes of it.
    /// </summary>
    [AvaloniaTheory]
    [InlineData("dark", "white", 1)]
    [InlineData("dark", "white", 0.1)]
    [InlineData("dark", "black", 1)]
    [InlineData("light", "black", 1)]
    [InlineData("light", "black", 0.1)]
    [InlineData("light", "white", 1)]
    public void Labels_read_on_any_desktop(string variant, string behind, double opacity)
    {
        using var picture = Render(variant == "dark", behind, donut =>
        {
            donut.SliceOpacity = opacity;
            donut.FinishAnimations();
        }, null);
        var text = Color.Parse(variant == "dark" ? "#F6F7FB" : "#14151A");
        // The first slice, straight up, above and below its label.
        foreach (var distance in new[] { 92, 128 })
        {
            var at = picture.GetPixel(Side / 2, Side / 2 - distance);
            var ratio = SoftPalette.ContrastRatio(text, Color.FromRgb(at.Red, at.Green, at.Blue));
            Assert.True(ratio >= 4.5, $"{variant} glass on {behind}: {at} at {distance} px gives {ratio:0.0}:1");
        }
    }

    [AvaloniaTheory]
    [InlineData("dark", "white")]
    [InlineData("dark", "black")]
    [InlineData("light", "white")]
    [InlineData("light", "black")]
    public void The_lit_slices_white_label_reads(string variant, string behind)
    {
        using var picture = Render(variant == "dark", behind, donut =>
        {
            donut.SetExternalHit(new DonutHit(DonutHitKind.Segment, 0), new Point(Side / 2.0, Side / 2.0 - 108));
            donut.FinishAnimations();
        }, null);
        foreach (var distance in new[] { 98, 134 })
        {
            var at = picture.GetPixel(Side / 2, Side / 2 - distance);
            var ratio = SoftPalette.ContrastRatio(Colors.White, Color.FromRgb(at.Red, at.Green, at.Blue));
            Assert.True(ratio >= 4.5, $"lit {variant} glass on {behind}: {at} at {distance} px gives {ratio:0.0}:1");
        }
    }

    [AvaloniaFact]
    public void Hub_leans_towards_the_lit_slice()
    {
        static SKColor Hub(bool lit)
        {
            using var picture = Render(true, "white", donut =>
            {
                if (lit)
                    donut.SetExternalHit(new DonutHit(DonutHitKind.Segment, 2), new Point(Side - 60, Side / 2.0));
                donut.FinishAnimations();
            }, null);
            // Just outside the resting hub, towards slice 2 (due right): the gap to the slices.
            return picture.GetPixel(Side / 2 + 61, Side / 2 + 1);
        }
        Assert.NotEqual(Hub(false), Hub(true));
    }

    [AvaloniaTheory]
    [InlineData("home", "dark")]
    [InlineData("theme", "dark")]
    [InlineData("toolbar", "dark")]
    [InlineData("general", "dark")]
    [InlineData("home", "light")]
    [InlineData("theme", "light")]
    public void Pages_render(string page, string variant)
    {
        TestServices.EnsureInitialized();
        var settings = new ThemeSettings { Mode = variant == "dark" ? ThemeMode.Dark : ThemeMode.Light, Style = ThemeStyle.LiquidGlass };
        AppHost.Get<ThemeService>().Apply(settings, "en");
        try
        {
            using var vm = new MainWindowViewModel(AppHost.Services, AppHost.Get<ILocalizer>(), AppHost.Get<UpdateService>(), AppHost.Get<UserDataStore>());
            vm.Navigate(page);
            var window = new MainWindow { DataContext = vm, Width = 1080, Height = 820 };
            AppHost.Get<ThemeService>().ApplyWindowClass(window);
            window.Show();
            Pump();
            window.CaptureRenderedFrame()!.Save(Path.Combine(TestServices.ScreenshotDirectory, $"glass-page-{page}-{variant}.png"));
            Assert.Contains("liquid-glass", window.Classes);
            window.Close();
        }
        finally
        {
            AppHost.Get<ThemeService>().Apply(new ThemeSettings(), "en");
        }
    }

    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void Text_reads_on_the_page_and_its_cards(bool dark)
    {
        var resources = GlassTheme.Resources(Color.Parse(SoftPalette.DefaultAccent), dark, monochrome: false);
        Color Of(string key) => ((ISolidColorBrush)resources[key]!).Color;
        static Color Over(Color top, Color below)
        {
            var a = top.A / 255.0;
            byte Mix(byte t, byte b) => (byte)Math.Round(t * a + b * (1 - a));
            return Color.FromRgb(Mix(top.R, below.R), Mix(top.G, below.G), Mix(top.B, below.B));
        }
        // The worst wallpaper: white behind dark glass, black behind light glass.
        var page = Over(Of("PageBrush"), dark ? Colors.White : Colors.Black);
        var card = Over(Of("SurfaceBrush"), page);
        var popup = Over(Of("GlassPopupBrush"), dark ? Colors.White : Colors.Black);
        foreach (var (name, ground) in new[] { ("page", page), ("card", card), ("popup", popup) })
            foreach (var key in new[] { "TextPrimaryBrush", "TextSecondaryBrush", "DangerBrush", "WarningBrush", "SuccessBrush" })
                Assert.True(SoftPalette.ContrastRatio(Of(key), ground) >= 4.5,
                    $"{key} on the {name} ({ground}): {SoftPalette.ContrastRatio(Of(key), ground):0.00}:1");
    }

    private static SKBitmap Render(bool dark, string behind, Action<DonutMenu> pose, string? save)
    {
        TestServices.EnsureInitialized();
        AppHost.Get<ThemeService>().Apply(new ThemeSettings { Mode = dark ? ThemeMode.Dark : ThemeMode.Light, Style = ThemeStyle.LiquidGlass }, "en");
        using var backdrop = GlassBackdrop.Painted(Side, Side, canvas => Desktop(canvas, behind))!;
        var donut = new DonutMenu
        {
            Items =
            [
                new DonutItem { Id = "a", Label = "PNG" }, new DonutItem { Id = "b", Label = "JPG" },
                new DonutItem { Id = "c", Label = "WEBP" }, new DonutItem { Id = "d", Label = "GIF" },
                new DonutItem { Id = "e", Label = "PDF" }, new DonutItem { Id = "f", Label = "Merge PDF", Caption = "PDF" },
                new DonutItem { Id = "g", Label = "Trace", Caption = "SVG" },
            ],
            CenterTitle = "1 × JPG",
            CenterSubtitle = "Drop → GIF",
            OuterRadius = 150,
            Backdrop = backdrop,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
        };
        var window = new Window
        {
            Width = Side, Height = Side, WindowDecorations = WindowDecorations.None,
            Background = new ImageBrush(Picture(behind)) { Stretch = Stretch.Fill },
            TransparencyLevelHint = [WindowTransparencyLevel.None],
            Content = donut,
        };
        AppHost.Get<ThemeService>().ApplyWindowClass(window);
        window.Show();
        if (save is not null)
            window.SetRenderScaling(2);
        Pump();
        donut.BackdropOffset = donut.Bounds.Position - default(Point);
        pose(donut);
        Pump();
        using var frame = window.CaptureRenderedFrame()!;
        using var stream = new MemoryStream();
        frame.Save(stream);
        if (save is not null)
            File.WriteAllBytes(Path.Combine(TestServices.ScreenshotDirectory, save), stream.ToArray());
        window.Close();
        donut.Backdrop = null;
        AppHost.Get<ThemeService>().Apply(new ThemeSettings(), "en");
        return SKBitmap.Decode(stream.ToArray());
    }

    private static Bitmap Picture(string behind)
    {
        using var surface = SKSurface.Create(new SKImageInfo(Side, Side));
        Desktop(surface.Canvas, behind);
        using var image = surface.Snapshot();
        using var data = image.Encode();
        return new Bitmap(new MemoryStream(data.ToArray()));
    }

    private static void Desktop(SKCanvas canvas, string kind)
    {
        canvas.Clear(kind switch { "black" => SKColors.Black, "wallpaper" => new SKColor(0x3A, 0x0B, 0x12), _ => SKColors.White });
        using var paint = new SKPaint { IsAntialias = true };
        if (kind == "wallpaper")
        {
            foreach (var (x, y, r, color) in new[]
                     {
                         (80f, 90f, 190f, 0xFFD0203A), (350f, 120f, 170f, 0xFF2B6BFF), (300f, 360f, 190f, 0xFFFF9A3D), (70f, 350f, 150f, 0xFF16C79A),
                     })
            {
                paint.Shader = SKShader.CreateRadialGradient(new SKPoint(x, y), r, [new SKColor((uint)color), new SKColor((uint)color).WithAlpha(0)], SKShaderTileMode.Clamp);
                canvas.DrawRect(0, 0, Side, Side, paint);
            }
            paint.Shader = null;
            paint.Color = SKColors.White.WithAlpha(190);
            paint.Style = SKPaintStyle.Stroke;
            paint.StrokeWidth = 3;
            for (var i = 0; i < 12; i++)
                canvas.DrawCircle(210, 520, 60 + i * 42, paint);
        }
        else if (kind == "text")
        {
            paint.Color = new SKColor(0x20, 0x22, 0x2A);
            using var font = new SKFont(SKTypeface.Default, 13);
            for (var y = 18; y < Side; y += 19)
                canvas.DrawText("The quick brown fox jumps over the lazy dog, again and again and", 6, y, font, paint);
        }
    }

    private static void Pump()
    {
        for (var i = 0; i < 4; i++)
        {
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        }
    }
}
