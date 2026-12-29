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

#include "context.h"

#include <filesystem/filesystem.h>
#include <profiler/profiler.h>

#include <public/tier0/icommandline.h>
#include <public/tier0/utlstringtoken.h>

Context& Context::GetContext()
{
    static Context context;
    return context;
}

void Context::Initialize(CreateIFaceFn serverFactory, CreateIFaceFn engineFactory, S2BinLib004* s2BinLib, std::string_view gameFolder)
{
    PROFILE_FUNCTION();

    m_pServerFactory = serverFactory;
    m_pEngineFactory = engineFactory;
    m_pS2BinLib = s2BinLib;
    m_sGameFolder = gameFolder;

    const char* rawCorePath = CommandLine()->ParmValue(CUtlStringToken("-sw_path"), nullptr);
    m_sCorePath = Filesystem::ToDirectoryPath((rawCorePath && *rawCorePath) ? rawCorePath : "addons/swiftlys2");
}

void Context::LoadInterfaces()
{
    PROFILE_FUNCTION();

    m_pFileSystem = GetInterfaceAs<IFileSystem>(FILESYSTEM_INTERFACE_VERSION);
    m_pGameEngine = GetInterfaceAs<IVEngineServer2>(INTERFACEVERSION_VENGINESERVER);
    m_pGameEventSystem = GetInterfaceAs<IGameEventSystem>(GAMEEVENTSYSTEM_INTERFACE_VERSION);
    m_pNetworkMessages = GetInterfaceAs<INetworkMessages>(NETWORKMESSAGES_INTERFACE_VERSION);
    m_pNetworkSystem = GetInterfaceAs<INetworkSystem>(NETWORKSYSTEM_INTERFACE_VERSION);
    m_pNetworkServerService = GetInterfaceAs<INetworkServerService>(NETWORKSERVERSERVICE_INTERFACE_VERSION);
    m_pCvar = GetInterfaceAs<ICvar>(CVAR_INTERFACE_VERSION);
    m_pSchemaSystem = GetInterfaceAs<CSchemaSystem>(SCHEMASYSTEM_INTERFACE_VERSION);
    m_pStringTableContainer = GetInterfaceAs<INetworkStringTableContainer>(SOURCE2ENGINETOSERVERSTRINGTABLE_INTERFACE_VERSION);
    m_pGameResources = GetInterfaceAs<CGameResourceService>(GAMERESOURCESERVICESERVER_INTERFACE_VERSION);
}

void* Context::GetInterface(const std::string& interfaceName) const
{
    PROFILE_FUNCTION();

    int returnCode = 0;

    if (void* iface = m_pServerFactory(interfaceName.c_str(), &returnCode))
        return iface;

    return m_pEngineFactory(interfaceName.c_str(), &returnCode);
}

const std::filesystem::path& Context::GetCorePath() const
{
    PROFILE_FUNCTION();

    return m_sCorePath;
}

std::string Context::GetCurrentGame() const
{
    PROFILE_FUNCTION();

    return m_sGameFolder == "csgo" ? "cs2" : "unknown";
}

int Context::GetMaxGameClients() const
{
    PROFILE_FUNCTION();

    return m_sGameFolder == "csgo" ? 64 : -1;
}

std::string Context::GetVersion() const
{
    PROFILE_FUNCTION();

#ifndef SWIFTLY_VERSION
    return "Local";
#else
    return SWIFTLY_VERSION;
#endif
}
