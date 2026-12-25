// THE place where conversion engines are registered. Adding an engine = one line in CreateAll.

using Halqa.Core.Conversion;
using Halqa.Core.Platform;
using Halqa.Engines.Archives;
using Halqa.Engines.Cad;
using Halqa.Engines.Data;
using Halqa.Engines.Ebooks;
using Halqa.Engines.Email;
using Halqa.Engines.Fonts;
using Halqa.Engines.Formats;
using Halqa.Engines.Geo;
using Halqa.Engines.Hwp;
using Halqa.Engines.Hwp.Hwpx;
using Halqa.Engines.Icns;
using Halqa.Engines.Infrastructure;
using Halqa.Engines.Magick;
using Halqa.Engines.Media;
using Halqa.Engines.Metadata;
using Halqa.Engines.Models3D;
using Halqa.Engines.Ocr;
using Halqa.Engines.Office;
using Halqa.Engines.Pdf;
using Halqa.Engines.Signed;
using Halqa.Engines.Subtitles;
using Halqa.Engines.Text;
using Halqa.Engines.Vector;
using Halqa.Engines.Wic;
using Microsoft.Extensions.Logging;

namespace Halqa.Engines;

/// <summary>Creates every built-in converter.</summary>
public static class EngineRegistry
{
    /// <summary>
    /// Instantiates all converters. Order only matters as a tie-breaker when no priority is set, so it mirrors
    /// AppSettings.EnginePriority: built-in engines first, the optional downloads last. Software installed on the
    /// system (Microsoft Office, a system-wide LibreOffice) is never used.
    /// </summary>
    /// <param name="loggers">
    /// The app's log; FFmpeg writes which hardware encoders work and when one failed, LibreOffice when a file needed
    /// its container repacked.
    /// </param>
    /// <remarks>With the administrator policy that turns AI off (<see cref="AiPolicy"/>), the AI engines are left out.</remarks>
    public static IReadOnlyList<IConverter> CreateAll(EngineEnvironment env, ILoggerFactory? loggers = null) =>
        [.. Every(env, loggers).Where(c => !AiPolicy.DisablesAi || !AiPolicy.ConverterIds.Contains(c.Id))];

    private static IConverter[] Every(EngineEnvironment env, ILoggerFactory? loggers) =>
    [
        new MagickImageConverter(loggers?.CreateLogger<MagickImageConverter>()),
        new FolderIsoConverter(),
        new PdfSharpConverter(),
        new PdfiumConverter(),
        new RhwpConverter(),
        new UnhwpConverter(),
        new MarkdownConverter(),
        new SpreadsheetConverter(),
        new OoxmlConverter(),
        new Office.Slides.SlidesMarkdownConverter(),
        new HwpxConverter(loggers?.CreateLogger<HwpxConverter>()),
        new Translation.TranslatorConverter(loggers?.CreateLogger<Translation.TranslatorConverter>()),
        new ArchiveConverter(loggers?.CreateLogger<ArchiveConverter>()),
        new VectorConverter(),
        new EmbroideryConverter(),
        new Palettes.PaletteConverter(),
        new IcnsConverter(),
        new FontConverter(),
        new DocxWriterConverter(loggers?.CreateLogger<DocxWriterConverter>()),
        new PdfTextConverter(),
        new PdfSlidesConverter(),
        new PdfTablesConverter(),
        new DocumentTablesConverter(),
        new EmlConverter(),
        new P7mConverter(),
        new WordBackupConverter(),
        new BackupConverter(),
        new HlsPlaylistConverter(),
        new DataConverter(),
        new FcpXmlConverter(),
        new SubtitleConverter(),
        new Music.MidiConverter(),
        new Media.Audacity.AudacityConverter(),
        new WicImageConverter(),
        new WhisperConverter(loggers?.CreateLogger<WhisperConverter>()),
        new ExifToolConverter(),
        new Upscale.UpscalerConverter(loggers?.CreateLogger<Upscale.UpscalerConverter>()),
        new FfmpegConverter(loggers?.CreateLogger<FfmpegConverter>()),
        new CadConverter(),
        new Xps.XpsConverter(loggers?.CreateLogger<Xps.XpsConverter>()),
        new Gcode.GcodeConverter(loggers?.CreateLogger<Gcode.GcodeConverter>()),
        new ModelConverter(),
        new MayoConverter(),
        new ImageTo3DConverter(),
        new GeoConverter(),
        new EbookConverter(),
        new PandocConverter(),
        new GhostscriptConverter(),
        new VisionConverter(), // before Tesseract: a Mac's OCR step (Tesseract reads the languages Vision doesn't)
        new TesseractConverter(loggers?.CreateLogger<TesseractConverter>()),
        new CalibreConverter(),
        new WeasyPrintConverter(),
        new LibreOfficeConverter(env, loggers?.CreateLogger<LibreOfficeConverter>()),
    ];

    /// <summary>Finds the PDF merger among the converters.</summary>
    public static IPdfMerger? FindPdfMerger(IEnumerable<IConverter> converters) =>
        converters.OfType<IPdfMerger>().FirstOrDefault();

    /// <summary>Finds the engine that writes several pages into one multi-page TIFF.</summary>
    public static ITiffMerger? FindTiffMerger(IEnumerable<IConverter> converters) =>
        converters.OfType<ITiffMerger>().FirstOrDefault();

    /// <summary>Finds the engine that packs several files into one archive ("Compress into one archive").</summary>
    public static IFileCombiner? FindFileCombiner(IEnumerable<IConverter> converters) =>
        converters.OfType<IFileCombiner>().FirstOrDefault();

    /// <summary>The engine that joins videos, audio files and pictures into one (FFmpeg).</summary>
    public static IMediaJoiner? FindMediaJoiner(IEnumerable<IConverter> converters) =>
        converters.OfType<IMediaJoiner>().FirstOrDefault();
}
