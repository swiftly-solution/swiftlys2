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

#include "player.h"

#include <public/tier0/recipientfilter.h>
#include <api/shared/profiler.h>
#include <api/shared/string.h>

#include <public/engine2/igameeventsystem.h>
#include <public/networksystem/inetworkmessages.h>

#include <public/game/ehandle.h>

#include "usermessages.pb.h"
#include "gameevents.pb.h"
#include <public/engine2/serversideclient.h>
#include <public/engine2/networkgameserverbase.h>
#include <extension/impl/events/events_manager.h>
#include <scripting/engine/events.h>

#include <bit>
#include <vector>

constexpr uint64_t CBaseEntity_m_iTeamNum = SchemaFieldHash("CBaseEntity", "m_iTeamNum");

constexpr uint64_t CBasePlayerController_m_iszPlayerName = SchemaFieldHash("CBasePlayerController", "m_iszPlayerName");
constexpr uint64_t CCSPlayerController_m_pActionTrackingServices = SchemaFieldHash("CCSPlayerController", "m_pActionTrackingServices");
constexpr uint64_t CCSPlayer_ActionTrackingServices_m_matchStats = SchemaFieldHash("CCSPlayerController_ActionTrackingServices", "m_matchStats");
constexpr uint64_t CSPerRoundStats_t_m_iKills = SchemaFieldHash("CSPerRoundStats_t", "m_iKills");

constexpr uint64_t CBasePlayerController_m_hPawn = SchemaFieldHash("CBasePlayerController", "m_hPawn");
constexpr uint64_t CCSPlayerController_m_hPlayerPawn = SchemaFieldHash("CCSPlayerController", "m_hPlayerPawn");

constexpr uint64_t CBasePlayerPawn_m_pMovementServices = SchemaFieldHash("CBasePlayerPawn", "m_pMovementServices");
constexpr uint64_t CPlayer_MovementServices_m_nButtons = SchemaFieldHash("CPlayer_MovementServices", "m_nButtons");
constexpr uint64_t CInButtonState_m_pButtonStates = SchemaFieldHash("CInButtonState", "m_pButtonStates");

extern bool bypassPostEventAbstractHook;

static void* GetHandleEntity(void* owner, uint64_t hash)
{
    PROFILE_FUNCTION();

    auto handle = static_cast<CHandle<CEntityInstance>*>(g_pSDKSchema->GetPropPtr(owner, hash));
    return handle ? handle->Get() : nullptr;
}

CServerSideClientBase* GetServerSideClient(int playerid)
{
    PROFILE_FUNCTION();

    auto gameserver = g_pGameNetworkServerService->GetIGameServer();
    return gameserver->m_Clients.Element(playerid);
}

void PostTextMsg(IRecipientFilter* filter, MessageType type, const std::string& message, std::optional<int> team)
{
    PROFILE_FUNCTION();

    auto msg = RemoveHtmlTags(message);
    if (type == MessageType::Console)
    {
        msg = ClearColors(std::move(msg));
        msg += '\n';
    }

    std::vector<std::string> parts;
    if (type == MessageType::Chat || type == MessageType::ChatEOT)
    {
        if (!msg.empty())
        {
            if (!team)
                return;

            const bool startsWithColor = msg.front() == '[';
            msg = ProcessColor(message, *team);
            if (startsWithColor)
                msg.insert(0, " ");
        }

        parts = explode(msg, "[newline]");
    }
    else
    {
        parts.push_back(std::move(msg));
    }

    auto netmsg = g_pGameNetworkMessages->FindNetworkMessageById(UM_TextMsg);
    if (!netmsg)
        return;

    for (const auto& part : parts)
    {
        CNetMessagePB<CUserMessageTextMsg>* pmsg = netmsg->AllocateMessage()->ToPB<CUserMessageTextMsg>();
        pmsg->set_dest(static_cast<int>(type));
        pmsg->add_param(part);

        bypassPostEventAbstractHook = true;
        g_pGameEventSystem->PostEventAbstract(-1, false, filter, netmsg, pmsg, 0);
        bypassPostEventAbstractHook = false;
        delete pmsg;
    }
}

void CPlayer::EnsureCenterMessageEvent()
{
    PROFILE_FUNCTION();

    if (!m_pCenterMessageEvent)
        m_pCenterMessageEvent = g_pGameEventManager->GetGameEventManager()->CreateEvent("show_survival_respawn_status", true);
}

void CPlayer::Initialize(int playerid)
{
    PROFILE_FUNCTION();

    m_iPlayerId = playerid;
    m_uUnauthorizedSteamID = 0;
    m_eSteamAuthState = SteamAuthState::Pending;
    m_uPressedButtons = 0;

    EnsureCenterMessageEvent();
}

void CPlayer::Shutdown()
{
    PROFILE_FUNCTION();

    m_iPlayerId = -1;
    m_uUnauthorizedSteamID = 0;
    m_eSteamAuthState = SteamAuthState::Pending;
    m_uPressedButtons = 0;

    g_pGameEventManager->GetGameEventManager()->FreeEvent(m_pCenterMessageEvent);
    m_pCenterMessageEvent = nullptr;
}

void CPlayer::SendMsg(MessageType type, const std::string& message, int duration)
{
    PROFILE_FUNCTION();

    if (type == MessageType::CenterHTML)
    {
        if (message.empty())
        {
            m_centerMessageEndTime = {};
        }
        else
        {
            m_centerMessageEndTime = std::chrono::steady_clock::now() + std::chrono::milliseconds(duration);
            m_sCenterMessageText = message;
        }
        return;
    }

    CSingleUserRecipientFilter filter(m_iPlayerId);
    PostTextMsg(&filter, type, message, GetTeam());
}

void* CPlayer::GetController()
{
    PROFILE_FUNCTION();

    auto entitySystem = g_pEntSystem->GetEntitySystem();
    if (!entitySystem)
        return nullptr;

    return entitySystem->GetEntityInstance(CEntityIndex(m_iPlayerId + 1));
}

std::optional<int> CPlayer::GetTeam()
{
    PROFILE_FUNCTION();

    void* controller = GetController();
    if (!controller)
        return std::nullopt;

    auto team = static_cast<int*>(g_pSDKSchema->GetPropPtr(controller, CBaseEntity_m_iTeamNum));
    if (!team)
        return std::nullopt;

    return *team;
}

int32_t CPlayer::GetKills()
{
    PROFILE_FUNCTION();

    void* controller = GetController();
    if (!controller)
        return 0;

    auto servicesPtr = static_cast<void**>(g_pSDKSchema->GetPropPtr(controller, CCSPlayerController_m_pActionTrackingServices));
    if (!servicesPtr || !*servicesPtr)
        return 0;

    auto matchStats = g_pSDKSchema->GetPropPtr(*servicesPtr, CCSPlayer_ActionTrackingServices_m_matchStats);
    if (!matchStats)
        return 0;

    auto kills = static_cast<int32_t*>(g_pSDKSchema->GetPropPtr(matchStats, CSPerRoundStats_t_m_iKills));
    return kills ? *kills : 0;
}

const char* CPlayer::GetName()
{
    PROFILE_FUNCTION();

    void* controller = GetController();
    if (!controller)
        return "";

    auto name = static_cast<const char*>(g_pSDKSchema->GetPropPtr(controller, CBasePlayerController_m_iszPlayerName));
    return name ? name : "";
}

void* CPlayer::GetPawn()
{
    PROFILE_FUNCTION();

    return GetHandleEntity(GetController(), CBasePlayerController_m_hPawn);
}

void* CPlayer::GetPlayerPawn()
{
    PROFILE_FUNCTION();

    return GetHandleEntity(GetController(), CCSPlayerController_m_hPlayerPawn);
}

ListenOverride& CPlayer::GetListenOverride(int targetid)
{
    PROFILE_FUNCTION();

    return m_uListenMap[targetid];
}

VoiceFlagValue& CPlayer::GetVoiceFlags()
{
    PROFILE_FUNCTION();

    return m_uVoiceFlags;
}

CPlayerBitVec& CPlayer::GetSelfMutes()
{
    PROFILE_FUNCTION();

    return m_bvSelfMutes;
}

std::string CPlayer::GetIPAddress()
{
    PROFILE_FUNCTION();

    if (m_iPlayerId < 0 || m_iPlayerId >= MAX_PLAYERS)
        return "";

    auto pNetChan = g_pGameEngine->GetPlayerNetInfo(m_iPlayerId);
    if (!pNetChan)
        return "";

    return pNetChan->GetRemoteAddress().ToString(true);
}

void CPlayer::Kick(const std::string& sReason, int uReason)
{
    PROFILE_FUNCTION();

    g_pGameEngine->KickClient(m_iPlayerId, sReason.c_str(), (ENetworkDisconnectionReason)uReason);
}

BlockedTransmitInfo& CPlayer::GetBlockedTransmittingBits()
{
    PROFILE_FUNCTION();

    return m_bvBlockedTransmittingEntities;
}

void CPlayer::UpdateCenterMessage()
{
    PROFILE_FUNCTION();

    std::string menuText;
    {
        std::lock_guard lock(m_centerMenuMutex);
        menuText = m_sCenterMenuText;
    }

    const bool showMenu = !menuText.empty();
    const bool showMessage = !showMenu && m_centerMessageEndTime >= std::chrono::steady_clock::now();
    if (!showMenu && !showMessage)
    {
        m_centerMessageEndTime = {};
        return;
    }

    EnsureCenterMessageEvent();

    m_pCenterMessageEvent->SetString("loc_token", (showMenu ? menuText : m_sCenterMessageText).c_str());
    m_pCenterMessageEvent->SetInt("duration", 1);
    m_pCenterMessageEvent->SetInt("userid", m_iPlayerId);
    SendGameEvent(m_pCenterMessageEvent);
}

void CPlayer::UpdateButtons()
{
    PROFILE_FUNCTION();

    auto pawn = GetPawn();
    if (!pawn)
        return;

    auto movementServices = static_cast<void**>(g_pSDKSchema->GetPropPtr(pawn, CBasePlayerPawn_m_pMovementServices));
    if (!movementServices)
        return;

    auto buttons = g_pSDKSchema->GetPropPtr(*movementServices, CPlayer_MovementServices_m_nButtons);
    if(!buttons)
        return;

    auto states = static_cast<uint64_t*>(g_pSDKSchema->GetPropPtr(buttons, CInButtonState_m_pButtonStates));
    if (!states)
        return;

    const uint64_t newButtons = *states;
    if (newButtons == m_uPressedButtons)
        return;

    const bool extListens = g_ExtensionEvents.HasListeners(ExtensionEventKind::ClientKeyStateChanged);
    const auto managedCb = g_pOnClientKeyStateChangedCallback;
    if (extListens || managedCb)
    {
        uint64_t diff = m_uPressedButtons ^ newButtons;
        while (diff != 0)
        {
            const uint32_t bit = static_cast<uint32_t>(std::countr_zero(diff));
            diff &= (diff - 1);

            const bool isPressed = ((newButtons >> bit) & 1ULL) != 0;
            const sw_key_kind key = MapButtonToKeyKind(bit);

            if (extListens)
            {
                g_ExtensionEvents.DispatchGameVoid(
                    ExtensionEventKind::ClientKeyStateChanged,
                    [&](const ListenerCallEntry& e) {
                        if (e.abi_version == 1)
                        {
                            reinterpret_cast<sw_on_client_key_state_changed_00001_fn>(e.fn)(
                                m_iPlayerId,
                                key,
                                bit,
                                isPressed ? 1 : 0,
                                e.user_data
                            );
                        }
                    }
                );
            }

            if (managedCb && key != SW_KEY_UNKNOWN)
            {
                managedCb(m_iPlayerId, bit, isPressed);
            }
        }
    }

    m_uPressedButtons = newButtons;
}

void CPlayer::Think()
{
    PROFILE_FUNCTION();

    UpdateCenterMessage();
    UpdateButtons();
}

void CPlayer::RenderMenuCenterText(const std::string& text)
{
    PROFILE_FUNCTION();

    std::lock_guard lock(m_centerMenuMutex);
    m_sCenterMenuText = text;
}

void CPlayer::ClearRenderMenuCenterText()
{
    PROFILE_FUNCTION();

    std::lock_guard lock(m_centerMenuMutex);
    m_sCenterMenuText.clear();
}

bool CPlayer::HasMenuShown()
{
    PROFILE_FUNCTION();

    std::lock_guard lock(m_centerMenuMutex);
    return !m_sCenterMenuText.empty();
}

bool CPlayer::IsListeningGameEvent(int eventID)
{
    PROFILE_FUNCTION();

    std::lock_guard lock(m_listeningGameEventsMutex);
    return m_listeningGameEvents.IsBitSet(eventID);
}

void CPlayer::SetListeningGameEvents(CBitVector<8192>& eventIDs)
{
    PROFILE_FUNCTION();

    std::lock_guard lock(m_listeningGameEventsMutex);
    m_listeningGameEvents.CopyFrom(eventIDs);
}

void CPlayer::SendGameEvent(IGameEvent* event)
{
    PROFILE_FUNCTION();

    if(!event) return;

    auto msg = g_pGameNetworkMessages->FindNetworkMessageById(GE_Source1LegacyGameEvent);
    if(!msg) return;

    auto data = msg->AllocateMessage()->ToPB<CMsgSource1LegacyGameEvent>();
    CSingleUserRecipientFilter filter(m_iPlayerId);

    bypassPostEventAbstractHook = true;
    g_pGameEventManager->GetGameEventManager()->SerializeEvent(event, data);
    g_pGameEventSystem->PostEventAbstract(-1, false, &filter, msg, data, 0);
    delete data;
    bypassPostEventAbstractHook = false;
}

void CPlayer::SetUnauthorizedSteamID(uint64_t steamID)
{
    m_uUnauthorizedSteamID = steamID;
}

uint64_t CPlayer::GetUnauthorizedSteamID()
{
    return m_uUnauthorizedSteamID;
}

bool CPlayer::TryTransitionSteamAuthState(bool authorized)
{
    const SteamAuthState target = authorized ? SteamAuthState::Authorized : SteamAuthState::Failed;
    if (m_eSteamAuthState == target)
        return false;

    m_eSteamAuthState = target;
    return true;
}
