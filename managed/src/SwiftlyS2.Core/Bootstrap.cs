using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using SwiftlyS2.Core.Misc;
using SwiftlyS2.Core.Events;
using SwiftlyS2.Core.Hosting;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.Services;
using SwiftlyS2.Core.Translations;
using SwiftlyS2.Shared.SteamAPI;
using SwiftlyS2.Shared.Misc;

namespace SwiftlyS2.Core;

internal static class Bootstrap
{
    // how tf i forgot services can be collected hahahahahahahhaahhahaa FUCK
    private static IHost? sw2Host;
    private static ConsoleRedirector? _redirector;
    private static TextWriter? _syncedWriter;
    private static int _stopped;

    public static void Start( IntPtr nativeTable, int nativeTableSize )
    {
        var basePath = GlobalState.RootPath;

        AppDomain.CurrentDomain.UnhandledException += ( sender, e ) =>
        {
            Console.WriteLine("CRITICAL: Unhandled exception. Aborting.");
            Console.WriteLine((e.ExceptionObject as Exception)?.ToString());
        };

        TaskScheduler.UnobservedTaskException += ( sender, e ) =>
        {
            Console.WriteLine("CRITICAL: Unobserved task exception. Aborting.");
            Console.WriteLine(e.Exception.ToString());
            e.SetObserved();
        };

        NativeBinding.BindNatives(nativeTable, nativeTableSize);
        NativeMethodsBinder.BindAll(NativeLibrary.Load(OperatingSystem.IsWindows() ? "steam_api64.dll" : "libsteam_api.so"));
        GlobalLocalization.InitializeFromCore(basePath);

        EventPublisher.Register();
        GameFunctions.Initialize();
        FileLogger.Initialize(GlobalState.LogPath);

        var redirector = new ConsoleRedirector();
        var syncedWriter = TextWriter.Synchronized(redirector);
        _redirector = redirector;
        _syncedWriter = syncedWriter;
        _ = Interlocked.Exchange(ref _stopped, 0);
        Console.SetOut(syncedWriter);
        Console.SetError(syncedWriter);
        AnsiConsole.Console = AnsiConsole.Create(new AnsiConsoleSettings {
            Out = new AnsiConsoleOutput(syncedWriter)
        });
        SwiftlyLogger.Initialize(syncedWriter, AnsiConsole.Profile.Capabilities);

        AnsiConsole.Write(new FigletText("SwiftlyS2").LeftJustified().Color(Color.LightSteelBlue1));

        sw2Host = Host.CreateDefaultBuilder()
            .UseConsoleLifetime(options =>
            {
                options.SuppressStatusMessages = true;
            })
            .ConfigureServices(( context, services ) =>
            {
                _ = services.AddHostedService<StartupService>();
            })
            .ConfigureLogging(( context, logging ) =>
            {
                _ = logging.ClearProviders();
                _ = logging.AddProvider(new SwiftlyLoggerProvider("SwiftlyS2"));
            })
            .ConfigureAppConfiguration(( context, config ) =>
            {
                _ = config.SetBasePath(Path.Combine(basePath, "configs"));
                _ = config.AddJsonFile("permissions.jsonc", optional: false, reloadOnChange: true);
                _ = config.AddJsonFile("command_overrides.jsonc", optional: false, reloadOnChange: true);
                _ = config.AddJsonFile("database.jsonc", optional: false, reloadOnChange: true);
                _ = config.AddJsonFile(Menu.Config.MenuConfigFile.RelativePath, optional: true, reloadOnChange: true);
            })
            .ConfigureServices(( context, services ) =>
            {
                _ = services.AddCoreServices(basePath);
            })
            .Build();

        sw2Host.Start();
    }

    public static void Stop()
    {
        if (Interlocked.Exchange(ref _stopped, 1) != 0)
            return;

        SwiftlyLogger.Shutdown();
        if (_syncedWriter is { } syncedWriter)
        {
            lock (syncedWriter)
            {
                _redirector?.CloseRedirector();
            }
        }
        FileLogger.Dispose();
    }
}
