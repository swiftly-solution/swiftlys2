using System.Runtime;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using Microsoft.Extensions.Logging;
using SwiftlyS2.Shared;
using SwiftlyS2.Core.Commands;
using SwiftlyS2.Core.Misc;
using SwiftlyS2.Core.Plugins;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Shared.Commands;
using SwiftlyS2.Shared.Plugins;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SwiftlyS2.Core.Services;

internal class CoreCommandService
{
    private readonly ILogger<CoreCommandService> logger;
    private readonly ISwiftlyCore core;
    private readonly PluginManager pluginManager;
    private bool profiling;
    private readonly PluginAllocationMonitor allocations = new();
    private int heapSnapshotRunning;

    public CoreCommandService( ILogger<CoreCommandService> logger, ISwiftlyCore core, PluginManager pluginManager )
    {
        this.logger = logger;
        this.core = core;
        this.pluginManager = pluginManager;
        if (GlobalState.ProfilerLevel > 0)
        {
            NativeTracer.StartProfiling();
            profiling = true;
        }
        pluginManager.PluginLoaded += _ => SyncAllocations(null);
        pluginManager.PluginUnloading += unloading => SyncAllocations(unloading);
        _ = core.Command.RegisterCommand("sw", OnCommand, true, helpText: "SwiftlyS2 Core Command");
        _ = core.Command.RegisterCommand("buildinfo", ( ctx ) => ctx.Reply($"SwiftlyS2 v{NativeEngineHelpers.GetNativeVersion()}"), true, helpText: "SwiftlyS2 Build Information");
    }

    private void SyncAllocations( PluginContext? excluding )
    {
        if (allocations.Enabled) _ = allocations.Sync(GetPluginContexts(excluding));
    }

    private List<(string Id, AssemblyLoadContext Context)> GetPluginContexts( PluginContext? excluding ) =>
        [.. pluginManager.GetPlugins()
            .Where(p => p != excluding && p.Status == PluginStatus.Loaded && p.Metadata != null && p.Plugin != null)
            .Select(p => (p.Metadata!.Id, Context: AssemblyLoadContext.GetLoadContext(p.Plugin!.GetType().Assembly)))
            .Where(p => p.Context != null)
            .Select(p => (p.Id, p.Context!))];

    private void ShowHeapSnapshot()
    {
        if (Interlocked.Exchange(ref heapSnapshotRunning, 1) == 1)
        {
            logger.LogWarning("A heap snapshot is already running.");
            return;
        }

        var plugins = GetPluginContexts(null);
        logger.LogWarning("Taking a heap snapshot. The server will pause while the heap is walked.");
        _ = Task.Run(() =>
        {
            try
            {
                var result = PluginMemoryProfiler.Measure(plugins, TimeSpan.FromSeconds(30));
                static string Size( long bytes ) => bytes >= 1024 * 1024 ? $"{bytes / 1024.0f / 1024.0f:0.00} MB" : $"{bytes / 1024.0f:0.0} KB";
                var lines = new List<string> { $"Live Heap (snapshot took {result.Duration.TotalMilliseconds:0} ms):" };
                foreach (var row in result.Rows)
                {
                    lines.Add($"  {row.Owner} - {Size(row.Bytes)} ({row.Objects} objects)");
                    if (row.TopTypes.Count > 0)
                    {
                        lines.Add("       Top types:");
                        lines.AddRange(row.TopTypes.Select(t => $"         - {t.Type} ({Size(t.Bytes)}, {t.Objects} objects)"));
                    }
                }
                lines.Add($"  Total - {Size(result.TotalBytes)} ({result.TotalObjects} objects)");
                lines.Add("  Live objects by defining assembly. Framework types such as string, byte[] and List<T> count as shared, even when a plugin holds them.");
                logger.LogInformation("{Output}", string.Join("\n", lines));
            }
            catch (Exception e)
            {
                logger.LogError(e, "Failed to take the heap snapshot");
            }
            finally
            {
                Volatile.Write(ref heapSnapshotRunning, 0);
            }
        });
    }

    private void OnCommand( ICommandContext context )
    {
        void ShowPlayerList()
        {
            var output = string.Join("\n", [
                $"Connected players: {core.PlayerManager.PlayerCount}/{core.Engine.GlobalVars.MaxClients}",
                ..core.PlayerManager.GetAllValidPlayers().Select(player => $"{player.PlayerID}. {player.Controller?.PlayerName}{(player.IsFakeClient ? " (BOT)" : "")} (steamid={player.SteamID})")
            ]);
            logger.LogInformation("{Output}", output);
        }

        void ShowServerStatus()
        {
            var uptime = DateTime.Now - Process.GetCurrentProcess().StartTime;
            ThreadPool.GetAvailableThreads(out var availableWorkerThreads, out var availableCompletionPortThreads);
            ThreadPool.GetMaxThreads(out var maxWorkerThreads, out var maxCompletionPortThreads);
            var busyWorkerThreads = maxWorkerThreads - availableWorkerThreads;
            var processThreadCount = Process.GetCurrentProcess().Threads.Count;

            var output = string.Join("\n", [
                $"Uptime: {uptime.Days}d {uptime.Hours}h {uptime.Minutes}m {uptime.Seconds}s",
                $"Managed Heap Memory: {GC.GetTotalMemory(false) / 1024.0f / 1024.0f:0.00} MB",
                $"Process Threads: {processThreadCount}",
                $"ThreadPool Worker Threads: {busyWorkerThreads}/{maxWorkerThreads} (Busy/Max)",
                $"ThreadPool Completion Port Threads: {maxCompletionPortThreads - availableCompletionPortThreads}/{maxCompletionPortThreads} (Busy/Max)",
                $"Loaded Plugins: {pluginManager.GetPlugins().Count}",
                $"Players: {core.PlayerManager.PlayerCount}/{core.Engine.GlobalVars.MaxClients}",
                $"Map: {core.Engine.GlobalVars.MapName.Value}",
            ]);
            logger.LogInformation("{Output}", output);
        }

        void ShowVersionInfo()
        {
            var output = string.Join("\n", [
                $"SwiftlyS2 Version: {NativeEngineHelpers.GetNativeVersion()}",
                $"SwiftlyS2 Managed Version: {Assembly.GetExecutingAssembly().GetName().Version}",
                $"SwiftlyS2 Runtime Version: {Environment.Version}",
                $"SwiftlyS2 C++ Version: C++23",
                $"SwiftlyS2 .NET Version: {RuntimeInformation.FrameworkDescription}",
                $"GitHub URL: https://github.com/swiftly-solution/swiftlys2"
            ]);
            logger.LogInformation("{Output}", output);
        }

        void ShowMemoryInfo( bool detailed )
        {
            var output = string.Join("\n", [
                $"Garbage Collection Information:",
                $"  - Total Memory: {GC.GetTotalMemory(false) / 1024.0f / 1024.0f:0.00} MB",
                $"  - Is Server GC: {GCSettings.IsServerGC}",
                $"  - Max Generation: {GC.MaxGeneration}",
                ..Enumerable.Range(0, GC.MaxGeneration + 1).Select(i => $"    - Generation {i} Collection Count: {GC.CollectionCount(i)}"),
                $"  - Latency Mode: {GCSettings.LatencyMode}"
            ]);
            logger.LogInformation("{Output}", output);
            ShowAllocationInfo();
            if (detailed) ShowHeapSnapshot();
            else logger.LogInformation("Use 'sw memory --detailed' to get a live heap breakdown (pauses the server).");
        }

        void SetAllocationTracking( bool enabled )
        {
            if (enabled)
            {
                allocations.Start();
                SyncAllocations(null);
                logger.LogInformation("Allocation tracking has been enabled. Run 'sw memory' after a few seconds to see the rates.");
            }
            else
            {
                allocations.Stop();
                logger.LogInformation("Allocation tracking has been disabled.");
            }
        }

        void ShowAllocationInfo()
        {
            if (!allocations.Enabled)
            {
                logger.LogInformation("Allocation tracking is disabled. Use 'sw memory enable' to see per-plugin allocation rates.");
                return;
            }

            logger.LogInformation("Allocation tracking is enabled. Use 'sw memory disable' to turn it off.");
            var snapshot = allocations.GetSnapshot();
            if (!snapshot.Running)
            {
                logger.LogWarning("Allocation tracking is not running{Reason}.", snapshot.Error is { } e ? $": {e}" : " yet");
                return;
            }

            static string Size( double bytes ) => bytes >= 1024 * 1024 ? $"{bytes / 1024 / 1024:0.00} MB" : $"{bytes / 1024:0.0} KB";
            var loaded = pluginManager.GetPlugins().Where(p => p.Metadata != null).ToDictionary(p => p.Metadata!.Id, StringComparer.OrdinalIgnoreCase);
            var lines = new List<string> {
                $"Allocations (last {snapshot.Window.TotalSeconds:0} s, process total {Size(snapshot.ProcessBytesPerSecond)}/s):"
            };
            var number = 0;
            foreach (var owner in snapshot.Owners.OrderByDescending(o => o.IsPlugin).ThenByDescending(o => o.BytesPerSecond))
            {
                var rate = $"{Size(owner.BytesPerSecond)}/s, {Size(owner.TotalBytes)} since start ({owner.Samples} samples)";
                if (owner.IsPlugin && loaded.TryGetValue(owner.Id, out var plugin))
                {
                    var metadata = plugin.Metadata!;
                    lines.Add($"  {++number:D2} [{plugin.Status}] \"{metadata.Id}\" ({metadata.Version}) by {metadata.Author ?? "Anonymous"}: {rate}");
                    lines.Add($"       Load time: {plugin.LoadTime.TotalMilliseconds:F1} ms, Assemblies: {owner.Assemblies.Count} ({string.Join(", ", owner.Assemblies)}), Types: {owner.LoadedTypes}");
                }
                else
                {
                    lines.Add($"  -- {owner.Id}: {rate}");
                }
                if (owner.TopTypes.Count > 0)
                {
                    lines.Add("       Top types:");
                    lines.AddRange(owner.TopTypes.Select(t => $"         - {t.Type} ({Size(t.Bytes)})"));
                }
            }
            lines.Add("  Allocation rate by defining assembly, sampled once per ~100 KB. It is not retained memory: framework types such as string, byte[] and List<T> count as shared.");
            logger.LogInformation("{Output}", string.Join("\n", lines));
        }
        void ShowCredits()
        {
            var output = string.Join("\n", [
                "SwiftlyS2 was created and developed by Swiftly Solution SRL and the contributors.",
                "SwiftlyS2 is licensed under the GNU General Public License v3.0 or later.",
                "Website: https://swiftlys2.net/",
                "GitHub: https://github.com/swiftly-solution/swiftlys2"
            ]);
            logger.LogInformation("{Output}", output);
        }

        bool RequireConsoleAccess()
        {
            if (context.IsSentByPlayer)
            {
                context.Reply("This command can only be executed from the server console.");
                return false;
            }
            return true;
        }

        try
        {
            if (context.IsSentByPlayer)
            {
                return;
            }

            var args = context.Args;
            if (args.Length == 0)
            {
                ShowHelp(context);
                return;
            }

            switch (args[0].Trim().ToLower())
            {
                case "help":
                    ShowHelp(context);
                    break;
                case "credits":
                    ShowCredits();
                    break;
                case "list":
                    ShowPlayerList();
                    break;
                case "status":
                    ShowServerStatus();
                    break;
                case "version":
                    ShowVersionInfo();
                    break;
                case "memory" when RequireConsoleAccess():
                    switch (args.Length > 1 ? args[1].Trim().ToLower() : string.Empty)
                    {
                        case "enable":
                            SetAllocationTracking(true);
                            break;
                        case "disable":
                            SetAllocationTracking(false);
                            break;
                        default:
                            ShowMemoryInfo(args.Skip(1).Contains("--detailed", StringComparer.OrdinalIgnoreCase));
                            break;
                    }
                    break;
                case "plugins" when RequireConsoleAccess():
                    PluginCommand(context);
                    break;
                case "ext" when RequireConsoleAccess():
                    ExtensionCommand(context);
                    break;
                case "profiler" when RequireConsoleAccess():
                    ProfilerCommand(context);
                    break;
                case "confilter" when RequireConsoleAccess():
                    ConfilterCommand(context);
                    break;
                case "translations" when RequireConsoleAccess():
                    TranslationsCommand(context);
                    break;
                case "cmds" when RequireConsoleAccess():
                    CommandsCommand(context);
                    break;
                default:
                    ShowHelp(context);
                    break;
            }
        }
        catch (Exception e)
        {
            logger.LogError(e, "Failed to execute command");
        }
    }

    private void ShowHelp( ICommandContext context )
    {
        var rows = new List<(string Command, string Description)> {
            ("credits", "List Swiftly credits"),
            ("help", "Show the help for Swiftly Commands"),
            ("list", "Show the list of online players"),
            ("status", "Show the status of the server")
        };
        if (!context.IsSentByPlayer)
        {
            rows.AddRange([
                ("cmds [page]", "List all plugin commands (paginated, 20 per page)"),
                ("confilter", "Console Filter Menu"),
                ("plugins", "Plugin Management Menu"),
                ("ext", "Extension Management Menu"),
                ("memory [enable|disable|--detailed]", "Show GC info. enable/disable toggles per-plugin allocation tracking (off by default). --detailed adds a live heap breakdown (pauses the server)"),
                ("profiler", "Profiler Menu"),
                ("translations", "Translations Menu")
            ]);
        }
        rows.Add(("version", "Display Swiftly version"));
        logger.LogInformation("{Output}", FormatMenu("SwiftlyS2 Commands:", rows));
    }

    private static string FormatMenu( string title, IEnumerable<(string Command, string Description)> rows )
    {
        var list = rows.ToList();
        var width = list.Select(r => r.Command.Length).DefaultIfEmpty(0).Max();
        return string.Join("\n", [title, .. list.Select(r => $"  {r.Command.PadRight(width)} - {r.Description}")]);
    }

    private void TranslationsCommand( ICommandContext context )
    {
        void ShowTranslationsHelp()
        {
            logger.LogInformation("{Output}", FormatMenu("Translations Menu:", [("reload", "Reload all translations")]));
        }

        void ReloadTranslations()
        {
            pluginManager.RegenerateTranslations();

            logger.LogInformation("Succesfully reloaded the translations");
        }

        var args = context.Args;
        if (args.Length == 1)
        {
            ShowTranslationsHelp();
            return;
        }

        switch (args[1].Trim().ToLower())
        {
            case "reload":
                ReloadTranslations();
                break;
            default:
                logger.LogWarning("Unknown command");
                break;
        }
    }

    private void ConfilterCommand( ICommandContext context )
    {
        void ShowConfilterHelp()
        {
            logger.LogInformation("{Output}", FormatMenu("Console Filter Menu:", [
                ("enable", "Enable console filtering"),
                ("disable", "Disable console filtering"),
                ("status", "Show the status of the console filter"),
                ("reload", "Reload console filter configuration")
            ]));
        }

        void EnableFilter()
        {
            if (!core.ConsoleOutput.IsFilterEnabled())
            {
                core.ConsoleOutput.ToggleFilter();
            }
            logger.LogInformation("Console filtering has been enabled.");
        }

        void DisableFilter()
        {
            if (core.ConsoleOutput.IsFilterEnabled())
            {
                core.ConsoleOutput.ToggleFilter();
            }
            logger.LogInformation("Console filtering has been disabled.");
        }

        void ShowFilterStatus()
        {
            var status = core.ConsoleOutput.IsFilterEnabled() ? "enabled" : "disabled";
            var output = string.Join("\n", [
                $"Console filtering is currently {status}.",
                "Below are some statistics for the filtering process:",
                core.ConsoleOutput.GetCounterText()
            ]);
            logger.LogInformation("{Output}", output);
        }

        void ReloadFilter()
        {
            core.ConsoleOutput.ReloadFilterConfiguration();
            logger.LogInformation("Console filter configuration reloaded.");
        }

        var args = context.Args;
        if (args.Length == 1)
        {
            ShowConfilterHelp();
            return;
        }

        switch (args[1].Trim().ToLower())
        {
            case "enable":
                EnableFilter();
                break;
            case "disable":
                DisableFilter();
                break;
            case "status":
                ShowFilterStatus();
                break;
            case "reload":
                ReloadFilter();
                break;
            default:
                logger.LogWarning("Unknown command");
                break;
        }
    }

    private void ProfilerCommand( ICommandContext context )
    {
        var args = context.Args;
        if (args.Length == 1)
        {
            logger.LogInformation("{Output}", FormatMenu("Profiler Menu:", [
                ("enable", "Start recording with the native tracer"),
                ("disable", "Stop recording (recorded events are discarded)"),
                ("status", "Show the status of the profiler"),
                ("save", "Save the recorded events.")
            ]));
            return;
        }

        var subCommand = args[1].Trim().ToLower();
        if (GlobalState.ProfilerLevel < 0)
        {
            if (subCommand == "status")
            {
                logger.LogInformation("Profiler is completely disabled (ProfilerLevel = {Level} in core.jsonc).", GlobalState.ProfilerLevel);
            }
            else if (subCommand is "enable" or "disable" or "save")
            {
                logger.LogWarning("The profiler is completely disabled because ProfilerLevel is set to {Level} in core.jsonc. Set ProfilerLevel to 0 (or 1) and restart the server to use it.", GlobalState.ProfilerLevel);
            }
            else
            {
                logger.LogWarning("Unknown command");
            }
            return;
        }

        switch (subCommand)
        {
            case "enable":
                NativeTracer.StartProfiling();
                profiling = true;
                logger.LogInformation("The profiler has been enabled.");
                break;
            case "disable":
                NativeTracer.StopProfiling();
                profiling = false;
                logger.LogInformation("The profiler has been disabled.");
                break;
            //case "objects":
            //    var value = args.Length > 2 ? args[2].Trim().ToLower() : "";
            //    if (value is not ("on" or "off"))
            //    {
            //        logger.LogWarning("Usage: profiler objects <on|off>");
            //        break;
            //    }
            //    NativeTracer.SetObjectTracking(value == "on");
            //    logger.LogInformation("Object tracking is now {State}.", NativeTracer.IsObjectTracking() ? "on" : "off");
            //    break;
            case "status":
                logger.LogInformation("Profiler is currently {Status}.", profiling ? "enabled" : "disabled");
                break;
            case "save":
                if (!profiling)
                {
                    logger.LogWarning("The profiler is disabled, run 'sw profiler enable' first.");
                    break;
                }
                var dir = Path.Combine(RootDirService.GetRoot(), "profilers", Guid.NewGuid().ToString());
                _ = Directory.CreateDirectory(dir);
                var file = Path.Combine(dir, $"{DateTime.UtcNow:yyyyMMdd_HHmmss}.pb");
                _ = Task.Run(() =>
                {
                    logger.LogInformation("Saving profiler data...");
                    if (NativeTracer.SaveProfile(file))
                        logger.LogInformation("Profiler data has been saved to {FilePath}.\nAnalyze it using https://devtools.swiftlys2.net", file);
                    else
                        logger.LogError("Failed to save profiler data to {FilePath}.", file);
                });
                break;
            default:
                logger.LogWarning("Unknown command");
                break;
        }
    }

    private void PluginCommand( ICommandContext context )
    {
        void ShowPluginList( int page, bool details )
        {
            const int pageSize = 20;

            if (page < 1) page = 1;

            var allPlugins = pluginManager.GetPlugins()
                .OrderBy(p => p.Metadata?.Id ?? (p.PluginDirectory is { } d ? Path.GetFileName(d) : string.Empty), StringComparer.OrdinalIgnoreCase)
                .ThenBy(p => p.PluginDirectory ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                .ToList();
            var totalPages = (int)Math.Ceiling(allPlugins.Count / (double)pageSize);
            if (totalPages == 0) totalPages = 1;

            if (page > totalPages)
            {
                logger.LogWarning("Page {Page} out of range. Total pages: {Total}", page, totalPages);
                return;
            }

            var pagePlugins = allPlugins.Skip((page - 1) * pageSize).Take(pageSize);

            var lines = new List<string> { $"Plugins (page {page}/{totalPages}, {allPlugins.Count} total):" };
            var number = (page - 1) * pageSize;
            foreach (var plugin in pagePlugins)
            {
                var metadata = plugin.Metadata;
                var version = metadata?.Version is { } v ? $" ({v})" : string.Empty;
                lines.Add($"  {++number:D2} [{GetColoredStatus(plugin.Status)}] \"{metadata?.Id ?? "<Unknown>"}\"{version} by {metadata?.Author ?? "Anonymous"}");
                if (details)
                {
                    var location = plugin.PluginDirectory is { } dir ? Path.Join("(swRoot)", Path.GetRelativePath(RootDirService.GetRoot(), dir)) : string.Empty;
                    lines.Add($"       Location: {location}");
                    lines.Add($"       Name: {metadata?.Name ?? "<Unknown>"}");
                    lines.Add($"       Description: {metadata?.Description ?? string.Empty}");
                    lines.Add($"       Website: {(string.IsNullOrWhiteSpace(metadata?.Website) ? "-" : metadata.Website)}");
                    lines.Add($"       Minimum API version: {metadata?.MinimumAPIVersion ?? "-"}");
                }
            }
            logger.LogInformation("{Output}", string.Join("\n", lines));

            if (page < totalPages)
            {
                logger.LogInformation("Use 'sw plugins list {Next}{Details}' to see the next page.", page + 1, details ? " --details" : string.Empty);
            }

            var loadErrors = pluginManager.GetPluginLoadErrors();
            if (loadErrors.Count > 0)
            {
                Console.WriteLine("\n");
                var errorString = "Plugin Load Errors:";
                foreach (var error in loadErrors)
                {
                    errorString += $"\n  {error.Key}: {error.Value}";
                }
                logger.LogWarning(errorString);
            }
        }

        void ShowPluginInfo( string query )
        {
            var plugin = pluginManager.GetPlugins().FirstOrDefault(p =>
                string.Equals(p.Metadata?.Id, query, StringComparison.OrdinalIgnoreCase) ||
                (p.PluginDirectory is { } dir && string.Equals(Path.GetFileName(dir), query, StringComparison.OrdinalIgnoreCase)));

            if (plugin is null)
            {
                logger.LogWarning("Plugin not found: {Query}", query);
                return;
            }

            var metadata = plugin.Metadata;
            var output = FormatMenu("Plugin Info:", [
                ("Status", GetColoredStatus(plugin.Status)),
                ("Id", metadata?.Id ?? "<Unknown>"),
                ("Name", metadata?.Name ?? "<Unknown>"),
                ("Version", metadata?.Version ?? "<Unknown>"),
                ("Author", metadata?.Author ?? "Anonymous"),
                ("Description", metadata?.Description ?? string.Empty),
                ("Website", string.IsNullOrWhiteSpace(metadata?.Website) ? "-" : metadata.Website),
                ("Minimum API version", metadata?.MinimumAPIVersion ?? "-"),
                ("Location", plugin.PluginDirectory is { } pluginDir ? Path.Join("(swRoot)", Path.GetRelativePath(RootDirService.GetRoot(), pluginDir)) : string.Empty)
            ]);
            logger.LogInformation("{Output}", output);
        }

        void ShowPluginHelp()
        {
            logger.LogInformation("{Output}", FormatMenu("Plugin Management Menu:", [
                ("list [page] [--details]", "List all plugins (paginated, 20 per page)"),
                ("info <id|dllName>", "Show full metadata of a plugin"),
                ("load", "Load a plugin"),
                ("unload", "Unload a plugin"),
                ("reload", "Reload a plugin")
            ]));
        }

        bool ValidatePluginId( string[] args, string command, string usage )
        {
            if (args.Length >= 3)
            {
                return true;
            }
            logger.LogWarning("Usage: sw plugins {Command} {Usage}", command, usage);
            return false;
        }

        PluginContext? FindLoadedPlugin( string dllName )
        {
            var dir = pluginManager.FindPluginDirectoryByDllName(dllName);
            return pluginManager.GetPlugins().FirstOrDefault(p =>
                p.Status == PluginStatus.Loaded && string.Equals(p.PluginDirectory, dir, StringComparison.OrdinalIgnoreCase));
        }

        string GetColoredStatus( PluginStatus? status ) => status switch {
            // PluginStatus.Loaded => "[green]Loaded[/]",
            // PluginStatus.Error => "[red]Error[/]",
            // PluginStatus.Loading => "[yellow]Loading[/]",
            // PluginStatus.Unloaded => "[grey]Unloaded[/]",
            // _ => "[grey]Unknown[/]"
            PluginStatus.Loaded => "Loaded",
            PluginStatus.Error => "Error",
            PluginStatus.Loading => "Loading",
            PluginStatus.Unloaded => "Unloaded",
            PluginStatus.Indeterminate => "Indeterminate",
            _ => "Unknown"
        };

        var args = context.Args;
        if (args.Length == 1)
        {
            ShowPluginHelp();
            return;
        }

        switch (args[1].Trim().ToLower())
        {
            case "list":
                var listPage = args.Skip(2).Select(a => int.TryParse(a, out var n) ? n : (int?)null).FirstOrDefault(n => n.HasValue) ?? 1;
                ShowPluginList(listPage, args.Skip(2).Contains("--details", StringComparer.OrdinalIgnoreCase));
                break;
            case "info":
                if (ValidatePluginId(args, "info", "<id|dllName>"))
                {
                    ShowPluginInfo(args[2]);
                }
                break;
            case "load":
                if (ValidatePluginId(args, "load", "<dllName>"))
                {
                    Console.WriteLine("\n");
                    if (pluginManager.GetPluginStatusByDllName(args[2]) == PluginStatus.Loaded)
                    {
                        logger.LogWarning("Plugin is already loaded: {Format}", args[2]);
                        Console.WriteLine("\n");
                        break;
                    }

                    if (pluginManager.LoadPluginByDllName(args[2], true))
                    {
                        logger.LogInformation("Loaded plugin: {Format} ({LoadTimeMs:F1} ms)", args[2], FindLoadedPlugin(args[2])?.LoadTime.TotalMilliseconds ?? 0);
                    }
                    else
                    {
                        logger.LogWarning("Failed to load plugin: {Format}", args[2]);
                    }
                    Console.WriteLine("\n");
                }
                break;
            case "unload":
                if (ValidatePluginId(args, "unload", "<dllName>"))
                {
                    Console.WriteLine("\n");
                    var unloading = FindLoadedPlugin(args[2]);
                    if (pluginManager.UnloadPluginByDllName(args[2], true))
                    {
                        logger.LogInformation("Unloaded plugin: {Format} ({UnloadTimeMs:F1} ms)", args[2], unloading?.UnloadTime.TotalMilliseconds ?? 0);
                    }
                    else
                    {
                        logger.LogWarning("Failed to unload plugin: {Format}", args[2]);
                    }
                    Console.WriteLine("\n");
                }
                break;
            case "reload":
                if (ValidatePluginId(args, "reload", "<dllName>"))
                {
                    Console.WriteLine("\n");
                    var reloading = FindLoadedPlugin(args[2]);
                    if (pluginManager.ReloadPluginByDllName(args[2], true))
                    {
                        logger.LogInformation("Reloaded plugin: {Format} (unload {UnloadTimeMs:F1} ms, load {LoadTimeMs:F1} ms)", args[2],
                            reloading?.UnloadTime.TotalMilliseconds ?? 0, FindLoadedPlugin(args[2])?.LoadTime.TotalMilliseconds ?? 0);
                    }
                    else
                    {
                        logger.LogWarning("Failed to reload plugin: {Format}", args[2]);
                    }
                    Console.WriteLine("\n");
                }
                break;
            default:
                logger.LogWarning("Unknown command");
                break;
        }
    }

    private sealed record ExtensionInfo(
        [property: JsonPropertyName("id")] string Id,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("version")] string Version,
        [property: JsonPropertyName("author")] string Author,
        [property: JsonPropertyName("description")] string Description,
        [property: JsonPropertyName("path")] string Path,
        [property: JsonPropertyName("initialized")] bool Initialized );

    private void ExtensionCommand( ICommandContext context )
    {
        void ShowExtensionList()
        {
            var extensions = JsonSerializer.Deserialize<List<ExtensionInfo>>(NativeExtensions.GetExtensions()) ?? [];

            var lines = new List<string> { $"Extensions ({extensions.Count} total):" };
            var number = 0;
            foreach (var ext in extensions)
            {
                lines.Add($"  {++number:D2} [{(ext.Initialized ? "Loaded" : "Uninitialized")}] \"{ext.Id}\" {ext.Name} ({ext.Version}) by {ext.Author}");
                lines.Add($"       Location: {Path.Join("(swRoot)", Path.GetRelativePath(RootDirService.GetRoot(), ext.Path))}");
            }
            logger.LogInformation("{Output}", string.Join("\n", lines));
        }

        void ShowExtensionHelp()
        {
            logger.LogInformation("{Output}", FormatMenu("Extension Management Menu:", [
                ("list", "List all loaded extensions"),
                ("load <id>", "Load an extension from extensions/<id>/"),
                ("unload <id>", "Unload an extension")
            ]));
        }

        bool ValidateExtensionId( string[] args, string command )
        {
            if (args.Length >= 3)
            {
                return true;
            }
            logger.LogWarning("Usage: sw ext {Command} <id>", command);
            return false;
        }

        var args = context.Args;
        if (args.Length == 1)
        {
            ShowExtensionHelp();
            return;
        }

        switch (args[1].Trim().ToLower())
        {
            case "list":
                ShowExtensionList();
                break;
            case "load":
                if (ValidateExtensionId(args, "load"))
                {
                    if (core.Extension.Load(args[2]))
                    {
                        logger.LogInformation("Loaded extension: {Id}", args[2]);
                    }
                    else
                    {
                        logger.LogWarning("Failed to load extension: {Id}", args[2]);
                    }
                }
                break;
            case "unload":
                if (ValidateExtensionId(args, "unload"))
                {
                    if (core.Extension.Unload(args[2]))
                    {
                        logger.LogInformation("Unloaded extension: {Id}", args[2]);
                    }
                    else
                    {
                        logger.LogWarning("Failed to unload extension: {Id}", args[2]);
                    }
                }
                break;
            default:
                logger.LogWarning("Unknown command");
                break;
        }
    }

    private void CommandsCommand( ICommandContext context )
    {
        const int pageSize = 20;

        var args = context.Args;
        var page = 1;

        if (args.Length >= 2 && int.TryParse(args[1], out var parsedPage))
        {
            page = parsedPage;
        }

        if (page < 1)
        {
            page = 1;
        }

        var commandsByPlugin = core.Command.GetAllCommandsByPlugin();

        if (commandsByPlugin.Count == 0)
        {
            logger.LogInformation("No commands registered.");
            return;
        }

        var aliasesByCommand = CommandDispatcher.GetAliases()
            .GroupBy(target => target.CommandKey, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.OrderBy(target => target.Alias, StringComparer.OrdinalIgnoreCase).Select(target => (target.Alias, target.RegisterRaw)).ToList(), StringComparer.OrdinalIgnoreCase);

        var allRows = commandsByPlugin
            .OrderBy(x => x.Key)
            .SelectMany(pluginEntry => pluginEntry.Value
                .OrderBy(x => x.CommandName)
                .Select(cmd => (
                    Plugin: pluginEntry.Key,
                    cmd.CommandName,
                    cmd.HelpText,
                    cmd.Permission,
                    cmd.RegisterRaw,
                    Aliases: aliasesByCommand.TryGetValue(CommandDispatcher.NormalizeName(cmd.CommandName, cmd.RegisterRaw), out var aliases) ? aliases : [])))
            .ToList();

        var totalPages = (int)Math.Ceiling(allRows.Count / (double)pageSize);
        if (totalPages == 0) totalPages = 1;

        if (page > totalPages)
        {
            logger.LogWarning("Page {Page} out of range. Total pages: {Total}", page, totalPages);
            return;
        }

        var pageRows = allRows.Skip((page - 1) * pageSize).Take(pageSize);

        var lines = new List<string> { $"Commands (page {page}/{totalPages}, {allRows.Count} total):" };
        var number = (page - 1) * pageSize;
        foreach (var (plugin, commandName, helpText, permission, registerRaw, aliases) in pageRows)
        {
            var aliasText = aliases.Count == 0 ? "(none)" : string.Join(", ", aliases.Select(alias => $"{alias.Alias}{(alias.RegisterRaw ? " (raw)" : "")}"));
            lines.Add($"  {++number:D2} [{plugin}] {commandName} - {helpText}");
            lines.Add($"       Raw: {(registerRaw ? "yes" : "no")}, Aliases: {aliasText}, Permission: {(string.IsNullOrWhiteSpace(permission) ? "(none)" : permission)}");
        }
        logger.LogInformation("{Output}", string.Join("\n", lines));

        if (page < totalPages)
        {
            logger.LogInformation("Use 'sw cmds {Next}' to see the next page.", page + 1);
        }
    }
}
