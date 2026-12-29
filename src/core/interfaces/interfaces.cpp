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

MemoryAllocator g_MemoryAllocator;
HooksManager g_HooksManager;
GameDataManager g_GameDataManager;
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
