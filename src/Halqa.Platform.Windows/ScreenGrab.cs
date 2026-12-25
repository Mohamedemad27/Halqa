// Copies a rectangle of the desktop into memory: what the Liquid Glass donut bends and blurs. Windows only gives a
// window a blurred backdrop for its whole rectangle, never for a ring with gaps, and never a refracted one, so the glass
// is drawn from a picture taken the moment before the donut shows. The picture stays in memory, is never written
// anywhere, and goes when the donut closes.

using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Halqa.Platform.Windows;

/// <summary>Pixels of the desktop, 32 bits each (blue, green, red, unused), top row first.</summary>
public sealed record ScreenPixels(int X, int Y, int Width, int Height, byte[] Bgrx);

public static partial class ScreenGrab
{
    // Without CAPTUREBLT: layered windows are left out, and with them the picture Explorer drags along under the cursor.
    private const uint SRCCOPY = 0x00CC0020;
    private const int MaxSide = 4096;

    /// <summary>The desktop in that rectangle (physical pixels), or null when Windows doesn't give it.</summary>
    [SupportedOSPlatform("windows")]
    public static unsafe ScreenPixels? Take(int x, int y, int width, int height)
    {
        if (width <= 0 || height <= 0 || width > MaxSide || height > MaxSide)
            return null;
        var screen = GetDC(0);
        if (screen == 0)
            return null;
        nint memory = 0, bitmap = 0, before = 0;
        try
        {
            memory = CreateCompatibleDC(screen);
            if (memory == 0)
                return null;
            var info = new BitmapInfoHeader
            {
                Size = (uint)sizeof(BitmapInfoHeader),
                Width = width,
                Height = -height, // top row first
                Planes = 1,
                BitCount = 32,
            };
            void* bits;
            bitmap = CreateDIBSection(screen, &info, 0, &bits, 0, 0);
            if (bitmap == 0 || bits is null)
                return null;
            before = SelectObject(memory, bitmap);
            if (!BitBlt(memory, 0, 0, width, height, screen, x, y, SRCCOPY))
                return null;
            GdiFlush();
            var pixels = new byte[width * height * 4];
            new ReadOnlySpan<byte>(bits, pixels.Length).CopyTo(pixels);
            return new ScreenPixels(x, y, width, height, pixels);
        }
        finally
        {
            if (before != 0)
                SelectObject(memory, before);
            if (bitmap != 0)
                DeleteObject(bitmap);
            if (memory != 0)
                DeleteDC(memory);
            _ = ReleaseDC(0, screen);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BitmapInfoHeader
    {
        public uint Size;
        public int Width;
        public int Height;
        public ushort Planes;
        public ushort BitCount;
        public uint Compression;
        public uint SizeImage;
        public int XPelsPerMeter;
        public int YPelsPerMeter;
        public uint ClrUsed;
        public uint ClrImportant;
    }

    [LibraryImport("user32.dll")]
    private static partial nint GetDC(nint hwnd);

    [LibraryImport("user32.dll")]
    private static partial int ReleaseDC(nint hwnd, nint dc);

    [LibraryImport("gdi32.dll")]
    private static partial nint CreateCompatibleDC(nint dc);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DeleteDC(nint dc);

    [LibraryImport("gdi32.dll")]
    private static unsafe partial nint CreateDIBSection(nint dc, BitmapInfoHeader* info, uint usage, void** bits, nint section, uint offset);

    [LibraryImport("gdi32.dll")]
    private static partial nint SelectObject(nint dc, nint handle);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DeleteObject(nint handle);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GdiFlush();

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool BitBlt(nint target, int x, int y, int width, int height, nint source, int sourceX, int sourceY, uint operation);
}
