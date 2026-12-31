/************************************************************************************************
 * SwiftlyS2 is a scripting framework for Source2-based games.
 * Copyright (C) 2023-2026 Swiftly Solution SRL via Sava Andrei-Sebastian and it's contributors
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <https://www.gnu.org/licenses/>.
 ************************************************************************************************/

#include <loggingsystem/loggingsystem.h>
#include <filesystem/filesystem.h>
#include <memory/gamedata/manager.h>
#include <schema/schema.h>
#include <gameevents/gameevents.h>

#include "manager.h"
#include <memory/hooks/vfunction.h>

#include <crashreporter/crashreporter.h>
#include <context/context.h>
#include <profiler/profiler.h>
#include <utils/bitvec.h>

#include <engine/coreevents/coreevents.h>
#include <events/event_manager.h>

#include <public/tier0/recipientfilter.h>
#include <public/entity2/entitynetworkable.h>
#include <public/engine2/isource2server.h>
#include <events/events.h>

#include <bit>

std::atomic<uint64_t> g_CustomVoicePlayerMask{0};

void OnGameFramePlayerHook(void* _this, bool simulate, bool first, bool last);

void OnClientPutInServerHook(void* _this, CPlayerSlot slot, char const* pszName, ClientPutInServerType_t type, uint64 xuid);
bool ClientConnectHook(void* _this, CPlayerSlot slot, const char* pszName, uint64 xuid, const char* pszNetworkID, bool unk1, CBufferString* pRejectReason);
void OnClientConnectedHook(void* _this, CPlayerSlot slot, const char* pszName, uint64 xuid, const char* pszNetworkID, const char* pszAddress, bool bFakePlayer);
void ClientDisconnectHook(void* _this, CPlayerSlot slot, int reason, const char* pszName, uint64 xuid, const char* pszNetworkID);
void ClientVoiceHook(void* _this, CPlayerSlot slot);
void ClientSettingsChangedHook(void* _this, CPlayerSlot slot);
void CheckTransmitHook(void* _this, CCheckTransmitInfo** ppInfoList, int infoCount, CBitVec<16384>& unionTransmitEdicts, CBitVec<16384>& unk, const Entity2Networkable_t** pNetworkables, const uint16_t* pEntityIndicies, int nEntities);

VFunctionHook g_ClientConnectHook(reinterpret_cast<void*>(ClientConnectHook), "server", "CSource2GameClients", "CSource2GameClients::ClientConnect");
VFunctionHook g_OnClientConnectedHook(reinterpret_cast<void*>(OnClientConnectedHook), "server", "CSource2GameClients", "CSource2GameClients::OnClientConnected");
VFunctionHook g_ClientDisconnectHook(reinterpret_cast<void*>(ClientDisconnectHook), "server", "CSource2GameClients", "CSource2GameClients::ClientDisconnect");
VFunctionHook g_ClientPutInServerHook(reinterpret_cast<void*>(OnClientPutInServerHook), "server", "CSource2GameClients", "CSource2GameClients::ClientPutInServer");
VFunctionHook g_ClientVoiceHook(reinterpret_cast<void*>(ClientVoiceHook), "server", "CSource2GameClients", "CSource2GameClients::ClientVoice");
VFunctionHook g_ClientSettingsChangedHook(reinterpret_cast<void*>(ClientSettingsChangedHook), "server", "CSource2GameClients", "CSource2GameClients::ClientSettingsChanged");
VFunctionHook g_CheckTransmitHook(reinterpret_cast<void*>(CheckTransmitHook), "server", "CSource2GameEntities", "CSource2GameEntities::CheckTransmit");
VFunctionHook g_OnGameFramePlayerHook(reinterpret_cast<void*>(OnGameFramePlayerHook), "server", "CSource2Server", "CSource2Server::GameFrame");

void CPlayerManager::Initialize()
{
    PROFILE_FUNCTION();

    m_activeMask.store(0, std::memory_order_release);
    m_bNeedsButtonSync.store(false, std::memory_order_release);
    g_BlockedTransmitPlayerMask.store(0, std::memory_order_release);
    g_CustomVoicePlayerMask.store(0, std::memory_order_release);
    for (auto& player : m_players)
        player.Shutdown();
}

void CPlayerManager::Shutdown()
{
    PROFILE_FUNCTION();

    m_activeMask.store(0, std::memory_order_release);
    m_bNeedsButtonSync.store(false, std::memory_order_release);
    g_BlockedTransmitPlayerMask.store(0, std::memory_order_release);
    g_CustomVoicePlayerMask.store(0, std::memory_order_release);
    for (auto& player : m_players)
        player.Shutdown();

    CleanupReusableGameEventData();
}

void CPlayerManager::SyncAllPlayerButtons() noexcept
{
    uint64_t mask = m_activeMask.load(std::memory_order_acquire);
    while (mask != 0)
    {
        const int slot = std::countr_zero(mask);
        mask &= (mask - 1ULL);
        if (m_players[slot].IsConnected())
        {
            m_players[slot].SyncButtonsSnapshot();
        }
    }
}

void CPlayerManager::CleanupStaleFakePlayers()
{
    PROFILE_FUNCTION();

    if (!Context::GetContext().GetGameEngine())
        return;

    uint64_t mask = m_activeMask.load(std::memory_order_acquire);
    while (mask != 0)
    {
        const int slot = std::countr_zero(mask);
        mask &= (mask - 1ULL);

        auto& player = m_players[slot];
        if (!player.IsConnected() || !player.IsFakeClient())
            continue;

        const auto uid = Context::GetContext().GetGameEngine()->GetPlayerUserId(CPlayerSlot(slot));
        if (uid != CPlayerUserId(-1))
            continue;

        g_ExtensionEvent.DispatchGameVoid(
            ExtensionEventKind::ClientDisconnected,
            [&](const ListenerCallEntry& e) {
                if (e.abi_version == 1)
                {
                    reinterpret_cast<sw_on_client_disconnected_00001_fn>(e.fn)(
                        slot,
                        static_cast<int>(ENetworkDisconnectionReason::NETWORK_DISCONNECT_SHUTDOWN),
                        e.user_data
                    );
                }
            }
        );

        if (g_pOnClientDisconnectCallback)
            g_pOnClientDisconnectCallback(slot, static_cast<int>(ENetworkDisconnectionReason::NETWORK_DISCONNECT_SHUTDOWN));

        UnregisterPlayer(slot);
    }
}

void OnClientPutInServerHook(void* _this, CPlayerSlot slot, char const* pszName, ClientPutInServerType_t type, uint64 xuid)
{
    reinterpret_cast<decltype(&OnClientPutInServerHook)>(g_ClientPutInServerHook.GetOriginal())(_this, slot, pszName, type, xuid);

    PROFILE_FUNCTION();

    if(type == ClientPutInServerType_t::CLIENT_PUT_IN_SERVER_HLTV)
    {
        auto player = CPlayerManager::GetPlayerManager().GetPlayer(slot.Get());
        if(player)
        {
            CBitVector<8192> filledBitVector;
            filledBitVector.SetAll();
            player->SetListeningGameEvents(filledBitVector);
        }
    }

    const int playerid = slot.Get();
    if (Context::GetContext().GetGameEngine()->IsClientFullyAuthenticated(slot))
    {
        NotifyPlayerSteamAuth(playerid, xuid, true, 0);
    }

    g_ExtensionEvent.DispatchGameVoid(
        ExtensionEventKind::ClientPutInServer,
        [&](const ListenerCallEntry& e) {
            if (e.abi_version == 1)
            {
                reinterpret_cast<sw_on_client_put_in_server_00001_fn>(e.fn)(
                    playerid,
                    static_cast<sw_client_kind>(type),
                    e.user_data
                );
            }
        }
    );

    if (g_pOnClientPutInServerCallback)
        g_pOnClientPutInServerCallback(playerid, type);
}

void CheckTransmitHook(void* _this, CCheckTransmitInfo** ppInfoList, int infoCount, CBitVec<16384>& unionTransmitEdicts, CBitVec<16384>& unk, const Entity2Networkable_t** pNetworkables, const uint16_t* pEntityIndicies, int nEntities)
{
    reinterpret_cast<decltype(&CheckTransmitHook)>(g_CheckTransmitHook.GetOriginal())(_this, ppInfoList, infoCount, unionTransmitEdicts, unk, pNetworkables, pEntityIndicies, nEntities);

    PROFILE_FUNCTION();

    const uint64_t blockedPlayers = g_BlockedTransmitPlayerMask.load(std::memory_order_acquire);
    if (blockedPlayers == 0) [[likely]]
        return;

    for (int i = 0; i < infoCount; i++)
    {
        auto* pInfo = ppInfoList[i];
        const int slot = pInfo->m_nPlayerSlot.Get();
        if (static_cast<uint32_t>(slot) >= MAX_PLAYERS || ((blockedPlayers >> slot) & 1ULL) == 0)
            continue;

        auto* player = CPlayerManager::GetPlayerManager().GetPlayer(slot);
        if (!player)
            continue;

        auto& blockedBits = player->GetBlockedTransmittingBits();
        if (blockedBits.blockedCount.load(std::memory_order_relaxed) == 0)
            continue;

        std::lock_guard lock(blockedBits.mutex);

        auto* transmitEntity = reinterpret_cast<CBitVector<MAX_EDICTS>*>(pInfo->m_pTransmitEntity);
        auto* nonTransmitEntity = reinterpret_cast<CBitVector<MAX_EDICTS>*>(pInfo->m_pNonTransmitEntity);
        blockedBits.Filter(*transmitEntity, *nonTransmitEntity);
    }
}

void OnGameFramePlayerHook(void* _this, bool simulate, bool first, bool last)
{
    reinterpret_cast<decltype(&OnGameFramePlayerHook)>(g_OnGameFramePlayerHook.GetOriginal())(_this, simulate, first, last);

    PROFILE_FUNCTION();

    g_ExtensionEvent.DispatchGameVoid(
        ExtensionEventKind::Tick,
        [&](const ListenerCallEntry& e) {
            if (e.abi_version == 1)
            {
                reinterpret_cast<sw_on_tick_00001_fn>(e.fn)(
                    simulate ? 1 : 0,
                    first ? 1 : 0,
                    last ? 1 : 0,
                    e.user_data
                );
            }
        }
    );

    if (g_pOnGameTickCallback)
        g_pOnGameTickCallback(simulate, first, last);

    const bool hasKeyStateListeners =
        g_ExtensionEvent.HasListeners(ExtensionEventKind::ClientKeyStateChanged) ||
        (std::atomic_ref(g_pOnClientKeyStateChangedCallback).load(std::memory_order_acquire) != nullptr);

    if (CPlayerManager::GetPlayerManager().ConsumeButtonSyncRequest()) [[unlikely]]
    {
        CPlayerManager::GetPlayerManager().SyncAllPlayerButtons();
    }

    uint64_t activeMask = CPlayerManager::GetPlayerManager().GetActiveMask();
    if (activeMask != 0)
    {
        while (activeMask != 0)
        {
            const int slot = std::countr_zero(activeMask);
            activeMask &= (activeMask - 1ULL);
            if (auto* player = CPlayerManager::GetPlayerManager().GetPlayer(slot))
            {
                player->Think(hasKeyStateListeners);
            }
        }
    }

    CrashReporter::GetCrashReporter().OnTick();
}

static bool EvaluateClientConnect(int playerid, uint64_t xuid, const char* pszName, const char* pszNetworkID)
{
    const char* safe_name = pszName ? pszName : "";
    const char* safe_netid = pszNetworkID ? pszNetworkID : "";

    const sw_hook_result ext_res = g_ExtensionEvent.DispatchGameHook(
        ExtensionEventKind::ClientConnected,
        [&](const ListenerCallEntry& e) -> sw_hook_result {
            if (e.abi_version == 1)
            {
                return reinterpret_cast<sw_on_client_connected_00001_fn>(e.fn)(
                    playerid,
                    xuid,
                    safe_name,
                    safe_netid,
                    e.user_data
                );
            }
            return SW_HOOK_CONTINUE;
        }
    );

    if (ext_res == SW_HOOK_STOP)
        return false;

    if (g_pOnClientConnectCallback)
    {
        if (!g_pOnClientConnectCallback(playerid, xuid, static_cast<uint8_t>(ext_res)))
            return false;
    }

    return ext_res != SW_HOOK_CANCEL_ORIGINAL;
}

bool ClientConnectHook(void* _this, CPlayerSlot slot, const char* pszName, uint64 xuid, const char* pszNetworkID, bool unk1, CBufferString* pRejectReason)
{
    PROFILE_FUNCTION();

    auto playerid = slot.Get();
    auto player = CPlayerManager::GetPlayerManager().RegisterPlayer(playerid);
    if (!player)
    {
        return false;
    }
    player->SetUnauthorizedSteamID(xuid);

    if (!EvaluateClientConnect(playerid, xuid, pszName, pszNetworkID))
    {
        CPlayerManager::GetPlayerManager().UnregisterPlayer(playerid);
        return false;
    }

    PROFILE_PAUSE();

    return reinterpret_cast<decltype(&ClientConnectHook)>(g_ClientConnectHook.GetOriginal())(_this, slot, pszName, xuid, pszNetworkID, unk1, pRejectReason);
}

void OnClientConnectedHook(void* _this, CPlayerSlot slot, const char* pszName, uint64 xuid, const char* pszNetworkID, const char* pszAddress, bool bFakePlayer)
{
    PROFILE_FUNCTION();

    auto playerid = slot.Get();

    if (bFakePlayer)
    {
        auto player = CPlayerManager::GetPlayerManager().RegisterPlayer(playerid);
        if (player)
        {
            player->SetFakeClient(true);
            player->SetUnauthorizedSteamID(0);
            if (!EvaluateClientConnect(playerid, 0, pszName, pszNetworkID))
            {
                player->Kick("Connection rejected by plugin.", 0);
                CPlayerManager::GetPlayerManager().UnregisterPlayer(playerid);
                return;
            }
        }
    }

    if (Context::GetContext().GetGameEngine()->IsClientFullyAuthenticated(slot))
    {
        NotifyPlayerSteamAuth(playerid, xuid, true, 0);
    }

    g_ExtensionEvent.DispatchGameVoid(
        ExtensionEventKind::ClientConnectionEstablished,
        [&](const ListenerCallEntry& e) {
            if (e.abi_version == 1)
            {
                reinterpret_cast<sw_on_client_connection_established_00001_fn>(e.fn)(
                    playerid,
                    xuid,
                    bFakePlayer ? 1 : 0,
                    e.user_data
                );
            }
        }
    );

    if (g_pOnClientConnectionEstablishedCallback)
        g_pOnClientConnectionEstablishedCallback(playerid);

    reinterpret_cast<decltype(&OnClientConnectedHook)>(g_OnClientConnectedHook.GetOriginal())(_this, slot, pszName, xuid, pszNetworkID, pszAddress, bFakePlayer);
}

void ClientDisconnectHook(void* _this, CPlayerSlot slot, int reason, const char* pszName, uint64 xuid, const char* pszNetworkID)
{
    reinterpret_cast<decltype(&ClientDisconnectHook)>(g_ClientDisconnectHook.GetOriginal())(_this, slot, reason, pszName, xuid, pszNetworkID);

    PROFILE_FUNCTION();

    auto playerid = slot.Get();

    g_ExtensionEvent.DispatchGameVoid(
        ExtensionEventKind::ClientDisconnected,
        [&](const ListenerCallEntry& e) {
            if (e.abi_version == 1)
            {
                reinterpret_cast<sw_on_client_disconnected_00001_fn>(e.fn)(playerid, reason, e.user_data);
            }
        }
    );

    if (g_pOnClientDisconnectCallback)
        g_pOnClientDisconnectCallback(playerid, reason);

    CPlayerManager::GetPlayerManager().UnregisterPlayer(playerid);
}

void ClientVoiceHook(void* _this, CPlayerSlot slot)
{
    reinterpret_cast<decltype(&ClientVoiceHook)>(g_ClientVoiceHook.GetOriginal())(_this, slot);

    PROFILE_FUNCTION();

    const int playerid = slot.Get();

    g_ExtensionEvent.DispatchGameVoid(
        ExtensionEventKind::ClientVoice,
        [&](const ListenerCallEntry& e) {
            if (e.abi_version == 1)
            {
                reinterpret_cast<sw_on_client_voice_00001_fn>(e.fn)(playerid, e.user_data);
            }
        }
    );

    if (g_pOnClientVoiceCallback)
        g_pOnClientVoiceCallback(playerid);
}

void ClientSettingsChangedHook(void* _this, CPlayerSlot slot)
{
    reinterpret_cast<decltype(&ClientSettingsChangedHook)>(g_ClientSettingsChangedHook.GetOriginal())(_this, slot);

    PROFILE_FUNCTION();

    const int playerid = slot.Get();

    g_ExtensionEvent.DispatchGameVoid(
        ExtensionEventKind::ClientSettingsChanged,
        [&](const ListenerCallEntry& e) {
            if (e.abi_version == 1)
            {
                reinterpret_cast<sw_on_client_settings_changed_00001_fn>(e.fn)(playerid, e.user_data);
            }
        }
    );

    if (g_pOnClientSettingsChangedCallback)
        g_pOnClientSettingsChangedCallback(playerid);
}

CPlayer* CPlayerManager::RegisterPlayer(int playerid)
{
    PROFILE_FUNCTION();

    if (playerid < 0 || playerid >= Context::GetContext().GetMaxGameClients() || playerid >= MAX_PLAYERS)
        return nullptr;

    auto& slot = m_players[playerid];
    if (slot.IsConnected())
        UnregisterPlayer(playerid);

    slot.Initialize(playerid);
    m_activeMask.fetch_or(1ULL << playerid, std::memory_order_release);

    return &slot;
}

void CPlayerManager::UnregisterPlayer(int playerid)
{
    PROFILE_FUNCTION();

    if (playerid < 0 || playerid >= Context::GetContext().GetMaxGameClients() || playerid >= MAX_PLAYERS)
        return;

    m_activeMask.fetch_and(~(1ULL << playerid), std::memory_order_release);

    auto& slot = m_players[playerid];
    if (!slot.IsConnected())
        return;

    slot.Shutdown();
}

int CPlayerManager::GetPlayerCount()
{
    PROFILE_FUNCTION();

    int count = 0;

    for (int i = 0; i < GetPlayerCap(); i++)
        if (Context::GetContext().GetGameEngine()->GetClientSteamID(i))
            ++count;

    return count;
}

int CPlayerManager::GetPlayerCap()
{
    PROFILE_FUNCTION();

    return Context::GetContext().GetMaxGameClients();
}

void CPlayerManager::SendMsg(MessageType type, const std::string& message, int duration)
{
    PROFILE_FUNCTION();

    if (type == MessageType::CenterHTML)
    {
        for (int i = 0; i < GetPlayerCap(); i++)
        {
            auto player = GetPlayer(i);
            if (player) player->SendMsg(type, message, duration);
        }
        return;
    }

    CBroadcastRecipientFilter filter;
    PostTextMsg(&filter, type, message, 0);
}

CPlayerManager& CPlayerManager::GetPlayerManager()
{
    static CPlayerManager manager;
    return manager;
}
