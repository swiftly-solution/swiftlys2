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

#ifndef _src_context_context_h
#define _src_context_context_h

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

#include <filesystem>
#include <string>
#include <string_view>

using CreateIFaceFn = void* (*)(const char* name, int* returnCode);

class Context
{
public:
    static Context& GetContext();

    void Initialize(CreateIFaceFn serverFactory, CreateIFaceFn engineFactory, S2BinLib004* s2BinLib, std::string_view gameFolder);
    void LoadInterfaces();

    [[nodiscard]] void* GetInterface(const std::string& interfaceName) const;

    template <class T> [[nodiscard]] T* GetInterfaceAs(const std::string& interfaceName) const
    {
        return static_cast<T*>(GetInterface(interfaceName));
    }

    [[nodiscard]] const std::filesystem::path& GetCorePath() const;
    [[nodiscard]] std::string GetCurrentGame() const;
    [[nodiscard]] int GetMaxGameClients() const;
    [[nodiscard]] std::string GetVersion() const;
    [[nodiscard]] S2BinLib004* GetS2BinLib() const
    {
        return m_pS2BinLib;
    }

    [[nodiscard]] IFileSystem* GetFileSystem() const
    {
        return m_pFileSystem;
    }
    [[nodiscard]] IVEngineServer2* GetGameEngine() const
    {
        return m_pGameEngine;
    }
    [[nodiscard]] IGameEventSystem* GetGameEventSystem() const
    {
        return m_pGameEventSystem;
    }
    [[nodiscard]] INetworkMessages* GetNetworkMessages() const
    {
        return m_pNetworkMessages;
    }
    [[nodiscard]] INetworkSystem* GetNetworkSystem() const
    {
        return m_pNetworkSystem;
    }
    [[nodiscard]] INetworkServerService* GetNetworkServerService() const
    {
        return m_pNetworkServerService;
    }
    [[nodiscard]] ICvar* GetCvar() const
    {
        return m_pCvar;
    }
    [[nodiscard]] CSchemaSystem* GetSchemaSystem() const
    {
        return m_pSchemaSystem;
    }
    [[nodiscard]] INetworkStringTableContainer* GetStringTableContainer() const
    {
        return m_pStringTableContainer;
    }
    [[nodiscard]] CGameResourceService* GetGameResources() const
    {
        return m_pGameResources;
    }

private:
    CreateIFaceFn m_pServerFactory = nullptr;
    CreateIFaceFn m_pEngineFactory = nullptr;
    S2BinLib004* m_pS2BinLib = nullptr;
    std::string m_sGameFolder;
    std::filesystem::path m_sCorePath;

    IFileSystem* m_pFileSystem = nullptr;
    IVEngineServer2* m_pGameEngine = nullptr;
    IGameEventSystem* m_pGameEventSystem = nullptr;
    INetworkMessages* m_pNetworkMessages = nullptr;
    INetworkSystem* m_pNetworkSystem = nullptr;
    INetworkServerService* m_pNetworkServerService = nullptr;
    ICvar* m_pCvar = nullptr;
    CSchemaSystem* m_pSchemaSystem = nullptr;
    INetworkStringTableContainer* m_pStringTableContainer = nullptr;
    CGameResourceService* m_pGameResources = nullptr;
};

#endif
