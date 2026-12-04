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

#include "coreevents.h"

#include <api/interfaces/interfaces.h>
#include <api/shared/profiler.h>
#include <extension/impl/entity/entity_manager.h>
#include <extension/impl/event/event_manager.h>
#include <memory/hooks/function.h>
#include <memory/hooks/vfunction.h>
#include <scripting/engine/events.h>

#include <public/game/igamesystem.h>
#include <public/steamworks/steam_gameserver.h>
#include <public/tier0/convar.h>
#include <public/tier0/keyvalues.h>

#include <cstdint>
#include <string>

static std::string g_CurrentMap;

class CSteamAuthListener
{
public:
    void Register()
    {
        Unregister();
        m_CallbackValidateAuthTicket.Register(this, &CSteamAuthListener::OnValidateAuthTicket);
    }

    void Unregister()
    {
        m_CallbackValidateAuthTicket.Unregister();
    }

private:
    STEAM_GAMESERVER_CALLBACK_MANUAL(CSteamAuthListener, OnValidateAuthTicket, ValidateAuthTicketResponse_t, m_CallbackValidateAuthTicket);
};

void CSteamAuthListener::OnValidateAuthTicket(ValidateAuthTicketResponse_t* response)
{
    PROFILE_FUNCTION();

    if (!response || !g_pPlayerManager)
    {
        return;
    }

    const uint64_t steam_id = response->m_SteamID.ConvertToUint64();
    if (steam_id == 0)
    {
        return;
    }

    const bool authorized = (response->m_eAuthSessionResponse == k_EAuthSessionResponseOK);
    const int32_t auth_code = static_cast<int32_t>(response->m_eAuthSessionResponse);

    const int cap = g_pPlayerManager->GetPlayerCap();
    for (int i = 0; i < cap; ++i)
    {
        auto* player = g_pPlayerManager->GetPlayer(i);
        if (player && player->GetUnauthorizedSteamID() == steam_id)
        {
            NotifyPlayerSteamAuth(i, steam_id, authorized, auth_code);
            return;
        }
    }
}

static CSteamAuthListener g_SteamAuthListener;

static bool LoopInitHook(void* _this, KeyValues* pKeyValues, void* pRegistry);
static void GameServerSteamAPIActivatedHook(void* pServer);
static void BuildGameSessionManifestHook(void* _this, EventBuildGameSessionManifest_t* pMsg);
static intptr_t ExecuteCommandHook(void* a1, int a2, unsigned int a3, void* a4, CCommand* pCommand);

static VFunctionHook g_LoopInitHook(reinterpret_cast<void*>(LoopInitHook), "engine2", "CLoopModeLevelLoad", "CLoopModeLevelLoad::LoopInit");
static VFunctionHook g_SteamServerAPIActivatedHook(reinterpret_cast<void*>(GameServerSteamAPIActivatedHook), "server", "CSource2Server", "CSource2Server::GameServerSteamAPIActivated");
static VFunctionHook g_BuildGameSessionManifestHook(reinterpret_cast<void*>(BuildGameSessionManifestHook), "server", "CGameRulesGameSystem", "CGameRulesGameSystem::BuildGameSessionManifest");
static FunctionHook g_ExecuteCommandHook(reinterpret_cast<void*>(ExecuteCommandHook), "Cmd_ExecuteCommand");

static bool LoopInitHook(void* _this, KeyValues* pKeyValues, void* pRegistry)
{
    PROFILE_FUNCTION();

    if (!g_CurrentMap.empty())
    {
        const std::string unloaded = std::move(g_CurrentMap);
        g_CurrentMap.clear();
        g_ExtensionEntity.OnMapUnload();

        g_ExtensionEvent.DispatchGameVoid(
            ExtensionEventKind::MapUnload,
            [&](const ListenerCallEntry& e) {
                if (e.abi_version == 1)
                {
                    reinterpret_cast<sw_on_map_unload_00001_fn>(e.fn)(unloaded.c_str(), e.user_data);
                }
            }
        );

        if (g_pOnMapUnloadCallback)
        {
            g_pOnMapUnloadCallback(unloaded.c_str());
        }
    }

    PROFILE_PAUSE();
    const bool result = reinterpret_cast<decltype(&LoopInitHook)>(g_LoopInitHook.GetOriginal())(_this, pKeyValues, pRegistry);
    PROFILE_RESUME();

    const char* workshop_id = pKeyValues ? pKeyValues->GetString("customgamemode", "") : "";
    const char* level_name = pKeyValues ? pKeyValues->GetString("levelname", "") : "";
    g_CurrentMap = level_name ? level_name : "";

    g_ExtensionEvent.DispatchGameVoid(
        ExtensionEventKind::MapLoad,
        [&](const ListenerCallEntry& e) {
            if (e.abi_version == 1)
            {
                reinterpret_cast<sw_on_map_load_00001_fn>(e.fn)(g_CurrentMap.c_str(), e.user_data);
            }
        }
    );

    if (g_pOnMapLoadCallback)
    {
        g_pOnMapLoadCallback(g_CurrentMap.c_str(), workshop_id ? workshop_id : "");
    }

    return result;
}

static void GameServerSteamAPIActivatedHook(void* pServer)
{
    PROFILE_FUNCTION();

    g_SteamAuthListener.Register();

    g_ExtensionEvent.DispatchGameVoid(
        ExtensionEventKind::SteamAPIActivated,
        [](const ListenerCallEntry& e) {
            if (e.abi_version == 1)
            {
                reinterpret_cast<sw_on_steam_api_activated_00001_fn>(e.fn)(e.user_data);
            }
        }
    );

    if (g_pOnSteamAPIActivatedCallback)
    {
        g_pOnSteamAPIActivatedCallback();
    }

    PROFILE_PAUSE();
    reinterpret_cast<decltype(&GameServerSteamAPIActivatedHook)>(g_SteamServerAPIActivatedHook.GetOriginal())(pServer);
}

static void BuildGameSessionManifestHook(void* _this, EventBuildGameSessionManifest_t* pMsg)
{
    reinterpret_cast<decltype(&BuildGameSessionManifestHook)>(g_BuildGameSessionManifestHook.GetOriginal())(_this, pMsg);

    PROFILE_FUNCTION();

    if (!pMsg || !pMsg->m_pResourceManifest)
    {
        return;
    }

    void* manifest = pMsg->m_pResourceManifest;
    g_ExtensionEvent.DispatchGameVoid(
        ExtensionEventKind::PrecacheResource,
        [&](const ListenerCallEntry& e) {
            if (e.abi_version == 1)
            {
                reinterpret_cast<sw_on_precache_resource_00001_fn>(e.fn)(manifest, e.user_data);
            }
        }
    );

    if (g_pOnPrecacheResourceCallback)
    {
        g_pOnPrecacheResourceCallback(manifest);
    }
}

static intptr_t ExecuteCommandHook(void* a1, int a2, unsigned int a3, void* a4, CCommand* pCommand)
{
    auto orig = reinterpret_cast<decltype(&ExecuteCommandHook)>(g_ExecuteCommandHook.GetOriginal());
    if (!pCommand) [[unlikely]]
    {
        return orig(a1, a2, a3, a4, pCommand);
    }

    const bool ext_pre = g_ExtensionEvent.HasListeners(ExtensionEventKind::CommandExecutePre);
    const bool ext_post = g_ExtensionEvent.HasListeners(ExtensionEventKind::CommandExecutePost);
    const auto managed_cb = g_pOnCommandExecuteCallback;
    if (!ext_pre && !ext_post && !managed_cb) [[likely]]
    {
        return orig(a1, a2, a3, a4, pCommand);
    }

    PROFILE_FUNCTION();

    sw_hook_result pre_res = SW_HOOK_CONTINUE;
    if (ext_pre)
    {
        const int32_t argc = pCommand->ArgC();
        const char* const* argv = pCommand->ArgV();
        const char* cmd_str = pCommand->GetCommandString();
        const char* safe_cmd_str = cmd_str ? cmd_str : "";

        pre_res = g_ExtensionEvent.DispatchGameHook(
            ExtensionEventKind::CommandExecutePre,
            [&](const ListenerCallEntry& e) -> sw_hook_result {
                if (e.abi_version == 1)
                {
                    return reinterpret_cast<sw_on_command_execute_00001_fn>(e.fn)(
                        argc,
                        argv,
                        safe_cmd_str,
                        pCommand,
                        SW_HOOK_MODE_PRE,
                        e.user_data
                    );
                }
                return SW_HOOK_CONTINUE;
            }
        );

        if (pre_res == SW_HOOK_STOP)
        {
            return 0;
        }
    }

    if (managed_cb && pre_res != SW_HOOK_HANDLED)
    {
        const int32_t cs_res = managed_cb(pCommand, SW_HOOK_MODE_PRE);
        if (cs_res == SW_HOOK_STOP || cs_res == SW_HOOK_CANCEL_ORIGINAL)
        {
            return 0;
        }
    }

    if (pre_res == SW_HOOK_CANCEL_ORIGINAL)
    {
        return 0;
    }

    PROFILE_PAUSE();
    const intptr_t result = orig(a1, a2, a3, a4, pCommand);
    PROFILE_RESUME();

    if (ext_post)
    {
        const int32_t argc = pCommand->ArgC();
        const char* const* argv = pCommand->ArgV();
        const char* cmd_str = pCommand->GetCommandString();
        const char* safe_cmd_str = cmd_str ? cmd_str : "";

        g_ExtensionEvent.DispatchGameVoid(
            ExtensionEventKind::CommandExecutePost,
            [&](const ListenerCallEntry& e) {
                if (e.abi_version == 1)
                {
                    reinterpret_cast<sw_on_command_execute_00001_fn>(e.fn)(
                        argc,
                        argv,
                        safe_cmd_str,
                        pCommand,
                        SW_HOOK_MODE_POST,
                        e.user_data
                    );
                }
            }
        );
    }

    if (managed_cb)
    {
        managed_cb(pCommand, SW_HOOK_MODE_POST);
    }

    return result;
}

void NotifyPlayerSteamAuth(int playerid, uint64_t steam_id, bool authorized, int32_t auth_response)
{
    PROFILE_FUNCTION();

    if (!g_pPlayerManager)
    {
        return;
    }

    auto* player = g_pPlayerManager->GetPlayer(playerid);
    if (!player)
    {
        return;
    }

    if (!player->TryTransitionSteamAuthState(authorized))
    {
        return;
    }

    if (authorized)
    {
        g_ExtensionEvent.DispatchGameVoid(
            ExtensionEventKind::ClientSteamAuthorize,
            [&](const ListenerCallEntry& e) {
                if (e.abi_version == 1)
                {
                    reinterpret_cast<sw_on_client_steam_authorize_00001_fn>(e.fn)(playerid, steam_id, e.user_data);
                }
            }
        );
    }
    else
    {
        g_ExtensionEvent.DispatchGameVoid(
            ExtensionEventKind::ClientSteamAuthorizeFail,
            [&](const ListenerCallEntry& e) {
                if (e.abi_version == 1)
                {
                    reinterpret_cast<sw_on_client_steam_authorize_fail_00001_fn>(e.fn)(playerid, steam_id, auth_response, e.user_data);
                }
            }
        );
    }

    if (g_pOnClientSteamAuthorizeCallback)
    {
        g_pOnClientSteamAuthorizeCallback(playerid, authorized);
    }
}

void ShutdownCoreEvents()
{
    PROFILE_FUNCTION();

    g_SteamAuthListener.Unregister();
    g_CurrentMap.clear();
}
