# The logo and the icons

*Halqa* is Arabic for "ring": the mark is a ring of glass letting go of a drop.

| File | What it is |
|---|---|
| `src/Halqa.App/Assets/Icons/halqa.svg` | The source artwork, for 48 px and larger |
| `src/Halqa.App/Assets/Icons/halqa-small.svg` | The same mark, thicker and without the lights, for 32, 24 and 16 px |
| `src/Halqa.App/Assets/Icons/halqa-menubar.svg` | One colour, for the macOS menu bar |
| `halqa.png`, `halqa.ico`, `halqa-menubar.png` | Made from the SVGs, do not edit |

After changing an SVG, make the other files again from the repository's root:

```powershell
dotnet run build/tools/make-icons.cs
```

The animated logo in the Setup window is drawn in code, from the same path and colours:
`src/Halqa.Setup/Controls/DonutLogo.cs`.
