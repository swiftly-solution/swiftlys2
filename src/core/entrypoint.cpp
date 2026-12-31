/************************************************************************************************
 *  SwiftlyS2 is a scripting framework for Source2-based games.
 *  Copyright (C) 2023-2026 Swiftly Solution SRL via Sava Andrei-Sebastian and it's contributors
 *
 *  This program is free software: you can redistribute it and/or modify
 *  it under the terms of the GNU General Public License as published by
 *  the Free Software Foundation, either version 3 of the License, or
 *  (at your option) any later version.
 *
 *  This program is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 *  GNU General Public License for more details.
 *
 *  You should have received a copy of the GNU General Public License
 *  along with this program.  If not, see <https://www.gnu.org/licenses/>.
 ************************************************************************************************/

#include "entrypoint.h"
#include <entities/blocked_transmit.h>
#include <entities/player_hooks.h>
#include <entities/entitysystem.h>
#include <players/manager.h>
#include <console/colors.h>
#include <gameevents/gameevents.h>
#include <platform/dynlib.h>
#include "managed/host/strconv.h"

#include <context/context.h>
#include <core/interfaces/interfaces.h>
#include <netmessages/netmessages.h>
#include <crashreporter/crashreporter.h>
#include <configuration/configuration.h>
#include <extension/host.h>
#include <filesystem/filesystem.h>
#include <memory/hooks/manager.h>
#include <scripting/scripting.h>
#include <platform/platform.h>
#include <profiler/profiler.h>
#include <tools/string.h>

#include <core/managed/host/host.h>

#include <engine/coreevents/coreevents.h>
#include <engine/fixes/entrypoint.h>
#include <gamesystem/gamesystem.h>
#include <events/event_manager.h>

#include <memory/hooks/vfunction.h>

#include <console/consolelogger.h>
#include <loggingsystem/loggingsystem.h>

#include <crashreporter/tracer.h>
#include <public/engine2/igameeventsystem.h>
#include <public/engine2/ivengineserver2.h>
#include <public/tier0/convar.h>
#include <public/tier0/icommandline.h>
#include <public/tier0/icvar.h>
#include <public/tier0/keyvalues.h>
#include <public/tier0/utlstringtoken.h>

#include <events/events.h>

#include <format>
#include <mutex>
#include <thread>

SwiftlyCore g_SwiftlyCore;
GlobalState g_GlobalState{};
std::thread::id g_mainThreadId;

bool SwiftlyCore::Load(BridgeKind_t kind)
{
    PROFILE_FUNCTION();

    auto& context = Context::GetContext();
    g_mainThreadId = std::this_thread::get_id();

    g_ExtensionEvent.SetMainThread(g_mainThreadId);
    g_ExtensionEvent.SetHooks({
        .addConVarValueChanged = [](std::function<void(const char*, int, const char*, const char*)> callback) { return g_ConvarManager.AddGlobalChangeListener(std::move(callback)); },
        .removeConVarValueChanged = [](uint64_t id) { g_ConvarManager.RemoveGlobalChangeListener(id); },
        .addConVarCreated = [](std::function<void(const char*)> callback) { return g_ConvarManager.AddConvarCreatedListener(std::move(callback)); },
        .removeConVarCreated = [](uint64_t id) { g_ConvarManager.RemoveConvarCreatedListener(id); },
        .addConCommandCreated = [](std::function<void(const char*)> callback) { return g_ConvarManager.AddConCommandCreatedListener(std::move(callback)); },
        .removeConCommandCreated = [](uint64_t id) { g_ConvarManager.RemoveConCommandCreatedListener(id); },
        .addConsoleOutput = [](std::function<void(const std::string&)> callback) { return CConsoleOutput::GetConsoleOutput().AddConsoleListener(std::move(callback)); },
        .removeConsoleOutput = [](uint64_t id) { CConsoleOutput::GetConsoleOutput().RemoveConsoleListener(id); },
        .requestButtonSync = [] { CPlayerManager::GetPlayerManager().RequestButtonSync(); },
    });
    m_iKind = kind;

    SetupConsoleColors();

    const char* customLogPath = CommandLine()->ParmValue(CUtlStringToken("-sw_logpath"), nullptr);
    m_sLogPath = (customLogPath && *customLogPath) ? Filesystem::ToDirectoryPath(customLogPath) : context.GetCorePath() / "logs" / "";

    CrashReporter::GetCrashReporter().Init();

    context.LoadInterfaces();

#ifdef _WIN32
    const auto libServerPath = Filesystem::GetFilesystem().GetAbsolutePath("bin/win64/server.dll");
    const auto libEnginePath = (Filesystem::FromUtf8(Plat_GetGameDirectory()) / "bin" / "win64" / "engine2.dll").make_preferred();
    context.GetS2BinLib()->SetModuleBaseFromPointer("server", load_library(libServerPath.c_str()));
    context.GetS2BinLib()->SetModuleBaseFromPointer("engine2", load_library(libEnginePath.c_str()));
#endif

    SetGlobalCvarObject(context.GetCvar());
    ConVar_Register(CVarFlags::RELEASE | CVarFlags::SERVER_CAN_EXECUTE | CVarFlags::CLIENT_CAN_EXECUTE | CVarFlags::GAMEDLL, nullptr, nullptr);

    const char* logLevel = CommandLine()->ParmValue(CUtlStringToken("-sw_loglevel"));
    if (logLevel)
        LoggingSystem::SetMinLevel(logLevel);

    const char* hideLogInConsole = CommandLine()->ParmValue(CUtlStringToken("-sw_hide_logs_in_console"));

    if (context.GetCurrentGame() == "unknown")
    {
        if (context.GetGameEngine())
            LoggingSystem::GetLoggingSystem().Error("Entrypoint", std::format("Unknown game detected. App ID: {}", context.GetGameEngine()->GetAppID()));
        else
            LoggingSystem::GetLoggingSystem().Error("Entrypoint", "Unknown game detected. No engine interface available.");

        return false;
    }

    Configuration::GetConfiguration().InitializeExamples();
    if (!Configuration::GetConfiguration().Load())
    {
        LoggingSystem::GetLoggingSystem().Error("Entrypoint", "Couldn't load the core configuration.");
        return false;
    }

    const int profilerLevel = Configuration::GetConfiguration().GetValueOr<int>("core.ProfilerLevel", 0);
    if (profilerLevel >= 0)
        InitializeTraceAPI(context.GetCorePath());

    GameDataManager::GetGameDataManager().GetOffsets().Load(context.GetCurrentGame());
    GameDataManager::GetGameDataManager().GetSignatures().Load(context.GetCurrentGame());
    GameDataManager::GetGameDataManager().GetPatches().Load(context.GetCurrentGame());

    CSDKSchema::GetSDKSchema().Load();

    std::set<std::string> patches;
    Strings::ExplodeToSet(Configuration::GetConfiguration().GetValueOr<std::string>("core.PatchesToPerform", ""), " ", patches);
    for (const auto& patch : patches)
    {
        if (GameDataManager::GetGameDataManager().GetPatches().Exists(patch))
        {
            GameDataManager::GetGameDataManager().GetPatches().Apply(patch);
            LoggingSystem::GetLoggingSystem().Info("Patching", std::format("Applied patch: {}\n", patch));
        }
        else
        {
            LoggingSystem::GetLoggingSystem().Warning("Patching", std::format("Couldn't find patch: {}\n", patch));
        }
    }

    if (GameDataManager::GetGameDataManager().GetPatches().Exists("SetSchemaHammerUniqueId"))
    {
        GameDataManager::GetGameDataManager().GetPatches().Apply("SetSchemaHammerUniqueId");
        LoggingSystem::GetLoggingSystem().Info("Patching", "Applied patch: SetSchemaHammerUniqueId\n");
    }
    else
    {
        LoggingSystem::GetLoggingSystem().Warning("Patching", "Couldn't find patch: SetSchemaHammerUniqueId\n");
    }

    CNetMessages::GetNetMessages().SetListenEventsHandler([](int playerid, CBitVector<8192>& eventIDs)
    {
        if (auto* player = CPlayerManager::GetPlayerManager().GetPlayer(playerid))
            player->SetListeningGameEvents(eventIDs);
    });

    GetEntityPlayerHooks().findBlockedTransmitInfo = [](int slot) -> BlockedTransmitInfo*
    {
        auto* player = CPlayerManager::GetPlayerManager().GetPlayer(slot);
        return player ? &player->GetBlockedTransmittingBits() : nullptr;
    };
    GetEntityPlayerHooks().getPlayerCap = [] { return CPlayerManager::GetPlayerManager().GetPlayerCap(); };
    GetEntityPlayerHooks().cleanupStaleFakePlayers = [] { CPlayerManager::GetPlayerManager().CleanupStaleFakePlayers(); };

    HooksManager::GetHooksManager().Initialize();

    CConsoleOutput::GetConsoleOutput().Initialize();
    ConsoleLogger::GetConsoleLogger().Initialize();

    if (Configuration::GetConfiguration().GetValueOr("core.ConsoleFilter", false))
        CConsoleOutput::GetConsoleOutput().ToggleFilter();

    g_ConvarManager.Initialize();

    CEventManager::GetEventManager().Initialize();

    if (!InitGameSystem())
    {
        LoggingSystem::GetLoggingSystem().Error("Game System", "Couldn't initialize the Game System.\n");
        return false;
    }

    CPlayerManager::GetPlayerManager().Initialize();

    StartFixes();

    const auto coreRoot = Filesystem::GetFilesystem().GetAbsolutePath(context.GetCorePath());
    g_ExtensionHost.LoadExtensions(coreRoot);

    if (!InitializeHostFXR(coreRoot))
    {
        CrashReporter::GetCrashReporter().ReportPreventionIncident("Managed", std::format("Couldn't initialize the .NET runtime. Make sure you installed `swiftlys2-{}-{}-with-runtimes.zip`.", WIN_LINUX("windows", "linux"), context.GetVersion()));
        return true;
    }

    bool managedLogEnabled = Configuration::GetConfiguration().GetValueOr("core.ConsoleLogger.ManagedEnable", true);
    int managedLogInterval = Configuration::GetConfiguration().GetValueOr<int>("core.ConsoleLogger.WriteIntervalMs", 2000);

    std::string hide = hideLogInConsole ? hideLogInConsole : "";
    Strings::ToUpper(hide);
    static std::string s_logPath;
    s_logPath = Filesystem::ToUtf8(Filesystem::GetFilesystem().GetAbsolutePath(m_sLogPath));

    g_GlobalState.logPath = s_logPath.c_str();
    g_GlobalState.logLevel = logLevel;
    g_GlobalState.hideLogInConsole = (hide == "1" || hide == "TRUE" || hide == "YES");
    g_GlobalState.managedLogEnabled = managedLogEnabled;
    g_GlobalState.managedLogIntervalMs = managedLogInterval;

    static std::string s_pluginLoadOrder;
    static std::string s_serverLanguage;
    s_pluginLoadOrder = Configuration::GetConfiguration().GetValueOr<std::string>("core.PluginLoadOrder", "");
    s_serverLanguage = Configuration::GetConfiguration().GetValueOr<std::string>("core.Language", "en");

    g_GlobalState.profilerLevel = profilerLevel;
    g_GlobalState.pluginManualLoadState = Configuration::GetConfiguration().GetValueOr<bool>("core.ManualLoadPlugins", false);
    g_GlobalState.pluginLoadOrder = s_pluginLoadOrder.c_str();
    g_GlobalState.serverLanguage = s_serverLanguage.c_str();
    std::string game = context.GetCurrentGame();
    Strings::ToUpper(game);
    g_GlobalState.followingServerGuidelines = Configuration::GetConfiguration().GetValueOr<bool>(std::format("core.Follow{}ServerGuidelines", game).c_str(), true);
    g_GlobalState.usePlayerLanguage = Configuration::GetConfiguration().GetValueOr<bool>("core.UsePlayerLanguage", true);
    g_GlobalState.useAutoHotReload = Configuration::GetConfiguration().GetValueOr<bool>("core.AutoHotReload", true);
    g_GlobalState.steamAuthMode = Configuration::GetConfiguration().GetValueOr<std::string>("core.SteamAuth.Mode", "flexible") == "strict" ? SteamAuthMode::Strict : SteamAuthMode::Flexible;
    g_GlobalState.s2BinLib = context.GetS2BinLib();

    static std::string s_gameDirectoryPath;
    static std::string s_currentGame;
    static std::string s_nativeVersion;
    s_gameDirectoryPath = Plat_GetGameDirectory();
    s_currentGame = context.GetCurrentGame();
    s_nativeVersion = context.GetVersion();

    g_GlobalState.gameDirectoryPath = s_gameDirectoryPath.c_str();
    g_GlobalState.currentGame = s_currentGame.c_str();
    g_GlobalState.nativeVersion = s_nativeVersion.c_str();

    if (!InitializeDotNetAPI(g_ScriptingAPI.GetNativeFunctions(), g_ScriptingAPI.GetNativeFunctionsCount()))
    {
        CrashReporter::GetCrashReporter().ReportPreventionIncident("Managed", "Couldn't initialize the .NET scripting API.");
        return true;
    }

    return true;
}

bool SwiftlyCore::Unload()
{
    PROFILE_FUNCTION();

    ShutdownDotNetAPI();

    g_ExtensionHost.UnloadExtensions();
    g_ExtensionEvent.Shutdown();
    ShutdownCoreEvents();
    HooksManager::GetHooksManager().Shutdown();
    CPlayerManager::GetPlayerManager().Shutdown();
    CEntSystem::GetEntSystem().Shutdown();
    g_ServerCommands.Shutdown();
    g_ConvarManager.Shutdown();

    ConsoleLogger::GetConsoleLogger().Shutdown();
    CConsoleOutput::GetConsoleOutput().Shutdown();
    CrashReporter::GetCrashReporter().Shutdown();

    return true;
}
