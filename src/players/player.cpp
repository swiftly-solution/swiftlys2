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

#include <players/manager.h>
#include <loggingsystem/loggingsystem.h>
#include <filesystem/filesystem.h>
#include <memory/gamedata/manager.h>
#include <memory/hooks/vfunction.h>
#include <schema/schema.h>

#include "player.h"

#include <entities/entitysystem.h>
#include <gameevents/gameevents.h>
#include <context/context.h>
#include <hasher/schema.h>
#include <public/tier0/recipientfilter.h>
#include <profiler/profiler.h>
#include <tools/chat.h>
#include <tools/string.h>

#include <public/engine2/igameeventsystem.h>
#include <public/networksystem/inetworkmessages.h>

#include <public/game/ehandle.h>

#include "gameevents.pb.h"
#include "usermessages.pb.h"
#include <events/event_manager.h>
#include <netmessages/netmessages.h>
#include <public/engine2/networkgameserverbase.h>
#include <public/engine2/serversideclient.h>
#include <events/events.h>

#include <algorithm>
#include <bit>
#include <iterator>
#include <vector>

static constexpr uint64_t CBaseEntity_m_iTeamNum = SchemaFieldHash("CBaseEntity", "m_iTeamNum");

static constexpr uint64_t CBasePlayerController_m_iszPlayerName = SchemaFieldHash("CBasePlayerController", "m_iszPlayerName");
static constexpr uint64_t CCSPlayerController_m_pActionTrackingServices = SchemaFieldHash("CCSPlayerController", "m_pActionTrackingServices");
static constexpr uint64_t CCSPlayer_ActionTrackingServices_m_matchStats = SchemaFieldHash("CCSPlayerController_ActionTrackingServices", "m_matchStats");
static constexpr uint64_t CSPerRoundStats_t_m_iKills = SchemaFieldHash("CSPerRoundStats_t", "m_iKills");

static constexpr uint64_t CBasePlayerController_m_hPawn = SchemaFieldHash("CBasePlayerController", "m_hPawn");
static constexpr uint64_t CCSPlayerController_m_hPlayerPawn = SchemaFieldHash("CCSPlayerController", "m_hPlayerPawn");

static constexpr uint64_t CBasePlayerPawn_m_pMovementServices = SchemaFieldHash("CBasePlayerPawn", "m_pMovementServices");
static constexpr uint64_t CPlayer_MovementServices_m_nButtons = SchemaFieldHash("CPlayer_MovementServices", "m_nButtons");
static constexpr uint64_t CInButtonState_m_pButtonStates = SchemaFieldHash("CInButtonState", "m_pButtonStates");

struct PlayerSchemaOffsets
{
    int32_t teamNum = -1;
    int32_t playerName = -1;
    int32_t actionTrackingServices = -1;
    int32_t matchStats = -1;
    int32_t kills = -1;
    int32_t pawn = -1;
    int32_t playerPawn = -1;
    int32_t movementServices = -1;
    int32_t buttons = -1;
    int32_t buttonStates = -1;
    bool resolved = false;
};

static PlayerSchemaOffsets s_PlayerOffsets;

static const PlayerSchemaOffsets& GetPlayerOffsets() noexcept
{
    if (!s_PlayerOffsets.resolved) [[unlikely]]
    {
        s_PlayerOffsets.teamNum = CSDKSchema::GetSDKSchema().GetOffset(CBaseEntity_m_iTeamNum);
        s_PlayerOffsets.playerName = CSDKSchema::GetSDKSchema().GetOffset(CBasePlayerController_m_iszPlayerName);
        s_PlayerOffsets.actionTrackingServices = CSDKSchema::GetSDKSchema().GetOffset(CCSPlayerController_m_pActionTrackingServices);
        s_PlayerOffsets.matchStats = CSDKSchema::GetSDKSchema().GetOffset(CCSPlayer_ActionTrackingServices_m_matchStats);
        s_PlayerOffsets.kills = CSDKSchema::GetSDKSchema().GetOffset(CSPerRoundStats_t_m_iKills);
        s_PlayerOffsets.pawn = CSDKSchema::GetSDKSchema().GetOffset(CBasePlayerController_m_hPawn);
        s_PlayerOffsets.playerPawn = CSDKSchema::GetSDKSchema().GetOffset(CCSPlayerController_m_hPlayerPawn);
        s_PlayerOffsets.movementServices = CSDKSchema::GetSDKSchema().GetOffset(CBasePlayerPawn_m_pMovementServices);
        s_PlayerOffsets.buttons = CSDKSchema::GetSDKSchema().GetOffset(CPlayer_MovementServices_m_nButtons);
        s_PlayerOffsets.buttonStates = CSDKSchema::GetSDKSchema().GetOffset(CInButtonState_m_pButtonStates);
        s_PlayerOffsets.resolved = s_PlayerOffsets.pawn >= 0 && s_PlayerOffsets.buttonStates >= 0;
    }
    return s_PlayerOffsets;
}

static void* GetHandleEntityAtOffset(void* owner, int32_t offset) noexcept
{
    if (!owner || offset < 0)
        return nullptr;
    auto* handle = reinterpret_cast<CHandle<CEntityInstance>*>(static_cast<uint8_t*>(owner) + offset);
    return handle->Get();
}

CServerSideClientBase* GetServerSideClient(int playerid)
{
    PROFILE_FUNCTION();

    auto gameserver = Context::GetContext().GetNetworkServerService()->GetIGameServer();
    return gameserver->m_Clients.Element(playerid);
}

void PostTextMsg(IRecipientFilter* filter, MessageType type, const std::string& message, std::optional<int> team)
{
    PROFILE_FUNCTION();

    std::string msg = message;
    Strings::RemoveHTMLTags(msg);
    if (type == MessageType::Console)
    {
        Chat::ClearColors(msg);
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
            msg = message;
            Chat::ProcessColor(msg, *team);
            if (startsWithColor)
                msg.insert(0, " ");
        }

        Strings::ExplodeToVector(msg, "[newline]", parts);
    }
    else
    {
        parts.push_back(std::move(msg));
    }

    static std::atomic<INetworkMessageInternal*> s_pTextMsgNetMsg{nullptr};
    auto* netmsg = s_pTextMsgNetMsg.load(std::memory_order_acquire);
    if (!netmsg) [[unlikely]]
    {
        netmsg = Context::GetContext().GetNetworkMessages()->FindNetworkMessageById(UM_TextMsg);
        if (!netmsg)
            return;
        s_pTextMsgNetMsg.store(netmsg, std::memory_order_release);
    }

    for (const auto& part : parts)
    {
        CNetMessagePB<CUserMessageTextMsg>* pmsg = netmsg->AllocateMessage()->ToPB<CUserMessageTextMsg>();
        pmsg->set_dest(static_cast<int>(type));
        pmsg->add_param(part);

        {
            ScopedBypassPostEventAbstractHook bypass;
            Context::GetContext().GetGameEventSystem()->PostEventAbstract(-1, false, filter, netmsg, pmsg, 0);
        }
        delete pmsg;
    }
}

static std::atomic<bool> s_bReusableEventInUse{false};
static CNetMessagePB<CMsgSource1LegacyGameEvent>* s_pReusableEventData = nullptr;

void CleanupReusableGameEventData()
{
    if (!s_bReusableEventInUse.exchange(true, std::memory_order_acquire))
    {
        if (s_pReusableEventData)
        {
            delete s_pReusableEventData;
            s_pReusableEventData = nullptr;
        }
        s_bReusableEventInUse.store(false, std::memory_order_release);
    }
}

void CPlayer::EnsureCenterMessageEvent()
{
    PROFILE_FUNCTION();

    if (!m_pCenterMessageEvent)
    {
        if (auto* gem = CEventManager::GetEventManager().GetGameEventManager())
        {
            m_pCenterMessageEvent = gem->CreateEvent("show_survival_respawn_status", true);
        }
    }
}

void CPlayer::Initialize(int playerid)
{
    PROFILE_FUNCTION();

    m_iPlayerId = playerid;
    m_bFakeClient = false;
    m_uUnauthorizedSteamID = 0;
    m_eSteamAuthState = SteamAuthState::Pending;
    std::fill(std::begin(m_uListenMap), std::end(m_uListenMap), ListenOverride::Listen_Default);
    m_uVoiceFlags = VoiceFlagValue::Speak_Normal;
    m_bvSelfMutes = {};
    {
        std::lock_guard lock(m_bvBlockedTransmittingEntities.mutex);
        m_bvBlockedTransmittingEntities.ownerSlot = playerid;
        m_bvBlockedTransmittingEntities.UnblockAll();
    }
    {
        std::lock_guard lock(m_listeningGameEventsMutex);
        m_listeningGameEvents.ClearAll();
    }
    m_uPressedButtons = 0;
    m_appliedCenterMenuVersion = 0;
    m_bCenterContentDirty = false;
    m_bCenterEventNeedsInit = true;
    m_centerMessageEndTime = {};
    m_sCenterMessageText.clear();
    m_sCenterMenuScratch.clear();
    if (static_cast<uint32_t>(playerid) < 64u)
    {
        g_CustomVoicePlayerMask.fetch_and(~(1ULL << playerid), std::memory_order_release);
    }

    EnsureCenterMessageEvent();

    {
        std::lock_guard lock(m_centerMenuMutex);
        m_sCenterMenuText.clear();
        m_bHasCenterDisplay.store(false, std::memory_order_relaxed);
        m_bHasCenterMessage.store(false, std::memory_order_relaxed);
        m_centerMenuVersion.store(0, std::memory_order_relaxed);
        m_bConnected.store(true, std::memory_order_release);
    }
}

void CPlayer::Shutdown()
{
    PROFILE_FUNCTION();

    {
        std::lock_guard lock(m_centerMenuMutex);
        m_bConnected.store(false, std::memory_order_release);
        m_sCenterMenuText.clear();
        m_bHasCenterDisplay.store(false, std::memory_order_release);
        m_bHasCenterMessage.store(false, std::memory_order_release);
        m_centerMenuVersion.store(0, std::memory_order_release);
    }

    {
        std::lock_guard lock(m_bvBlockedTransmittingEntities.mutex);
        m_bvBlockedTransmittingEntities.UnblockAll();
        m_bvBlockedTransmittingEntities.ownerSlot = -1;
    }
    if (static_cast<uint32_t>(m_iPlayerId) < 64u)
    {
        g_CustomVoicePlayerMask.fetch_and(~(1ULL << m_iPlayerId), std::memory_order_release);
    }

    m_iPlayerId = -1;
    m_bFakeClient = false;
    m_uUnauthorizedSteamID = 0;
    m_eSteamAuthState = SteamAuthState::Pending;
    std::fill(std::begin(m_uListenMap), std::end(m_uListenMap), ListenOverride::Listen_Default);
    m_uVoiceFlags = VoiceFlagValue::Speak_Normal;
    m_bvSelfMutes = {};
    {
        std::lock_guard lock(m_listeningGameEventsMutex);
        m_listeningGameEvents.ClearAll();
    }
    m_uPressedButtons = 0;
    m_appliedCenterMenuVersion = 0;
    m_bCenterContentDirty = false;
    m_bCenterEventNeedsInit = true;
    m_centerMessageEndTime = {};
    m_sCenterMessageText.clear();
    m_sCenterMenuScratch.clear();

    if (m_pCenterMessageEvent)
    {
        if (auto* gem = CEventManager::GetEventManager().GetGameEventManager())
        {
            gem->FreeEvent(m_pCenterMessageEvent);
        }
        m_pCenterMessageEvent = nullptr;
    }
}

void CPlayer::SendMsg(MessageType type, const std::string& message, int duration)
{
    PROFILE_FUNCTION();

    if (type == MessageType::CenterHTML)
    {
        if (message.empty())
        {
            m_centerMessageEndTime = {};
            m_sCenterMessageText.clear();
            m_bCenterContentDirty = true;
            std::lock_guard lock(m_centerMenuMutex);
            m_bHasCenterMessage.store(false, std::memory_order_release);
            m_bHasCenterDisplay.store(m_bConnected.load(std::memory_order_acquire) && !m_sCenterMenuText.empty(), std::memory_order_release);
        }
        else
        {
            m_centerMessageEndTime = std::chrono::steady_clock::now() + std::chrono::milliseconds(duration);
            m_sCenterMessageText = message;
            m_bCenterContentDirty = true;
            std::lock_guard lock(m_centerMenuMutex);
            if (!m_bConnected.load(std::memory_order_acquire))
                return;
            m_bHasCenterMessage.store(true, std::memory_order_release);
            m_bHasCenterDisplay.store(true, std::memory_order_release);
        }
        return;
    }

    CSingleUserRecipientFilter filter(m_iPlayerId);
    PostTextMsg(&filter, type, message, GetTeam());
}

void* CPlayer::GetController()
{
    PROFILE_FUNCTION();

    auto entitySystem = CEntSystem::GetEntSystem().GetEntitySystem();
    if (!entitySystem)
        return nullptr;

    return entitySystem->GetEntityInstance(CEntityIndex(m_iPlayerId + 1));
}

int CPlayer::ReadTeamNum() noexcept
{
    void* controller = GetController();
    if (!controller)
        return -1;

    const auto& offs = GetPlayerOffsets();
    if (offs.teamNum < 0)
        return -1;

    return *reinterpret_cast<const int*>(static_cast<const uint8_t*>(controller) + offs.teamNum);
}

std::optional<int> CPlayer::GetTeam()
{
    PROFILE_FUNCTION();

    const int team = ReadTeamNum();
    return team >= 0 ? std::optional<int>(team) : std::nullopt;
}

int32_t CPlayer::GetKills()
{
    PROFILE_FUNCTION();

    void* controller = GetController();
    if (!controller)
        return 0;

    const auto& offs = GetPlayerOffsets();
    if (offs.actionTrackingServices < 0 || offs.matchStats < 0 || offs.kills < 0)
        return 0;

    void* services = *reinterpret_cast<void* const*>(static_cast<const uint8_t*>(controller) + offs.actionTrackingServices);
    if (!services)
        return 0;

    const uint8_t* matchStats = static_cast<const uint8_t*>(services) + offs.matchStats;
    return *reinterpret_cast<const int32_t*>(matchStats + offs.kills);
}

const char* CPlayer::GetName()
{
    PROFILE_FUNCTION();

    void* controller = GetController();
    if (!controller)
        return "";

    const auto& offs = GetPlayerOffsets();
    if (offs.playerName < 0)
        return "";

    return reinterpret_cast<const char*>(static_cast<const uint8_t*>(controller) + offs.playerName);
}

void* CPlayer::GetPawn()
{
    PROFILE_FUNCTION();

    return GetHandleEntityAtOffset(GetController(), GetPlayerOffsets().pawn);
}

void* CPlayer::GetPlayerPawn()
{
    PROFILE_FUNCTION();

    return GetHandleEntityAtOffset(GetController(), GetPlayerOffsets().playerPawn);
}

void CPlayer::RefreshCustomVoiceState() noexcept
{
    if (static_cast<uint32_t>(m_iPlayerId) >= 64u)
        return;

    bool custom = (m_uVoiceFlags != VoiceFlagValue::Speak_Normal) || !m_bvSelfMutes.IsAllClear();
    if (!custom)
    {
        for (int i = 0; i < 66; ++i)
        {
            if (m_uListenMap[i] != ListenOverride::Listen_Default)
            {
                custom = true;
                break;
            }
        }
    }

    if (custom)
        g_CustomVoicePlayerMask.fetch_or(1ULL << m_iPlayerId, std::memory_order_release);
    else
        g_CustomVoicePlayerMask.fetch_and(~(1ULL << m_iPlayerId), std::memory_order_release);
}

std::string CPlayer::GetIPAddress()
{
    PROFILE_FUNCTION();

    if (m_iPlayerId < 0 || m_iPlayerId >= MAX_PLAYERS)
        return "";

    auto pNetChan = Context::GetContext().GetGameEngine()->GetPlayerNetInfo(m_iPlayerId);
    if (!pNetChan)
        return "";

    return pNetChan->GetRemoteAddress().ToString(true);
}

void CPlayer::Kick(const std::string& sReason, int uReason)
{
    PROFILE_FUNCTION();

    Context::GetContext().GetGameEngine()->KickClient(m_iPlayerId, sReason.c_str(), (ENetworkDisconnectionReason)uReason);
}

void CPlayer::UpdateCenterMessage()
{
    PROFILE_FUNCTION();

    if (!m_bHasCenterDisplay.load(std::memory_order_acquire)) [[likely]]
        return;

    bool contentChanged = m_bCenterContentDirty;
    m_bCenterContentDirty = false;

    const uint64_t ver = m_centerMenuVersion.load(std::memory_order_acquire);
    if (ver != m_appliedCenterMenuVersion) [[unlikely]]
    {
        std::lock_guard lock(m_centerMenuMutex);
        m_sCenterMenuScratch.assign(m_sCenterMenuText);
        m_appliedCenterMenuVersion = m_centerMenuVersion.load(std::memory_order_relaxed);
        contentChanged = true;
    }

    const bool showMenu = !m_sCenterMenuScratch.empty();
    bool showMessage = false;
    if (!showMenu && m_bHasCenterMessage.load(std::memory_order_acquire))
    {
        showMessage = m_centerMessageEndTime != std::chrono::steady_clock::time_point{} && m_centerMessageEndTime >= std::chrono::steady_clock::now();
    }

    if (!showMenu && !showMessage)
    {
        m_centerMessageEndTime = {};
        std::lock_guard lock(m_centerMenuMutex);
        m_bHasCenterMessage.store(false, std::memory_order_release);
        if (m_sCenterMenuText.empty())
        {
            m_bHasCenterDisplay.store(false, std::memory_order_release);
        }
        return;
    }

    EnsureCenterMessageEvent();
    if (!m_pCenterMessageEvent)
        return;

    if (contentChanged || m_bCenterEventNeedsInit)
    {
        m_pCenterMessageEvent->SetString("loc_token", (showMenu ? m_sCenterMenuScratch : m_sCenterMessageText).c_str());
        m_pCenterMessageEvent->SetInt("duration", 1);
        m_pCenterMessageEvent->SetInt("userid", m_iPlayerId);
        m_bCenterEventNeedsInit = false;
    }

    SendGameEvent(m_pCenterMessageEvent);
}

bool CPlayer::TryReadCurrentButtonsMask(uint64_t& outMask) noexcept
{
    void* pawn = GetPawn();
    if (!pawn)
        return false;

    const auto& offs = GetPlayerOffsets();
    if (offs.movementServices < 0 || offs.buttons < 0 || offs.buttonStates < 0)
        return false;

    void* movementServices = *reinterpret_cast<void* const*>(static_cast<const uint8_t*>(pawn) + offs.movementServices);
    if (!movementServices)
        return false;

    const uint8_t* buttons = static_cast<const uint8_t*>(movementServices) + offs.buttons;
    outMask = *reinterpret_cast<const uint64_t*>(buttons + offs.buttonStates);
    return true;
}

void CPlayer::SyncButtonsSnapshot() noexcept
{
    uint64_t mask = 0;
    m_uPressedButtons = TryReadCurrentButtonsMask(mask) ? mask : 0;
}

void CPlayer::UpdateButtons()
{
    PROFILE_FUNCTION();

    uint64_t newButtons = 0;
    if (!TryReadCurrentButtonsMask(newButtons))
        return;
    if (newButtons == m_uPressedButtons) [[likely]]
        return;

    const bool extListens = g_ExtensionEvent.HasListeners(ExtensionEventKind::ClientKeyStateChanged);
    const auto managedCb = std::atomic_ref(g_pOnClientKeyStateChangedCallback).load(std::memory_order_acquire);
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
                g_ExtensionEvent.DispatchGameVoid(ExtensionEventKind::ClientKeyStateChanged,
                                                  [&](const ListenerCallEntry& e)
                                                  {
                                                      if (e.abi_version == 1)
                                                      {
                                                          reinterpret_cast<sw_on_client_key_state_changed_00001_fn>(e.fn)(m_iPlayerId, key, bit, isPressed ? 1 : 0, e.user_data);
                                                      }
                                                  });
            }

            if (managedCb && key != SW_KEY_UNKNOWN)
            {
                managedCb(m_iPlayerId, bit, isPressed);
            }
        }
    }

    m_uPressedButtons = newButtons;
}

void CPlayer::Think(bool hasKeyStateListeners)
{
    UpdateCenterMessage();
    if (hasKeyStateListeners)
    {
        UpdateButtons();
    }
}

void CPlayer::RenderMenuCenterText(const std::string& text)
{
    PROFILE_FUNCTION();

    std::lock_guard lock(m_centerMenuMutex);
    if (!m_bConnected.load(std::memory_order_acquire))
        return;

    if (m_sCenterMenuText != text)
    {
        m_sCenterMenuText = text;
        m_centerMenuVersion.fetch_add(1, std::memory_order_release);
    }

    if (!text.empty())
    {
        m_bHasCenterDisplay.store(true, std::memory_order_release);
    }
    else if (!m_bHasCenterMessage.load(std::memory_order_acquire))
    {
        m_bHasCenterDisplay.store(false, std::memory_order_release);
    }
}

void CPlayer::ClearRenderMenuCenterText()
{
    PROFILE_FUNCTION();

    std::lock_guard lock(m_centerMenuMutex);
    if (!m_sCenterMenuText.empty())
    {
        m_sCenterMenuText.clear();
        m_centerMenuVersion.fetch_add(1, std::memory_order_release);
    }

    if (!m_bHasCenterMessage.load(std::memory_order_acquire))
    {
        m_bHasCenterDisplay.store(false, std::memory_order_release);
    }
}

bool CPlayer::HasMenuShown()
{
    PROFILE_FUNCTION();

    std::lock_guard lock(m_centerMenuMutex);
    return m_bConnected.load(std::memory_order_acquire) && !m_sCenterMenuText.empty();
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

void SendGameEventToPlayerMask(IGameEvent* event, uint64_t playerMask)
{
    PROFILE_FUNCTION();

    if (!event || playerMask == 0)
        return;

    static std::atomic<INetworkMessageInternal*> s_pLegacyGameEventNetMsg{nullptr};
    auto* msg = s_pLegacyGameEventNetMsg.load(std::memory_order_acquire);
    if (!msg) [[unlikely]]
    {
        msg = Context::GetContext().GetNetworkMessages()->FindNetworkMessageById(GE_Source1LegacyGameEvent);
        if (!msg)
            return;
        s_pLegacyGameEventNetMsg.store(msg, std::memory_order_release);
    }

    CNetMessagePB<CMsgSource1LegacyGameEvent>* data = nullptr;
    const bool acquiredReusable = !s_bReusableEventInUse.exchange(true, std::memory_order_acquire);
    if (acquiredReusable)
    {
        if (!s_pReusableEventData) [[unlikely]]
        {
            s_pReusableEventData = msg->AllocateMessage()->ToPB<CMsgSource1LegacyGameEvent>();
        }
        else
        {
            s_pReusableEventData->Clear();
        }
        data = s_pReusableEventData;
    }
    else
    {
        data = msg->AllocateMessage()->ToPB<CMsgSource1LegacyGameEvent>();
    }

    CRecipientFilter filter;
    *reinterpret_cast<uint64_t*>(const_cast<uint32_t*>(filter.GetRecipients().Base())) = playerMask;

    {
        ScopedBypassPostEventAbstractHook bypass;
        CEventManager::GetEventManager().GetGameEventManager()->SerializeEvent(event, data);
        Context::GetContext().GetGameEventSystem()->PostEventAbstract(-1, false, &filter, msg, data, 0);
    }

    if (acquiredReusable)
    {
        s_bReusableEventInUse.store(false, std::memory_order_release);
    }
    else
    {
        delete data;
    }
}

void CPlayer::SendGameEvent(IGameEvent* event)
{
    PROFILE_FUNCTION();

    if (!event || static_cast<uint32_t>(m_iPlayerId) >= 64u)
        return;
    SendGameEventToPlayerMask(event, 1ULL << m_iPlayerId);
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
