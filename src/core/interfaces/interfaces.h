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

#ifndef _core_interfaces_interfaces_h
#define _core_interfaces_interfaces_h

#include <core/dll/extern.h>
#include <string>

#include <engine/consoleoutput/consoleoutput.h>
#include <engine/convars/convars.h>
#include <engine/entities/entitysystem.h>
#include <engine/gameevents/gameevents.h>
#include <engine/voicemanager/voicemanager.h>

#include <memory/allocator/allocator.h>
#include <memory/gamedata/manager.h>
#include <memory/hooks/manager.h>


#include <network/netmessages/netmessages.h>
#include <scripting/scripting.h>
#include <api/tracer/tracer.h>

#include <sdk/schema.h>

#include <server/commands/manager.h>
#include <server/players/manager.h>

#include <extension/host.h>

#include <public/engine2/igameeventsystem.h>
#include <public/engine2/igameresourceservice.h>
#include <public/engine2/inetworkserverservice.h>
#include <public/engine2/ivengineserver2.h>
#include <public/filesystem/filesystem.h>
#include <public/networkstrings/tabledefs.h>
#include <public/networksystem/inetworkmessages.h>
#include <public/networksystem/inetworksystem.h>
#include <public/schemasystem/atomictypes.h>
#include <public/schemasystem/schemasystem.h>
#include <public/tier0/icvar.h>

#include <s2binlib/s2binlib.h>

/**
 * Project Singletons
 */

extern MemoryAllocator g_MemoryAllocator;
extern HooksManager g_HooksManager;
extern GameDataManager g_GameDataManager;
extern CEntSystem g_EntSystem;
extern CSDKSchema g_SDKSchema;
extern CConvarManager g_ConvarManager;
extern CEventManager g_GameEventManager;
extern CScriptingAPI g_ScriptingAPI;
extern CPlayerManager g_PlayerManager;
extern CVoiceManager g_VoiceManager;
extern CServerCommands g_ServerCommands;
extern CNetMessages g_NetMessages;
extern CConsoleOutput g_ConsoleOutput;
extern CExtensionHost g_ExtensionHost;


#endif
