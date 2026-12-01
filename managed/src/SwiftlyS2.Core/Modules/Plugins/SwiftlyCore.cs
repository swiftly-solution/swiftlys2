using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SwiftlyS2.Core.Commands;
using SwiftlyS2.Core.ConsoleOutput;
using SwiftlyS2.Core.Events;
using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Core.Misc;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared;
using SwiftlyS2.Shared.Events;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.Commands;
using SwiftlyS2.Shared.ConsoleOutput;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.Services;
using SwiftlyS2.Core.AttributeParsers;
using SwiftlyS2.Core.EntitySystem;
using SwiftlyS2.Shared.EntitySystem;
using SwiftlyS2.Core.Convars;
using SwiftlyS2.Shared.Convars;
using SwiftlyS2.Core.Hooks;
using SwiftlyS2.Shared.Profiler;
using SwiftlyS2.Core.Profiler;
using SwiftlyS2.Shared.Memory;
using SwiftlyS2.Core.Memory;
using SwiftlyS2.Shared.Scheduler;
using SwiftlyS2.Core.Scheduler;
using SwiftlyS2.Core.Database;
using SwiftlyS2.Shared.Database;
using SwiftlyS2.Core.Translations;
using SwiftlyS2.Core.Permissions;
using SwiftlyS2.Shared.Permissions;
using SwiftlyS2.Core.Menus;
using SwiftlyS2.Shared.Menus;
using SwiftlyS2.Shared.Menu;
using SwiftlyS2.Shared.Players;
using SwiftlyS2.Shared.Translation;
using SwiftlyS2.Core.Players;
using SwiftlyS2.Shared.CommandLine;
using SwiftlyS2.Core.CommandLine;
using SwiftlyS2.Shared.Helpers;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.FileSystem;
using SwiftlyS2.Shared.FileSystem;
using SwiftlyS2.Core.Plugins;
using SwiftlyS2.Shared.Plugins;
using SwiftlyS2.Core.StringTable;
using SwiftlyS2.Shared.StringTable;
using SwiftlyS2.Core.Models;
using SwiftlyS2.Core.GameHooks;
using SwiftlyS2.Shared.GameHooks;
using SwiftlyS2.Core.Menu;
using SwiftlyS2.Core.Extensions;
using SwiftlyS2.Shared.Extensions;

namespace SwiftlyS2.Core.Services;

internal class SwiftlyCore : ISwiftlyCore, IDisposable
{
    private readonly ServiceProvider serviceProvider;
    private readonly string gameDirectory;
    private readonly string gameFilesDirectory;

    public EventSubscriber EventSubscriber { get; init; }
    public GameEventService GameEventService { get; init; }
    public NetMessageService NetMessageService { get; init; }
    public PluginConfigurationService Configuration { get; init; }
    public ILoggerFactory LoggerFactory { get; init; }
    public CommandService CommandService { get; init; }
    public ConsoleOutputService ConsoleOutputService { get; init; }
    public EntitySystemService EntitySystemService { get; init; }
    public ConVarService ConVarService { get; init; }
    public GameDataService GameDataService { get; init; }
    public PlayerManagerService PlayerManagerService { get; init; }
    public ILogger Logger { get; init; }
    public EngineService Engine { get; init; }
    public TraceManager Trace { get; init; }
    public ContextedProfilerService ProfilerService { get; init; }
    public MemoryService MemoryService { get; init; }
    public ExtensionService ExtensionService { get; init; }
    public SchedulerService SchedulerService { get; init; }
    public DatabaseService DatabaseService { get; init; }
    public TranslationService TranslationService { get; init; }
    public Localizer Localizer { get; init; }
    public PermissionManager PermissionManager { get; init; }
    public RegistratorService RegistratorService { get; init; }
    public MenuManagerAPI MenuManagerAPI { get; init; }
    public MenuService MenuService { get; init; }
    public CommandLineService CommandLineService { get; init; }
    public HelpersService Helpers { get; init; }
    public GameService GameService { get; init; }
    public string ContextBasePath { get; init; }
    public string PluginDataDirectory { get; init; }
    public GameFileSystem GameFileSystem { get; init; }
    public PluginManager PluginManager { get; set; }
    public StringTableService StringTableService { get; init; }
    public GameHooksService GameHooksService { get; init; }
    public SwiftlyCore( string contextId, string contextBaseDirectory, PluginMetadata pluginManifest, Type contextType, IServiceProvider coreProvider, string pluginDataDirectory )
    {

        CoreContext id = new(contextId, contextBaseDirectory, pluginManifest);
        ContextBasePath = contextBaseDirectory;
        PluginDataDirectory = pluginDataDirectory;
        gameDirectory = NativeEngineHelpers.GetGameDirectoryPath();
        gameFilesDirectory = $"{gameDirectory}{(OperatingSystem.IsWindows() ? "\\" : "/")}{DetermineGameFolder()}";

        serviceProvider = new ServiceCollection()
            .AddSingleton(id)
            .AddSingleton(this)
            .AddSingleton<ISwiftlyCore>(this)
            .AddSingleton(coreProvider.GetRequiredService<PluginManager>())
            .AddSingleton(coreProvider.GetRequiredService<ConfigurationService>())
            .AddSingleton(coreProvider.GetRequiredService<IOptionsMonitor<CommandOverrideConfig>>())
            .AddSingleton(coreProvider.GetRequiredService<HookManager>())
            .AddSingleton(coreProvider.GetRequiredService<TraceManager>())
            .AddSingleton(coreProvider.GetRequiredService<PermissionManager>())
            .AddSingleton(coreProvider.GetRequiredService<MenuManagerAPI>())
            .AddSingleton(coreProvider.GetRequiredService<MenuRuntime>())
            .AddSingleton(coreProvider.GetRequiredService<MenuActionRegistry>())
            .AddSingleton(coreProvider.GetRequiredService<MenuRendererRegistry>())
            .AddSingleton(coreProvider.GetRequiredService<MenuKeybindResolver>())
            .AddSingleton(coreProvider.GetRequiredService<MenuRendererResolver>())
            .AddSingleton(coreProvider.GetRequiredService<MenuInputMethodResolver>())
            .AddSingleton(coreProvider.GetRequiredService<DatabaseConnectionManager>())

            .AddSingleton<EventSubscriber>()
            .AddSingleton<EngineService>()
            .AddSingleton<PluginConfigurationService>()
            .AddSingleton<GameEventService>()
            .AddSingleton<NetMessageService>()
            .AddSingleton<CommandService>()
            .AddSingleton<ConsoleOutputService>()
            .AddSingleton<EntitySystemService>()
            .AddSingleton<ConVarService>()
            .AddSingleton<MemoryService>()
            .AddSingleton<ExtensionService>()
            .AddSingleton<GameDataService>()
            .AddSingleton<ContextedProfilerService>()
            .AddSingleton<GameFileSystem>()
            .AddSingleton<SchedulerService>()
            .AddSingleton<DatabaseService>()
            .AddSingleton<TranslationService>()
            .AddSingleton<PlayerManagerService>()
            .AddSingleton(provider => provider.GetRequiredService<TranslationService>().GetLocalizer())
            .AddSingleton<RegistratorService>()
            .AddSingleton<MenuService>()
            .AddSingleton<IMenuService>(provider => provider.GetRequiredService<MenuService>())
            // .AddSingleton<MenuManager>()
            .AddSingleton<CommandLineService>()
            .AddSingleton<HelpersService>()
            .AddSingleton<GameService>()
            .AddSingleton<StringTableService>()
            .AddSingleton<GameHooksService>()
            .AddSingleton<IPermissionManager>(provider => provider.GetRequiredService<PermissionManager>())
            .AddSingleton<IEventSubscriber>(provider => provider.GetRequiredService<EventSubscriber>())
            .AddSingleton<IGameEventService>(provider => provider.GetRequiredService<GameEventService>())
            .AddSingleton<INetMessageService>(provider => provider.GetRequiredService<NetMessageService>())
            .AddSingleton<IPluginConfigurationService>(provider => provider.GetRequiredService<PluginConfigurationService>())
            .AddSingleton<ICommandService>(provider => provider.GetRequiredService<CommandService>())
            .AddSingleton<IConsoleOutputService>(provider => provider.GetRequiredService<ConsoleOutputService>())
            .AddSingleton<IEntitySystemService>(provider => provider.GetRequiredService<EntitySystemService>())
            .AddSingleton<IConVarService>(provider => provider.GetRequiredService<ConVarService>())
            .AddSingleton<IGameDataService>(provider => provider.GetRequiredService<GameDataService>())
            .AddSingleton<IPlayerManagerService>(provider => provider.GetRequiredService<PlayerManagerService>())
            .AddSingleton<IMemoryService>(provider => provider.GetRequiredService<MemoryService>())
            .AddSingleton<IExtensionService>(provider => provider.GetRequiredService<ExtensionService>())
            .AddSingleton<IContextedProfilerService>(provider => provider.GetRequiredService<ContextedProfilerService>())
            .AddSingleton<ISchedulerService>(provider => provider.GetRequiredService<SchedulerService>())
            .AddSingleton<IEngineService>(provider => provider.GetRequiredService<EngineService>())
            .AddSingleton<IPluginManager>(provider => provider.GetRequiredService<PluginManager>())
            .AddSingleton<ITraceManager>(provider => provider.GetRequiredService<TraceManager>())
            .AddSingleton<IDatabaseService>(provider => provider.GetRequiredService<DatabaseService>())
            .AddSingleton<ITranslationService>(provider => provider.GetRequiredService<TranslationService>())
            .AddSingleton<ILocalizer>(provider => provider.GetRequiredService<TranslationService>().GetLocalizer())
            .AddSingleton<IRegistratorService>(provider => provider.GetRequiredService<RegistratorService>())
            // .AddSingleton<IMenuManager>(provider => provider.GetRequiredService<MenuManager>())
            .AddSingleton<IMenuManagerAPI>(provider => provider.GetRequiredService<MenuManagerAPI>())
            .AddSingleton<ICommandLine>(provider => provider.GetRequiredService<CommandLineService>())
            .AddSingleton<IHelpers>(provider => provider.GetRequiredService<HelpersService>())
            .AddSingleton<IGameService>(provider => provider.GetRequiredService<GameService>())
            .AddSingleton<IGameFileSystem>(provider => provider.GetRequiredService<GameFileSystem>())
            .AddSingleton<IStringTableService>(provider => provider.GetRequiredService<StringTableService>())
            .AddSingleton<IGameHooks>(provider => provider.GetRequiredService<GameHooksService>())

            .AddLogging(builder => builder.AddProvider(new SwiftlyLoggerProvider(id.Name)))
            .BuildServiceProvider();

        EventSubscriber = serviceProvider.GetRequiredService<EventSubscriber>();
        Configuration = serviceProvider.GetRequiredService<PluginConfigurationService>();
        GameEventService = serviceProvider.GetRequiredService<GameEventService>();
        LoggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();
        NetMessageService = serviceProvider.GetRequiredService<NetMessageService>();
        CommandService = serviceProvider.GetRequiredService<CommandService>();
        ConsoleOutputService = serviceProvider.GetRequiredService<ConsoleOutputService>();
        EntitySystemService = serviceProvider.GetRequiredService<EntitySystemService>();
        GameDataService = serviceProvider.GetRequiredService<GameDataService>();
        PlayerManagerService = serviceProvider.GetRequiredService<PlayerManagerService>();
        ConVarService = serviceProvider.GetRequiredService<ConVarService>();
        MemoryService = serviceProvider.GetRequiredService<MemoryService>();
        ExtensionService = serviceProvider.GetRequiredService<ExtensionService>();
        Engine = serviceProvider.GetRequiredService<EngineService>();
        Trace = serviceProvider.GetRequiredService<TraceManager>();
        ProfilerService = serviceProvider.GetRequiredService<ContextedProfilerService>();
        SchedulerService = serviceProvider.GetRequiredService<SchedulerService>();
        DatabaseService = serviceProvider.GetRequiredService<DatabaseService>();
        TranslationService = serviceProvider.GetRequiredService<TranslationService>();
        Localizer = serviceProvider.GetRequiredService<Localizer>();
        PermissionManager = serviceProvider.GetRequiredService<PermissionManager>();
        RegistratorService = serviceProvider.GetRequiredService<RegistratorService>();
        // MenuManager = serviceProvider.GetRequiredService<MenuManager>();
        MenuManagerAPI = serviceProvider.GetRequiredService<MenuManagerAPI>();
        MenuService = serviceProvider.GetRequiredService<MenuService>();
        CommandLineService = serviceProvider.GetRequiredService<CommandLineService>();
        Helpers = serviceProvider.GetRequiredService<HelpersService>();
        GameService = serviceProvider.GetRequiredService<GameService>();
        Logger = LoggerFactory.CreateLogger(contextType);
        GameFileSystem = serviceProvider.GetRequiredService<GameFileSystem>();
        PluginManager = serviceProvider.GetRequiredService<PluginManager>();
        StringTableService = serviceProvider.GetRequiredService<StringTableService>();
        GameHooksService = serviceProvider.GetRequiredService<GameHooksService>();
    }

    public void InitializeType( Type type )
    {
        this.Parse(type);
    }

    public void InitializeObject( object instance )
    {
        RegistratorService.Register(instance);
    }

    public void Dispose()
    {
        serviceProvider.Dispose();
    }

    private static string DetermineGameFolder()
    {
        var game = NativeEngineHelpers.GetCurrentGame();
        if (game == "cs2") return "csgo";
        else return "unknown";
    }

    IEventSubscriber ISwiftlyCore.Event => EventSubscriber;
    IPluginConfigurationService ISwiftlyCore.Configuration => Configuration;
    ILoggerFactory ISwiftlyCore.LoggerFactory => LoggerFactory;
    IGameEventService ISwiftlyCore.GameEvent => GameEventService;
    INetMessageService ISwiftlyCore.NetMessage => NetMessageService;
    ICommandService ISwiftlyCore.Command => CommandService;
    IConsoleOutputService ISwiftlyCore.ConsoleOutput => ConsoleOutputService;
    IEntitySystemService ISwiftlyCore.EntitySystem => EntitySystemService;
    IConVarService ISwiftlyCore.ConVar => ConVarService;
    IGameDataService ISwiftlyCore.GameData => GameDataService;
    IPlayerManagerService ISwiftlyCore.PlayerManager => PlayerManagerService;
    IMemoryService ISwiftlyCore.Memory => MemoryService;
    IExtensionService ISwiftlyCore.Extension => ExtensionService;
    ILogger ISwiftlyCore.Logger => Logger;
    IContextedProfilerService ISwiftlyCore.Profiler => ProfilerService;
    IEngineService ISwiftlyCore.Engine => Engine;
    ITraceManager ISwiftlyCore.Trace => Trace;
    ISchedulerService ISwiftlyCore.Scheduler => SchedulerService;
    IDatabaseService ISwiftlyCore.Database => DatabaseService;
    ITranslationService ISwiftlyCore.Translation => TranslationService;
    ILocalizer ISwiftlyCore.Localizer => TranslationService.GetLocalizer();
    IPermissionManager ISwiftlyCore.Permission => PermissionManager;
    IRegistratorService ISwiftlyCore.Registrator => RegistratorService;
    IMenuManagerAPI ISwiftlyCore.MenusAPI => MenuManagerAPI;
    IMenuService ISwiftlyCore.Menu => MenuService;
    ICommandLine ISwiftlyCore.CommandLine => CommandLineService;
    IHelpers ISwiftlyCore.Helpers => Helpers;
    IGameService ISwiftlyCore.Game => GameService;
    IGameFileSystem ISwiftlyCore.GameFileSystem => GameFileSystem;
    IPluginManager ISwiftlyCore.PluginManager => PluginManager;
    IStringTableService ISwiftlyCore.StringTable => StringTableService;
    IGameHooks ISwiftlyCore.GameHooks => GameHooksService;
    string ISwiftlyCore.PluginPath => ContextBasePath;
    string ISwiftlyCore.PluginDataDirectory => PluginDataDirectory;
    PluginMetadata ISwiftlyCore.PluginMetadata => serviceProvider.GetRequiredService<CoreContext>().PluginMetadata;
    string ISwiftlyCore.CSGODirectory => gameFilesDirectory;
    string ISwiftlyCore.GameFilesDirectory => gameFilesDirectory;
    string ISwiftlyCore.GameDirectory => gameDirectory;
    bool ISwiftlyCore.IsGameThread => NativeCore.IsMainThread();
}
