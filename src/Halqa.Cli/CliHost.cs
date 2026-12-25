// The conversion pipeline without the app: the user's settings and presets, every engine (bundled ones next to the
// executable, downloaded ones in the per-user engines folder) and a job queue. Mirrors AppHost in Halqa.App.

using Halqa.Core.Conversion;
using Halqa.Core.Localization;
using Halqa.Core.Platform;
using Halqa.Core.Settings;
using Halqa.Core.Web;
using Halqa.Engines;
using Halqa.Engines.Infrastructure;

namespace Halqa.Cli;

internal sealed class CliHost : IAsyncDisposable
{
    private EngineInstaller? _engines;

    /// <param name="engines">Installer of the optional engines; the app's (per-user engines folder) when null.</param>
    internal CliHost(UserDataStore store, ConverterCatalog catalog, JobQueue queue, EngineInstaller? engines = null)
    {
        Store = store;
        Catalog = catalog;
        Queue = queue;
        _engines = engines;
    }

    public UserDataStore Store { get; }
    public ConverterCatalog Catalog { get; }
    public JobQueue Queue { get; }
    public ILocalizer Texts { get; } = new EnglishTexts();

    /// <summary>
    /// The installer Settings → Engines uses, on EngineEnvironment.DownloadRoot (the engines folder in HALQA_DATA_DIR
    /// when that is set). Created when 'halqa engines' first needs it.
    /// </summary>
    public EngineInstaller Engines => _engines ??= new EngineInstaller(EngineInstaller.CreateHttpClient(Timeout.InfiniteTimeSpan));

    /// <param name="dataDirectory">Settings folder; the app's (%APPDATA%\Halqa) when null.</param>
    /// <param name="engines">Installer of the optional engines (tests pass one with their own folder and downloads).</param>
    public static CliHost Create(string? dataDirectory = null, EngineInstaller? engines = null)
    {
        var store = new UserDataStore(dataDirectory ?? UserDataStore.DefaultDirectory);
        store.Load();
        // Watermark logos are read from this data folder's copies (#2093).
        store.UseWatermarkLogos();
        // 'halqa engines install' and OCR languages download through the app's proxy setting too.
        ProxySetting.Use(() => store.Settings.Proxy);
        EngineEnvironment.OwnCopies = new Dictionary<string, string>(store.Settings.EngineOwnCopies);
        EngineEnvironment.WhisperExtraArguments = store.Settings.WhisperExtraArguments;
        EngineEnvironment.LibreOfficeForSlides = store.Settings.LibreOfficeForSlides;
        EngineEnvironment.LibreOfficeForHwp = store.Settings.LibreOfficeForHwp;
        EngineEnvironment.LibreOfficeForDocuments = store.Settings.LibreOfficeForDocuments;
        EngineEnvironment.LibreOfficeForSheets = store.Settings.LibreOfficeForSheets;
        Halqa.Engines.Translation.AiServer.Kind = store.Settings.AiServer;
        Halqa.Engines.Translation.AiServer.OpenAiUrl = store.Settings.OpenAiServerUrl;
        Halqa.Engines.Translation.AiServer.AnswerTimeout = store.Settings.AiServerTimeout;
        var converters = EngineRegistry.CreateAll(new EngineEnvironment(store.Directory));
        var catalog = new ConverterCatalog(converters) { Priority = store.Settings.EnginePriority };
        var platform = PlatformServices();
        var imageGate = new ImageMemoryGate(platform is null ? null : platform.ReadPhysicalMemory)
        {
            ManualLimit = AppSettings.NormalizeImageParallelism(store.Settings.ImageParallelism),
        };
        var queue = new JobQueue(catalog, EngineRegistry.FindPdfMerger(converters), combiner: EngineRegistry.FindFileCombiner(converters),
            tiffMerger: EngineRegistry.FindTiffMerger(converters), mediaJoiner: EngineRegistry.FindMediaJoiner(converters),
            moveToTrash: platform is null ? null : platform.MoveToTrash, imageMemoryGate: imageGate);
        return new CliHost(store, catalog, queue, engines);
    }

    /// <summary>Platform services for Trash and physical memory readings, as in the app; null elsewhere.</summary>
    private static IPlatformServices? PlatformServices() =>
        OperatingSystem.IsWindows() ? new Halqa.Platform.Windows.WindowsPlatformServices()
        : OperatingSystem.IsMacOS() ? new Halqa.Platform.MacOS.MacOSPlatformServices()
        : OperatingSystem.IsLinux() ? new Halqa.Platform.Linux.LinuxPlatformServices()
        : null;

    public ValueTask DisposeAsync() => Queue.DisposeAsync();
}
