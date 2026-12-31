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

#include "netmessages.h"

#include "cstrike15_usermessages.pb.h"
#include "gameevents.pb.h"

#include <memory/gamedata/manager.h>
#include <shared/hookresult.h>
#include <platform/platform.h>
#include <profiler/profiler.h>

#include <memory/hooks/function.h>
#include <memory/hooks/vfunction.h>

#include <public/engine2/serversideclient.h>

#include <cstdint>
#include <functional>
#include <string>
#include <utility>

static constexpr uintptr_t kProtoToNetMessageOffset = 48;

static thread_local int tl_bypassPostEventAbstractHookDepth = 0;

bool IsPostEventAbstractHookBypassed() noexcept
{
    return tl_bypassPostEventAbstractHookDepth > 0;
}

ScopedBypassPostEventAbstractHook::ScopedBypassPostEventAbstractHook() noexcept
{
    ++tl_bypassPostEventAbstractHookDepth;
}

ScopedBypassPostEventAbstractHook::~ScopedBypassPostEventAbstractHook() noexcept
{
    --tl_bypassPostEventAbstractHookDepth;
}

static std::function<int(uint64_t*, int, void*)> g_fnServerMessageSendHandler;
static std::function<int(int, int, void*)> g_fnClientMessageSendHandler;
static std::function<int(int, int, void*)> g_fnServerMessageInternalSendHandler;
static std::function<void(int, CBitVector<8192>&)> g_fnListenEventsHandler;

static bool FilterMessage(void* client, CNetMessage* cMsg, INetChannel* netchan);
static void PostEventAbstractHook(void* _this, CSplitScreenSlot nSlot, bool bLocalOnly, int nClientCount, const uint64* clients,
    INetworkMessageInternal* pEvent, const CNetMessage* pData, unsigned long nSize, NetChannelBufType_t bufType);

static bool SendNetMessage(CServerSideClient* client, CNetMessage* pData, NetChannelBufType_t bufType);

FunctionHook g_FilterMessageHook(reinterpret_cast<void*>(FilterMessage), "INetworkMessageProcessingPreFilter::FilterMessage");
VFunctionHook g_PostEventAbstractHook(reinterpret_cast<void*>(PostEventAbstractHook), "engine2", "CGameEventSystem", "CGameEventSystem::PostEventAbstract");
VFunctionHook g_SendNetMessageHook(reinterpret_cast<void*>(SendNetMessage), "engine2", "CServerSideClient", "CServerSideClient::SendNetMessage");

template <typename T>
static int DispatchClientUserMessage(int playerid, int messageid, const std::string& payload)
{
    PROFILE_FUNCTION();

    if (!CNetMessages::GetNetMessages().IsMessageRegistered(NetMessageHook_Client, messageid)) return 0;

    T innerMessage;
    if (!innerMessage.ParseFromString(payload)) return 0;

    auto innerHandle = reinterpret_cast<void*>(reinterpret_cast<uintptr_t>(&innerMessage) - kProtoToNetMessageOffset);
    return g_fnClientMessageSendHandler(playerid, messageid, innerHandle);
}

static int DispatchClientUserMessage(int playerid, const CSVCMsg_UserMessage& userMessage)
{
    PROFILE_FUNCTION();

    const auto& payload = userMessage.msg_data();

    switch (userMessage.msg_type())
    {
        case CS_UM_DisconnectToLobby:
            return DispatchClientUserMessage<CCSUsrMsg_DisconnectToLobby>(playerid, CS_UM_DisconnectToLobby, payload);
        case CS_UM_PlayerDecalDigitalSignature:
            return DispatchClientUserMessage<CCSUsrMsg_PlayerDecalDigitalSignature>(playerid, CS_UM_PlayerDecalDigitalSignature, payload);
        case CS_UM_CounterStrafe:
            return DispatchClientUserMessage<CCSUsrMsg_CounterStrafe>(playerid, CS_UM_CounterStrafe, payload);
        case CS_UM_CustomHudClicked:
            return DispatchClientUserMessage<CCSUsrMsg_CustomHudClicked>(playerid, CS_UM_CustomHudClicked, payload);
        default:
            return 0;
    }
}

static bool SendNetMessage(CServerSideClient* client, CNetMessage* pData, NetChannelBufType_t bufType)
{
    PROFILE_FUNCTION();

    if (CNetMessages::GetNetMessages().HasAnyHooks(NetMessageHook_ServerInternal) && client && pData && g_fnServerMessageInternalSendHandler) [[unlikely]]
    {
        int msgid = pData->GetNetMessage()->m_MessageId;
        if (CNetMessages::GetNetMessages().IsMessageRegistered(NetMessageHook_ServerInternal, msgid))
        {
            auto playerid = client->GetPlayerSlot().Get();

            auto res = g_fnServerMessageInternalSendHandler(playerid, msgid, pData);
            if (res == HookResult_Stop || res == HookResult_CancelOriginal) return true;
        }
    }

    PROFILE_PAUSE();

    return reinterpret_cast<decltype(&SendNetMessage)>(g_SendNetMessageHook.GetOriginal())(client, pData, bufType);
}

static bool FilterMessage(void* client, CNetMessage* cMsg, INetChannel* netchan)
{
    PROFILE_FUNCTION();

    if (client && cMsg)
    {
        static int s_PlayerSlotOffset = -999999;
        if (s_PlayerSlotOffset == -999999) [[unlikely]]
        {
            s_PlayerSlotOffset = static_cast<int>(GameDataManager::GetGameDataManager().GetOffsets().Fetch("CServerSideClientBase::m_nClientSlot")) - WIN_LINUX(8, 48);
        }

        const int msgid = cMsg->GetNetMessage()->m_MessageId;

        if (msgid == GE_Source1LegacyListenEvents) [[unlikely]]
        {
            const int playerid = *reinterpret_cast<const int*>(reinterpret_cast<uintptr_t>(client) + s_PlayerSlotOffset);
            auto msg = static_cast<CMsgSource1LegacyListenEvents*>(cMsg->AsProto());
            CBitVector<8192> eventIDs = {};
            auto eventArrayBits = msg->mutable_eventarraybits();
            for (int i = 0; i < eventArrayBits->size(); i++)
                eventIDs.SetDWord(i, eventArrayBits->Get(i));

            if (g_fnListenEventsHandler)
                g_fnListenEventsHandler(playerid, eventIDs);
        }

        if (CNetMessages::GetNetMessages().HasAnyHooks(NetMessageHook_Client) && g_fnClientMessageSendHandler)
        {
            bool stopOriginal = false;

            if (CNetMessages::GetNetMessages().IsMessageRegistered(NetMessageHook_Client, msgid))
            {
                const int playerid = *reinterpret_cast<const int*>(reinterpret_cast<uintptr_t>(client) + s_PlayerSlotOffset);
                auto res = g_fnClientMessageSendHandler(playerid, msgid, cMsg);
                if (res == HookResult_Stop) return true;
                if (res == HookResult_CancelOriginal) stopOriginal = true;
            }

            if (msgid == svc_UserMessage)
            {
                auto userMessage = static_cast<CSVCMsg_UserMessage*>(cMsg->AsProto());
                if (userMessage)
                {
                    const int playerid = *reinterpret_cast<const int*>(reinterpret_cast<uintptr_t>(client) + s_PlayerSlotOffset);
                    auto innerResult = DispatchClientUserMessage(playerid, *userMessage);
                    if (innerResult == HookResult_Stop) return true;
                    if (innerResult == HookResult_CancelOriginal) stopOriginal = true;
                }
            }

            if (stopOriginal) return true;
        }
    }

    PROFILE_PAUSE();

    return reinterpret_cast<decltype(&FilterMessage)>(g_FilterMessageHook.GetOriginal())(client, cMsg, netchan);
}

static void PostEventAbstractHook(void* _this, CSplitScreenSlot nSlot, bool bLocalOnly, int nClientCount, const uint64* clients, INetworkMessageInternal* pEvent, const CNetMessage* pData, unsigned long nSize, NetChannelBufType_t bufType)
{
    PROFILE_FUNCTION();

    if (!IsPostEventAbstractHookBypassed() && CNetMessages::GetNetMessages().HasAnyHooks(NetMessageHook_Server) && clients && pEvent && pData && g_fnServerMessageSendHandler) [[unlikely]]
    {
        int msgid = pEvent->m_MessageId;
        if (CNetMessages::GetNetMessages().IsMessageRegistered(NetMessageHook_Server, msgid))
        {
            auto playermask = reinterpret_cast<uint64_t*>(const_cast<uint64*>(clients));
            auto msg = const_cast<CNetMessage*>(pData);

            auto res = g_fnServerMessageSendHandler(playermask, msgid, msg);
            if (res == HookResult_Stop || res == HookResult_CancelOriginal) return;
        }
    }

    PROFILE_PAUSE();

    reinterpret_cast<decltype(&PostEventAbstractHook)>(g_PostEventAbstractHook.GetOriginal())(_this, nSlot, bLocalOnly, nClientCount, clients, pEvent, pData, nSize, bufType);
}

bool CNetMessages::IsValidHook(NetMessageHookType type, int messageid)
{
    PROFILE_FUNCTION();

    return type >= 0 && type < NetMessageHook_Count && messageid >= 0 && messageid < MESSAGE_COUNT;
}

void CNetMessages::RegisterMessageHook(NetMessageHookType type, int messageid)
{
    PROFILE_FUNCTION();

    if (!IsValidHook(type, messageid)) return;

    const uint64_t bit = 1ULL << (messageid & 63);
    const uint64_t prev = m_registeredMessages[type][messageid >> 6].fetch_or(bit, std::memory_order_release);
    if ((prev & bit) == 0)
        m_activeHookCounts[type].fetch_add(1, std::memory_order_release);
}

void CNetMessages::UnregisterMessageHook(NetMessageHookType type, int messageid)
{
    PROFILE_FUNCTION();

    if (!IsValidHook(type, messageid)) return;

    const uint64_t bit = 1ULL << (messageid & 63);
    const uint64_t prev = m_registeredMessages[type][messageid >> 6].fetch_and(~bit, std::memory_order_release);
    if ((prev & bit) != 0)
        m_activeHookCounts[type].fetch_sub(1, std::memory_order_release);
}

void CNetMessages::SetServerMessageSendHandler(std::function<int(uint64_t*, int, void*)> handler)
{
    PROFILE_FUNCTION();

    g_fnServerMessageSendHandler = std::move(handler);
}

void CNetMessages::SetClientMessageSendHandler(std::function<int(int, int, void*)> handler)
{
    PROFILE_FUNCTION();

    g_fnClientMessageSendHandler = std::move(handler);
}

void CNetMessages::SetServerMessageInternalSendHandler(std::function<int(int, int, void*)> handler)
{
    PROFILE_FUNCTION();

    g_fnServerMessageInternalSendHandler = std::move(handler);
}

CNetMessages& CNetMessages::GetNetMessages()
{
    static CNetMessages netMessages;
    return netMessages;
}

void CNetMessages::SetListenEventsHandler(std::function<void(int, CBitVector<8192>&)> handler)
{
    g_fnListenEventsHandler = std::move(handler);
}
