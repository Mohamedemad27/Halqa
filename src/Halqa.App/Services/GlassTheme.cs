// The colours of the Liquid Glass style: see-through surfaces over a window whose own background is blurred by Windows
// (Styles/Glass.axaml asks for it). Text is measured against the worst case, a white desktop behind dark glass and a
// black one behind light glass (GlassThemeTests).
//
// Popups (dropdowns, menus, tooltips) have no blur of their own behind them, so they get a nearly solid surface.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Halqa.App.Views;

namespace Halqa.App.Services;

internal static class GlassTheme
{
    private const string OverPictures = "glass-over-pictures";

    public static ResourceDictionary Resources(Color accent, bool isDark, bool monochrome)
    {
        var resources = new ResourceDictionary();
        if (monochrome)
            SoftPalette.ApplyMonochromeAccent(resources, isDark);
        else
            SoftPalette.ApplyAccent(resources, accent);
        // Accent-coloured text sits on a faint accent tint over the glass: light on dark glass, dark on light glass.
        if (!monochrome)
        {
            resources["AccentSoftBrush"] = new SolidColorBrush(accent, isDark ? 0.30 : 0.20);
            resources["AccentFaintBrush"] = new SolidColorBrush(accent, isDark ? 0.16 : 0.10);
            resources["AccentStrongBrush"] = new SolidColorBrush(SoftPalette.Shade(accent, isDark ? 0.62 : -0.45));
        }

        void Set(string key, string color) => resources[key] = new SolidColorBrush(Color.Parse(color));

        if (isDark)
        {
            Set("PageBrush", PageDark);
            Set("SurfaceBrush", "#12FFFFFF");
            Set("SurfaceAltBrush", "#1FFFFFFF");
            Set("SubtleBorderBrush", "#24FFFFFF");
            Set("TextPrimaryBrush", "#F6F7FB");
            Set("TextSecondaryBrush", "#CDD1DD");
            Set("DangerBrush", "#FFB0B0");
            Set("SuccessBrush", "#5FE0B5");
            Set("WarningBrush", "#FFB84D");
            Set("GlassPopupBrush", PopupDark);
            Set("GlassPageSolidBrush", "#15161C");
            Set("ButtonBackground", "#1CFFFFFF");
            Set("ButtonBackgroundPointerOver", "#30FFFFFF");
            Set("ButtonBackgroundPressed", "#16FFFFFF");
            Set("ButtonBackgroundDisabled", "#0AFFFFFF");
            Set("GlassFieldBrush", "#33000000");
            Set("GlassFieldHoverBrush", "#40000000");
            resources["CardShadow"] = BoxShadows.Parse("inset 0 1 0 0 #1AFFFFFF, 0 10 30 0 #2E000000");
            resources["GlassRimBrush"] = Rim("#66FFFFFF", "#1AFFFFFF", "#12FFFFFF", "#3DFFFFFF");
            resources["GlassSheenBrush"] = Sheen("#1FFFFFFF", "#0DFFFFFF", "#14FFFFFF");
            resources["GlassSidebarBrush"] = Sheen("#24FFFFFF", "#12FFFFFF", "#17FFFFFF");
        }
        else
        {
            Set("PageBrush", PageLight);
            Set("SurfaceBrush", "#8CFFFFFF");
            Set("SurfaceAltBrush", "#12101830");
            Set("SubtleBorderBrush", "#1F101830");
            Set("TextPrimaryBrush", "#14151A");
            Set("TextSecondaryBrush", "#424652");
            Set("DangerBrush", "#A01B14");
            Set("SuccessBrush", "#085A41");
            Set("WarningBrush", "#6E3F04");
            Set("GlassPopupBrush", PopupLight);
            Set("GlassPageSolidBrush", "#ECEEF5");
            Set("ButtonBackground", "#A6FFFFFF");
            Set("ButtonBackgroundPointerOver", "#D9FFFFFF");
            Set("ButtonBackgroundPressed", "#80FFFFFF");
            Set("ButtonBackgroundDisabled", "#40FFFFFF");
            Set("GlassFieldBrush", "#80FFFFFF");
            Set("GlassFieldHoverBrush", "#B3FFFFFF");
            resources["CardShadow"] = BoxShadows.Parse("inset 0 1 0 0 #B3FFFFFF, 0 10 30 0 #17101830");
            resources["GlassRimBrush"] = Rim("#FFFFFFFF", "#59FFFFFF", "#24101830", "#D9FFFFFF");
            resources["GlassSheenBrush"] = Sheen("#B8FFFFFF", "#80FFFFFF", "#94FFFFFF");
            resources["GlassSidebarBrush"] = Sheen("#C7FFFFFF", "#85FFFFFF", "#9EFFFFFF");
        }
        resources["ButtonBorderBrush"] = resources["GlassRimBrush"];
        resources["ButtonBorderBrushPointerOver"] = resources["GlassRimBrush"];
        resources["ButtonBorderBrushPressed"] = resources["GlassRimBrush"];

        // Fluent's own controls.
        resources["TitleBarBackgroundBrush"] = new SolidColorBrush(Colors.Transparent);
        foreach (var key in new[] { "ComboBoxDropDownBackground", "MenuFlyoutPresenterBackground", "ToolTipBackground", "FlyoutPresenterBackground" })
            resources[key] = resources["GlassPopupBrush"];
        foreach (var key in new[] { "ComboBoxDropDownBorderBrush", "MenuFlyoutPresenterBorderBrush", "ToolTipBorderBrush", "FlyoutBorderThemeBrush" })
            resources[key] = resources["GlassRimBrush"];
        foreach (var key in new[] { "TextControlBackground", "ComboBoxBackground" })
            resources[key] = resources["GlassFieldBrush"];
        foreach (var key in new[]
                 {
                     "TextControlBackgroundPointerOver", "TextControlBackgroundFocused",
                     "ComboBoxBackgroundPointerOver", "ComboBoxBackgroundPressed",
                 })
            resources[key] = resources["GlassFieldHoverBrush"];
        foreach (var key in new[]
                 {
                     "TextControlBorderBrush", "TextControlBorderBrushPointerOver",
                     "ComboBoxBorderBrush", "ComboBoxBorderBrushPointerOver", "ComboBoxBorderBrushPressed",
                 })
            resources[key] = resources["SubtleBorderBrush"];
        resources["TextControlBorderBrushFocused"] = resources["AccentBrush"];
        return resources;
    }

    // How much of the page's colour covers the blurred desktop: enough for text to read on any wallpaper.
    internal const string PageDark = "#CE0C0D13", PageLight = "#D4EEF0F8";
    internal const string PopupDark = "#F51E2028", PopupLight = "#F7F8F9FD";

    private static LinearGradientBrush Rim(string top, string upper, string lower, string bottom) => new()
    {
        // Lit from the top left, with a fainter glint where the light leaves the glass.
        StartPoint = new RelativePoint(0.1, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(0.9, 1, RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(Color.Parse(top), 0),
            new GradientStop(Color.Parse(upper), 0.35),
            new GradientStop(Color.Parse(lower), 0.7),
            new GradientStop(Color.Parse(bottom), 1),
        },
    };

    private static LinearGradientBrush Sheen(string top, string middle, string bottom) => new()
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(0.35, 1, RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(Color.Parse(top), 0),
            new GradientStop(Color.Parse(middle), 0.45),
            new GradientStop(Color.Parse(bottom), 1),
        },
    };

    /// <summary>
    /// Windows that put buttons and labels on top of a picture (crop, clean, draw on, develop …), and the cards without a
    /// window around them, keep a nearly solid surface under them: nothing blurs what is behind those.
    /// </summary>
    public static void Prepare(Window window, bool glass)
    {
        var bare = window.WindowDecorations != WindowDecorations.Full || window.TransparencyLevelHint.Contains(WindowTransparencyLevel.Transparent);
        window.Classes.Set("glass-frame", glass && !bare && window is not MainWindow);
        var solid = glass && (IsOverPictures(window) || window.TransparencyLevelHint.Contains(WindowTransparencyLevel.Transparent));
        if (solid == window.Classes.Contains(OverPictures))
            return;
        window.Classes.Set(OverPictures, solid);
        if (solid)
        {
            window.Resources.ThemeDictionaries[Avalonia.Styling.ThemeVariant.Dark] = Solid("#F0101117", "#EB242731", "#F0333743");
            window.Resources.ThemeDictionaries[Avalonia.Styling.ThemeVariant.Light] = Solid("#F2ECEEF6", "#EDFCFDFF", "#F0E0E3EE");
        }
        else
        {
            window.Resources.ThemeDictionaries.Remove(Avalonia.Styling.ThemeVariant.Dark);
            window.Resources.ThemeDictionaries.Remove(Avalonia.Styling.ThemeVariant.Light);
        }
    }

    private static bool IsOverPictures(Window window) => window is CropOverlayWindow or HideWindow or AnnotateWindow or BackgroundWindow
        or ClipWindow or RawDevelopWindow or MetadataWindow or ImageEditWindow or PdfSignWindow;

    private static ResourceDictionary Solid(string page, string surface, string surfaceAlt) => new()
    {
        ["PageBrush"] = new SolidColorBrush(Color.Parse(page)),
        ["SurfaceBrush"] = new SolidColorBrush(Color.Parse(surface)),
        ["SurfaceAltBrush"] = new SolidColorBrush(Color.Parse(surfaceAlt)),
        ["GlassSheenBrush"] = new SolidColorBrush(Color.Parse(surface)),
    };
}
