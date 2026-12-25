// Makes the PNG and ICO files of the logo from its SVGs (docs/LOGO.md):
//   dotnet run build/tools/make-icons.cs
#:package Svg.Skia@5.1.1
#:package SkiaSharp@3.119.4
#:package SkiaSharp.NativeAssets.Win32@3.119.4
#:property ManagePackageVersionsCentrally=false
using SkiaSharp;
using Svg.Skia;

var icons = args.Length > 0 ? args[0] : Path.Combine("src", "Halqa.App", "Assets", "Icons");

SKBitmap Render(string svg, int size)
{
    using var source = new SKSvg();
    var picture = source.Load(Path.Combine(icons, svg)) ?? throw new InvalidDataException(svg);
    var bitmap = new SKBitmap(new SKImageInfo(size, size, SKColorType.Bgra8888, SKAlphaType.Premul));
    using var canvas = new SKCanvas(bitmap);
    canvas.Clear(SKColors.Transparent);
    canvas.Scale(size / 512f);
    canvas.DrawPicture(picture);
    return bitmap;
}

byte[] Png(SKBitmap bitmap)
{
    using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
    return data.ToArray();
}

// A frame below 256 px as a classic 32-bit bitmap (bottom row first, straight alpha) with its unused mask.
byte[] Dib(SKBitmap bitmap)
{
    var n = bitmap.Width;
    using var stream = new MemoryStream();
    using var writer = new BinaryWriter(stream);
    writer.Write(40); writer.Write(n); writer.Write(n * 2); writer.Write((short)1); writer.Write((short)32);
    writer.Write(0); writer.Write(n * n * 4); writer.Write(0); writer.Write(0); writer.Write(0); writer.Write(0);
    for (var y = n - 1; y >= 0; y--)
        for (var x = 0; x < n; x++)
        {
            var c = bitmap.GetPixel(x, y);
            writer.Write(c.Blue); writer.Write(c.Green); writer.Write(c.Red); writer.Write(c.Alpha);
        }
    writer.Write(new byte[(n + 31) / 32 * 4 * n]);
    return stream.ToArray();
}

File.WriteAllBytes(Path.Combine(icons, "halqa.png"), Png(Render("halqa.svg", 512)));
File.WriteAllBytes(Path.Combine(icons, "halqa-menubar.png"), Png(Render("halqa-menubar.svg", 64)));

int[] sizes = [256, 128, 64, 48, 32, 24, 16];
var frames = sizes.Select(size =>
{
    using var bitmap = Render(size > 32 ? "halqa.svg" : "halqa-small.svg", size);
    return size == 256 ? Png(bitmap) : Dib(bitmap);
}).ToList();
using var ico = new BinaryWriter(File.Create(Path.Combine(icons, "halqa.ico")));
ico.Write((short)0); ico.Write((short)1); ico.Write((short)sizes.Length);
var offset = 6 + 16 * sizes.Length;
for (var i = 0; i < sizes.Length; i++)
{
    ico.Write((byte)(sizes[i] % 256)); ico.Write((byte)(sizes[i] % 256)); ico.Write((byte)0); ico.Write((byte)0);
    ico.Write((short)1); ico.Write((short)32); ico.Write(frames[i].Length); ico.Write(offset);
    offset += frames[i].Length;
}
frames.ForEach(ico.Write);
Console.WriteLine("Icons written to " + icons);
