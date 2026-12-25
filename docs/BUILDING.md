# Building Halqa

You need Windows 10 or 11 and the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
git clone https://github.com/Mohamedemad27/Halqa.git
cd Halqa
powershell -ExecutionPolicy Bypass -File build/fetch-fonts.ps1
dotnet run --project src/Halqa.App -c Release
```

To try a build next to the Halqa you use, set `HALQA_DATA_DIR` to an empty folder first: it then has its own settings and
registers nothing with Windows.

## The download

A folder that runs without .NET installed, as in the releases:

```powershell
dotnet publish src/Halqa.App -c Release -r win-x64 --self-contained -p:HalqaRelease=true -p:DebugType=none -p:GenerateDocumentationFile=false -o dist/Halqa
pwsh build/fetch-engines.ps1 -Only 7zip,rhwp -Destination dist/Halqa/engines
```

7-Zip opens and makes RAR, 7Z and ISO files, rhwp reads and writes HWP. `fetch-engines.ps1` needs
[PowerShell 7](https://aka.ms/powershell). The large engines, such as FFmpeg, are downloaded by the app when they are
needed ([details](ENGINES.md)).

The release's file is always called `Halqa-win-x64.zip`: the README's button links to
`releases/latest/download/Halqa-win-x64.zip`.

## Tests

```powershell
dotnet test tests/Halqa.App.Tests -c Release --filter "FullyQualifiedName!~DonutCenterReadabilityTests"
dotnet test tests/Halqa.App.Tests -c Release --filter "FullyQualifiedName~DonutCenterReadabilityTests"
```

These two are apart because the second takes most of an hour after the first, and about a minute alone. Some tests of
archives need 7-Zip in `engines/7zip`.

## The glass

- [`Controls/Glass`](../src/Halqa.App/Controls/Glass): the shader, the picture of the desktop it bends, and one pane.
- [`DonutMenu.Glass.cs`](../src/Halqa.App/Controls/DonutMenu.Glass.cs): the wheel made of those panes.
- [`GlassTheme.cs`](../src/Halqa.App/Services/GlassTheme.cs) and [`Glass.axaml`](../src/Halqa.App/Styles/Glass.axaml): the
  colours and styles of the windows.
- [`LiquidGlassTests.cs`](../tests/Halqa.App.Tests/LiquidGlassTests.cs) draws it over light, dark and busy desktops and
  checks that the text on it can be read.
