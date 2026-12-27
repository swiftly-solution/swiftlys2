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
#include "console/colors.h"
#include "managed/host/dynlib.h"
#include "managed/host/strconv.h"

#include <core/interfaces/interfaces.h>
#include <extension/host.h>
#include <memory/hooks/manager.h>
#include <scripting/scripting.h>
#include <shared/plat.h>
#include <shared/profiler.h>
#include <shared/string.h>

#include <core/managed/host/host.h>

#include <engine/coreevents/coreevents.h>
#include <engine/fixes/entrypoint.h>
#include <engine/gamesystem/gamesystem.h>
#include <extension/impl/event/event_manager.h>

#include <memory/hooks/vfunction.h>

#include <monitor/consolelogger/consolelogger.h>
#include <monitor/logger/logger.h>

#include <monitor/crashreporter/tracer.h>
#include <public/engine2/igameeventsystem.h>
#include <public/engine2/ivengineserver2.h>
#include <public/tier0/convar.h>
#include <public/tier0/icommandline.h>
#include <public/tier0/icvar.h>
#include <public/tier0/keyvalues.h>
#include <public/tier0/utlstringtoken.h>

#include <scripting/engine/events.h>

#include <format>
#include <mutex>
#include <thread>

SwiftlyCore g_SwiftlyCore;
GlobalState g_GlobalState{};
std::thread::id g_mainThreadId;

static CreateIFaceFn g_pServerFactory = nullptr;
static CreateIFaceFn g_pEngineFactory = nullptr;

static constexpr std::string_view kPathSeparator = WIN_LINUX("\\", "/");
static constexpr std::string_view kDefaultCorePath = WIN_LINUX("addons\\swiftlys2", "addons/swiftlys2");

static std::string NormalizeRelativePath(std::string path)
{
    path = replace(std::move(path), WIN_LINUX("/", "\\"), kPathSeparator);
    while (path.size() > 1 && path.ends_with(kPathSeparator))
        path.pop_back();

    return path;
}

static void EnsureTrailingSeparator(std::string& path)
{
    if (!path.ends_with(kPathSeparator))
        path += kPathSeparator;
}

[[nodiscard]] static std::string GameRelativePath(const std::string& relative)
{
    return std::format("{}/{}/{}", Plat_GetGameDirectory(), g_sGameFolder, relative);
}

bool SwiftlyCore::Load(BridgeKind_t kind, CreateIFaceFn serverFactory, CreateIFaceFn engineFactory)
{
    PROFILE_FUNCTION();

    g_pServerFactory = serverFactory;
    g_pEngineFactory = engineFactory;
    g_mainThreadId = std::this_thread::get_id();
    m_iKind = kind;

    SetupConsoleColors();

    const char* rawCorePath = CommandLine()->ParmValue(CUtlStringToken("-sw_path"), nullptr);
    const std::string normalizedCorePath = NormalizeRelativePath(
        (rawCorePath && *rawCorePath) ? rawCorePath : kDefaultCorePath.data());
    m_sCorePath = normalizedCorePath;
    EnsureTrailingSeparator(m_sCorePath);

    const char* customLogPath = CommandLine()->ParmValue(CUtlStringToken("-sw_logpath"), nullptr);
    if (customLogPath && *customLogPath)
        m_sLogPath = NormalizeRelativePath(customLogPath);
    else
        m_sLogPath = std::format("{}{}logs", normalizedCorePath, kPathSeparator);
    EnsureTrailingSeparator(m_sLogPath);

    g_CrashReporter.Init();

    g_pGameFileSystem = GetInterfaceAs<IFileSystem>(FILESYSTEM_INTERFACE_VERSION);
    g_pGameEngine = GetInterfaceAs<IVEngineServer2>(INTERFACEVERSION_VENGINESERVER);
    g_pGameEventSystem = GetInterfaceAs<IGameEventSystem>(GAMEEVENTSYSTEM_INTERFACE_VERSION);
    g_pGameNetworkMessages = GetInterfaceAs<INetworkMessages>(NETWORKMESSAGES_INTERFACE_VERSION);
    g_pGameNetworkSystem = GetInterfaceAs<INetworkSystem>(NETWORKSYSTEM_INTERFACE_VERSION);
    g_pGameNetworkServerService = GetInterfaceAs<INetworkServerService>(NETWORKSERVERSERVICE_INTERFACE_VERSION);
    g_pGameCvar = GetInterfaceAs<ICvar>(CVAR_INTERFACE_VERSION);
    g_pGameSchemaSystem = GetInterfaceAs<CSchemaSystem>(SCHEMASYSTEM_INTERFACE_VERSION);
    g_pGameNetworkStringTableContainer = GetInterfaceAs<INetworkStringTableContainer>(SOURCE2ENGINETOSERVERSTRINGTABLE_INTERFACE_VERSION);
    g_pGameResources = GetInterfaceAs<CGameResourceService>(GAMERESOURCESERVICESERVER_INTERFACE_VERSION);

#ifdef _WIN32
    const std::wstring libServerPath = StringWide(GameRelativePath("bin/win64/server.dll"));
    const std::wstring libEnginePath = StringWide(std::format("{}\\bin\\win64\\engine2.dll", Plat_GetGameDirectory()));
    g_pS2BinLib->SetModuleBaseFromPointer("server", load_library(libServerPath.c_str()));
    g_pS2BinLib->SetModuleBaseFromPointer("engine2", load_library(libEnginePath.c_str()));
#endif

    SetGlobalCvarObject(g_pGameCvar);
    ConVar_Register(CVarFlags::RELEASE | CVarFlags::SERVER_CAN_EXECUTE | CVarFlags::CLIENT_CAN_EXECUTE | CVarFlags::GAMEDLL, nullptr, nullptr);

    const char* logLevel = CommandLine()->ParmValue(CUtlStringToken("-sw_loglevel"));
    if (logLevel)
        Logger::SetMinLevel(logLevel);

    const char* hideLogInConsole = CommandLine()->ParmValue(CUtlStringToken("-sw_hide_logs_in_console"));

    if (GetCurrentGame() == "unknown")
    {
        if (g_pGameEngine)
            g_Logger.Error("Entrypoint", std::format("Unknown game detected. App ID: {}", g_pGameEngine->GetAppID()));
        else
            g_Logger.Error("Entrypoint", "Unknown game detected. No engine interface available.");

        return false;
    }

    g_Configuration.InitializeExamples();
    if (!g_Configuration.Load())
    {
        g_Logger.Error("Entrypoint", "Couldn't load the core configuration.");
        return false;
    }

    const int profilerLevel = g_Configuration.GetValueOr<int>("core.ProfilerLevel", 0);
    if (profilerLevel >= 0)
        InitializeTraceAPI(GetCorePath());

    g_GameDataManager.GetOffsets().Load(GetCurrentGame());
    g_GameDataManager.GetSignatures().Load(GetCurrentGame());
    g_GameDataManager.GetPatches().Load(GetCurrentGame());

    g_SDKSchema.Load();

    auto patches = explodeToSet(g_Configuration.GetValueOr<std::string>("core.PatchesToPerform", ""), " ");
    for (const auto& patch : patches)
    {
        if (g_GameDataManager.GetPatches().Exists(patch))
        {
            g_GameDataManager.GetPatches().Apply(patch);
            g_Logger.Info("Patching", std::format("Applied patch: {}\n", patch));
        }
        else
        {
            g_Logger.Warning("Patching", std::format("Couldn't find patch: {}\n", patch));
        }
    }

    if (g_GameDataManager.GetPatches().Exists("SetSchemaHammerUniqueId"))
    {
        g_GameDataManager.GetPatches().Apply("SetSchemaHammerUniqueId");
        g_Logger.Info("Patching", "Applied patch: SetSchemaHammerUniqueId\n");
    }
    else
    {
        g_Logger.Warning("Patching", "Couldn't find patch: SetSchemaHammerUniqueId\n");
    }

    g_HooksManager.Initialize();

    g_ConsoleOutput.Initialize();
    g_ConsoleLogger.Initialize();

    if (g_Configuration.GetValueOr("core.ConsoleFilter", false))
        g_ConsoleOutput.ToggleFilter();

    g_ConvarManager.Initialize();

    g_GameEventManager.Initialize();

    if (!InitGameSystem())
    {
        g_Logger.Error("Game System", "Couldn't initialize the Game System.\n");
        return false;
    }

    g_PlayerManager.Initialize();

    StartFixes();

    const std::string coreRoot = GameRelativePath(m_sCorePath);
    g_ExtensionHost.LoadExtensions(coreRoot);

    if (!InitializeHostFXR(coreRoot))
    {
        g_CrashReporter.ReportPreventionIncident("Managed", std::format("Couldn't initialize the .NET runtime. Make sure you installed `swiftlys2-{}-{}-with-runtimes.zip`.", WIN_LINUX("windows", "linux"), GetVersion()));
        return true;
    }

    bool managedLogEnabled = g_Configuration.GetValueOr("core.ConsoleLogger.ManagedEnable", true);
    int managedLogInterval = g_Configuration.GetValueOr<int>("core.ConsoleLogger.WriteIntervalMs", 2000);

    const std::string hide = hideLogInConsole ? str_toupper(hideLogInConsole) : "";
    static std::string s_logPath;
    s_logPath = GameRelativePath(m_sLogPath);

    g_GlobalState.logPath = s_logPath.c_str();
    g_GlobalState.logLevel = logLevel;
    g_GlobalState.hideLogInConsole = (hide == "1" || hide == "TRUE" || hide == "YES");
    g_GlobalState.managedLogEnabled = managedLogEnabled;
    g_GlobalState.managedLogIntervalMs = managedLogInterval;

    static std::string s_pluginLoadOrder;
    static std::string s_serverLanguage;
    s_pluginLoadOrder = g_Configuration.GetValueOr<std::string>("core.PluginLoadOrder", "");
    s_serverLanguage = g_Configuration.GetValueOr<std::string>("core.Language", "en");

    g_GlobalState.profilerLevel = profilerLevel;
    g_GlobalState.pluginManualLoadState = g_Configuration.GetValueOr<bool>("core.ManualLoadPlugins", false);
    g_GlobalState.pluginLoadOrder = s_pluginLoadOrder.c_str();
    g_GlobalState.serverLanguage = s_serverLanguage.c_str();
    g_GlobalState.followingServerGuidelines = g_Configuration.GetValueOr<bool>(std::format("core.Follow{}ServerGuidelines", str_toupper(GetCurrentGame())).c_str(), true);
    g_GlobalState.usePlayerLanguage = g_Configuration.GetValueOr<bool>("core.UsePlayerLanguage", true);
    g_GlobalState.useAutoHotReload = g_Configuration.GetValueOr<bool>("core.AutoHotReload", true);
    g_GlobalState.steamAuthMode = g_Configuration.GetValueOr<std::string>("core.SteamAuth.Mode", "flexible") == "strict" ? SteamAuthMode::Strict : SteamAuthMode::Flexible;
    g_GlobalState.s2BinLib = g_pS2BinLib;

    static std::string s_gameDirectoryPath;
    static std::string s_currentGame;
    static std::string s_nativeVersion;
    s_gameDirectoryPath = Plat_GetGameDirectory();
    s_currentGame = GetCurrentGame();
    s_nativeVersion = GetVersion();

    g_GlobalState.gameDirectoryPath = s_gameDirectoryPath.c_str();
    g_GlobalState.currentGame = s_currentGame.c_str();
    g_GlobalState.nativeVersion = s_nativeVersion.c_str();

    if (!InitializeDotNetAPI(g_ScriptingAPI.GetNativeFunctions(), g_ScriptingAPI.GetNativeFunctionsCount()))
    {
        g_CrashReporter.ReportPreventionIncident("Managed", "Couldn't initialize the .NET scripting API.");
        return true;
    }

    return true;
}

bool SwiftlyCore::Unload()
{
    PROFILE_FUNCTION();

    g_ExtensionHost.UnloadExtensions();
    g_ExtensionEvent.Shutdown();
    ShutdownCoreEvents();
    g_HooksManager.Shutdown();
    g_PlayerManager.Shutdown();
    g_EntSystem.Shutdown();
    g_ServerCommands.Shutdown();
    g_ConvarManager.Shutdown();

    g_ConsoleLogger.Shutdown();
    g_ConsoleOutput.Shutdown();
    g_CrashReporter.Shutdown();

    return true;
}

void* SwiftlyCore::GetInterface(const std::string& interface_name)
{
    PROFILE_FUNCTION();

    int returnCode = 0;

    if (void* iface = g_pServerFactory(interface_name.c_str(), &returnCode))
        return iface;

    return g_pEngineFactory(interface_name.c_str(), &returnCode);
}

void SwiftlyCore::SendConsoleMessage(const std::string& message)
{
    PROFILE_FUNCTION();

    Msg("%s", message.c_str());
}

std::string SwiftlyCore::GetCurrentGame()
{
    PROFILE_FUNCTION();

    return g_sGameFolder == "csgo" ? "cs2" : "unknown";
}

int SwiftlyCore::GetMaxGameClients()
{
    PROFILE_FUNCTION();

    if (m_iMaxClients == -1 && g_sGameFolder == "csgo")
        m_iMaxClients = 64;

    return m_iMaxClients;
}

std::string& SwiftlyCore::GetCorePath()
{
    PROFILE_FUNCTION();

    return m_sCorePath;
}

std::string SwiftlyCore::GetVersion()
{
    PROFILE_FUNCTION();

#ifndef SWIFTLY_VERSION
    return "Local";
#else
    return SWIFTLY_VERSION;
#endif
}
