<p align="center">
  <img src="src/Halqa.App/Assets/Icons/halqa.png" width="112" alt="Halqa">
</p>
<h1 align="center">Halqa</h1>
<p align="center">
  Convert any file by dragging it. Hold <kbd>Ctrl</kbd>, drag, and drop it on a format in the glass wheel at your cursor.<br>
  <b>English</b> · <a href="README.ar.md">العربية</a>
</p>

<p align="center"><img src="docs/media/wheel.png" alt="The Halqa wheel over a desktop: PNG, JPG, WEBP, GIF, PDF, Merge PDF and Trace as panes of glass" width="560"></p>

*Halqa* (حلقة) is Arabic for "ring".

## What it does

- **A wheel at your cursor.** Hold <kbd>Ctrl</kbd> and drag files in Explorer: only the formats that fit them appear.
- **Two sides.** <kbd>Tab</kbd> or the mouse wheel flips it to the tools: crop, rotate, cut out, merge, compress, resize, ZIP.
- **About 270 formats**: pictures, PDF, Word, Excel, PowerPoint, e-books, archives, audio, video, fonts, CAD, 3D and more.
- **Offline.** Files are converted on your computer and saved next to the original. Nothing is uploaded.
- **Real Liquid Glass.** The panes refract and blur the desktop behind them, drawn by a shader on the graphics card.
  That picture of the desktop stays in memory and goes when the wheel closes.
- Light and dark, your own accent colour, and 24 languages, with Arabic from right to left.

<p align="center"><img src="docs/media/settings.png" alt="The settings window" width="720"></p>

## Build it

You need Windows 10 or 11 and the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
git clone https://github.com/Mohamedemad27/Halqa.git
cd Halqa
powershell -ExecutionPolicy Bypass -File build/fetch-fonts.ps1
dotnet run --project src/Halqa.App -c Release
```

A folder to keep or share, which needs no .NET installed:

```powershell
dotnet publish src/Halqa.App -c Release -r win-x64 --self-contained -p:HalqaRelease=true -o dist/Halqa
```

Audio and video need FFmpeg, and a few other formats need an engine of their own. Halqa offers to download them, or
get them in **Settings → Engines** ([details](docs/ENGINES.md)).

RAR, 7Z and ISO files need 7-Zip, and HWP needs rhwp. They are not in Settings: put them beside the program with
[PowerShell 7](https://aka.ms/powershell).

```powershell
pwsh build/fetch-engines.ps1 -Only 7zip,rhwp -Destination dist/Halqa/engines
```

## The code

Halqa is C# with [Avalonia](https://avaloniaui.net). The glass is in
[`src/Halqa.App/Controls/Glass`](src/Halqa.App/Controls/Glass), its colours in
[`GlassTheme.cs`](src/Halqa.App/Services/GlassTheme.cs) and
[`Glass.axaml`](src/Halqa.App/Styles/Glass.axaml). [Architecture](docs/ARCHITECTURE.md) explains the rest.

## Credits and license

Halqa is built on **[Filee](https://github.com/KnifeLemon/Filee)** by Myeonggu Kim (KnifeLemon) and its contributors: the
wheel, the converters and most of the code are theirs. Halqa adds the Liquid Glass interface and its own changes
([changelog](CHANGELOG.md)). It is a separate project: please report its problems here, not to Filee.

Both are under the [MIT license](LICENSE). Bundled components keep their own licenses, listed in
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
