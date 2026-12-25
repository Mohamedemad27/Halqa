// Composition root: every long-lived service is created here. Views get services through AppHost.Get<T>().

using Halqa.App.Services.Triggers;
using Halqa.App.ViewModels;
using Halqa.Core.Conversion;
using Halqa.Core.Localization;
using Halqa.Core.Platform;
using Halqa.Core.Settings;
using Halqa.Core.Web;
using Halqa.Engines;
using Halqa.Engines.Infrastructure;
using Halqa.Platform.Linux;
using Halqa.Platform.MacOS;
using Halqa.Platform.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Halqa.App.Services;

public static class AppHost
{
    private static IServiceProvider? _services;

    public static IServiceProvider Services => _services ?? throw new InvalidOperationException("AppHost not built.");

    /// <summary>False before <see cref="Build"/>: a window shown that early (a failure at startup) has no services to ask.</summary>
    internal static bool IsBuilt => _services is not null;

    public static T Get<T>() where T : notnull => Services.GetRequiredService<T>();

    public static IServiceProvider Build(string? dataDirectory = null, UserDataStore? preloadedStore = null)
    {
        var dataDir = dataDirectory ?? UserDataStore.DefaultDirectory;
        var services = new ServiceCollection();

        services.AddLogging(b => b
            .AddProvider(new FileLoggerProvider(Path.Combine(dataDir, "logs")))
            .SetMinimumLevel(LogLevel.Information));

        services.AddSingleton(sp => preloadedStore ?? new UserDataStore(dataDir, sp.GetRequiredService<ILogger<UserDataStore>>()));
        services.AddSingleton<IPlatformServices>(_ =>
            OperatingSystem.IsWindows() ? new WindowsPlatformServices()
            : OperatingSystem.IsMacOS() ? new MacOSPlatformServices()
            : OperatingSystem.IsLinux() ? new LinuxPlatformServices()
            : new NullPlatformServices());

        services.AddSingleton<LocalizationService>();
        services.AddSingleton<ILocalizer>(sp => sp.GetRequiredService<LocalizationService>());
        services.AddSingleton<ThemeService>();
        services.AddSingleton<SystemIntegrationService>();
        services.AddSingleton<ElevationService>();

        // Conversion engines
        services.AddSingleton(_ => new EngineEnvironment(dataDir));
        services.AddSingleton(sp => EngineRegistry.CreateAll(sp.GetRequiredService<EngineEnvironment>(), sp.GetRequiredService<ILoggerFactory>()));
        services.AddSingleton(sp => new ConverterCatalog(sp.GetRequiredService<IReadOnlyList<IConverter>>()));
        services.AddSingleton(sp => new ImageMemoryGate(sp.GetRequiredService<IPlatformServices>().ReadPhysicalMemory));
        services.AddSingleton(sp => new JobQueue(
            sp.GetRequiredService<ConverterCatalog>(),
            EngineRegistry.FindPdfMerger(sp.GetRequiredService<IReadOnlyList<IConverter>>()),
            sp.GetRequiredService<ILogger<JobQueue>>(),
            EngineRegistry.FindFileCombiner(sp.GetRequiredService<IReadOnlyList<IConverter>>()),
            EngineRegistry.FindTiffMerger(sp.GetRequiredService<IReadOnlyList<IConverter>>()),
            EngineRegistry.FindMediaJoiner(sp.GetRequiredService<IReadOnlyList<IConverter>>()),
            sp.GetRequiredService<IPlatformServices>().MoveToTrash,
            sp.GetRequiredService<ImageMemoryGate>(),
            sp.GetRequiredService<UserDataStore>()));

        // Files dragged from a browser with only an address are downloaded without the browser's cookies.
        services.AddSingleton(_ => new WebDownloader(userAgent: $"Halqa/{typeof(AppHost).Assembly.GetName().Version?.ToString(3)}"));
        services.AddSingleton<EngineDownloadService>();
        services.AddSingleton<PresetAvailability>();
        services.AddSingleton<RadialViewModel>();
        services.AddSingleton<ConversionService>();
        // "Mark this frame": the frames on their way to Annotate, deleted once marked (and when Halqa quits); the
        // folders their copies went to, remembered for Cut a clip's tray; an earlier copy of a frame marked again to
        // the Trash.
        services.AddSingleton(sp => new MarkedFrames(JobQueue.DefaultWorkRoot, sp.GetRequiredService<JobQueue>(),
            sp.GetRequiredService<UserDataStore>().Directory, sp.GetRequiredService<IPlatformServices>().MoveToTrash,
            sp.GetService<ILogger<MarkedFrames>>()));
        services.AddSingleton<SpreadsheetPrintService>();
        services.AddSingleton<WatchFolderService>();
        services.AddSingleton<Halqa.App.Services.Connect.SharedFolderManager>();
        services.AddSingleton<Halqa.App.Services.Connect.HalqaConnectService>();
        services.AddSingleton<TriggerService>();
        services.AddSingleton<RadialController>();
        services.AddSingleton<StagedFiles>();
        services.AddSingleton<TrayService>();
        services.AddSingleton<UpdateService>();
        services.AddSingleton(sp => new QuietNotices(sp.GetRequiredService<IPlatformServices>().IsUserBusy,
            sp.GetRequiredService<ILogger<QuietNotices>>()));
        services.AddSingleton<MemoryTrimmer>();
        services.AddSingleton<WindowService>();
        services.AddSingleton<WhatsNewService>();

        _services = services.BuildServiceProvider();
        return _services;
    }
}
