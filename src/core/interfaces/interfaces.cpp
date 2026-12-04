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

#include <core/interfaces/interfaces.h>
#include <core/entrypoint.h>

Logger g_Logger;
MemoryAllocator g_MemoryAllocator;
CrashReporter g_CrashReporter;
HooksManager g_HooksManager;
GameDataManager g_GameDataManager;
Configuration g_Configuration;
CEntSystem g_EntSystem;
CSDKSchema g_SDKSchema;
CConvarManager g_ConvarManager;
CEventManager g_GameEventManager;
CScriptingAPI g_ScriptingAPI;
CPlayerManager g_PlayerManager;
CVoiceManager g_VoiceManager;
CServerCommands g_ServerCommands;
CNetMessages g_NetMessages;
CConsoleOutput g_ConsoleOutput;
CExtensionHost g_ExtensionHost;

IFileSystem* g_pGameFileSystem = nullptr;
IVEngineServer2* g_pGameEngine = nullptr;
IGameEventSystem* g_pGameEventSystem = nullptr;
INetworkMessages* g_pGameNetworkMessages = nullptr;
INetworkSystem* g_pGameNetworkSystem = nullptr;
INetworkServerService* g_pGameNetworkServerService = nullptr;
ICvar* g_pGameCvar = nullptr;
CSchemaSystem* g_pGameSchemaSystem = nullptr;
INetworkStringTableContainer* g_pGameNetworkStringTableContainer = nullptr;
CGameResourceService* g_pGameResources = nullptr;
