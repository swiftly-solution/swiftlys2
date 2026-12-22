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

#ifndef src_server_players_player_h
#define src_server_players_player_h

#include <engine/voicemanager/voicemanager.h>
#include <utils/bitvec.h>

#include <public/const.h>
#include <public/game/igameevents.h>
#include <public/tier0/bitvec.h>
#include <public/tier0/recipientfilter.h>

#include "networkbasetypes.pb.h"

#include <atomic>
#include <bit>
#include <chrono>
#include <cstdint>
#include <mutex>
#include <optional>
#include <string>

enum MessageType : uint8_t
{
    Notify = 1,
    Console = 2,
    Chat = 3,
    Center = 4,
    ChatEOT = 5,
    Alert = 6,
    CenterHTML = 100,
};

extern std::atomic<uint64_t> g_BlockedTransmitPlayerMask;
extern std::atomic<uint64_t> g_CustomVoicePlayerMask;

struct BlockedTransmitInfo
{
    static constexpr int NUM_QWORDS = (MAX_EDICTS + 63) >> 6;

    CBitVector<MAX_EDICTS> blockedTransmitBits;
    CBitVector<NUM_QWORDS> activeQWords;
    std::mutex mutex;
    std::atomic<int> blockedCount{0};
    int ownerSlot = -1;

    void Block(int entityidx)
    {
        if (entityidx < 0 || entityidx >= MAX_EDICTS) return;
        if (blockedTransmitBits.IsBitSet(entityidx)) return;
        blockedTransmitBits.Set(entityidx);
        activeQWords.Set(entityidx >> 6);
        const int prev = blockedCount.fetch_add(1, std::memory_order_release);
        if (prev == 0 && static_cast<uint32_t>(ownerSlot) < 64u)
        {
            g_BlockedTransmitPlayerMask.fetch_or(1ULL << ownerSlot, std::memory_order_release);
        }
    }

    void Unblock(int entityidx)
    {
        if (entityidx < 0 || entityidx >= MAX_EDICTS) return;
        if (!blockedTransmitBits.IsBitSet(entityidx)) return;
        blockedTransmitBits.Clear(entityidx);
        const int qword = entityidx >> 6;
        if (blockedTransmitBits.GetQWordUnchecked(qword) == 0ULL)
        {
            activeQWords.Clear(qword);
        }
        const int prev = blockedCount.fetch_sub(1, std::memory_order_release);
        if (prev == 1 && static_cast<uint32_t>(ownerSlot) < 64u)
        {
            g_BlockedTransmitPlayerMask.fetch_and(~(1ULL << ownerSlot), std::memory_order_release);
        }
    }

    void UnblockAll()
    {
        activeQWords.ForEachSetBit([this](int qword) {
            blockedTransmitBits.ClearQWordUnchecked(qword);
        });
        activeQWords.ClearAll();
        blockedCount.store(0, std::memory_order_release);
        if (static_cast<uint32_t>(ownerSlot) < 64u)
        {
            g_BlockedTransmitPlayerMask.fetch_and(~(1ULL << ownerSlot), std::memory_order_release);
        }
    }

    // Moves the blocked entities from the transmit set to the non-transmit set. The game has already filled the
    // non-transmit set by now, and the client deletes an entity that is in neither. If it is unblocked before the client
    // acknowledges that snapshot, the server still sends a delta for it and the client aborts with
    // "CopyExistingEntity: missing client entity".
    void Filter(CBitVector<MAX_EDICTS>& transmit, CBitVector<MAX_EDICTS>& nonTransmit) const noexcept
    {
        activeQWords.ForEachSetBit([&](int qword) {
            const uint64_t withheld = transmit.GetQWordUnchecked(qword) & blockedTransmitBits.GetQWordUnchecked(qword);
            transmit.MaskOutQWordUnchecked(qword, withheld);
            nonTransmit.MergeQWordUnchecked(qword, withheld);
        });
    }
};

void PostTextMsg(IRecipientFilter* filter, MessageType type, const std::string& message, std::optional<int> team);
void SendGameEventToPlayerMask(IGameEvent* event, uint64_t playerMask);
void CleanupReusableGameEventData();

class CPlayer
{
public:
    void Initialize(int playerid);
    void Shutdown();

    bool IsConnected() const noexcept
    {
        return m_bConnected.load(std::memory_order_acquire);
    }

    void SendMsg(MessageType type, const std::string& message, int duration);

    /** Player SDK Classes **/
    void* GetController();
    void* GetPawn();
    void* GetPlayerPawn();
    std::optional<int> GetTeam();
    int ReadTeamNum() noexcept;
    int32_t GetKills();
    const char* GetName();

    /** Voice Manager **/
    ListenOverride GetListenOverride(int targetid) const noexcept
    {
        return static_cast<uint32_t>(targetid) < 66u ? m_uListenMap[targetid] : ListenOverride::Listen_Default;
    }
    void SetListenOverride(int targetid, ListenOverride value) noexcept
    {
        if (static_cast<uint32_t>(targetid) < 66u) m_uListenMap[targetid] = value;
    }
    VoiceFlagValue& GetVoiceFlags() noexcept { return m_uVoiceFlags; }
    VoiceFlagValue GetVoiceFlags() const noexcept { return m_uVoiceFlags; }
    CPlayerBitVec& GetSelfMutes() noexcept { return m_bvSelfMutes; }
    bool IsSelfMuted(int targetid) const noexcept
    {
        return static_cast<uint32_t>(targetid) < 64u && m_bvSelfMutes.IsBitSet(targetid);
    }
    void RefreshCustomVoiceState() noexcept;

    /** Engine Stuff **/
    std::string GetIPAddress();
    void Kick(const std::string& sReason, int uReason);
    void SetListeningGameEvents(CBitVector<8192>& eventIDs);
    bool IsListeningGameEvent(int eventID);
    void SendGameEvent(IGameEvent* event);
    void SetUnauthorizedSteamID(uint64_t steamID);
    uint64_t GetUnauthorizedSteamID();
    bool TryTransitionSteamAuthState(bool authorized);
    void SetFakeClient(bool fake) noexcept { m_bFakeClient = fake; }
    bool IsFakeClient() const noexcept { return m_bFakeClient; }

    /** Transmit Stuff **/
    BlockedTransmitInfo& GetBlockedTransmittingBits() noexcept { return m_bvBlockedTransmittingEntities; }

    void Think(bool hasKeyStateListeners = true);
    void SyncButtonsSnapshot() noexcept;

    /** Menus! **/
    void RenderMenuCenterText(const std::string& text);
    void ClearRenderMenuCenterText();
    bool HasMenuShown();

private:
    void UpdateCenterMessage();
    void UpdateButtons();
    bool TryReadCurrentButtonsMask(uint64_t& outMask) noexcept;
    void EnsureCenterMessageEvent();

    enum class SteamAuthState : uint8_t
    {
        Pending = 0,
        Authorized = 1,
        Failed = 2,
    };

    int m_iPlayerId = -1;
    std::atomic<bool> m_bConnected{false};
    bool m_bFakeClient = false;
    uint64_t m_uUnauthorizedSteamID = 0;
    SteamAuthState m_eSteamAuthState = SteamAuthState::Pending;

    ListenOverride m_uListenMap[66] = {};
    VoiceFlagValue m_uVoiceFlags = VoiceFlagValue::Speak_Normal;
    CPlayerBitVec m_bvSelfMutes = {};

    BlockedTransmitInfo m_bvBlockedTransmittingEntities = {};
    uint64_t m_uPressedButtons = 0;

    std::atomic<bool> m_bHasCenterDisplay{false};
    std::atomic<bool> m_bHasCenterMessage{false};
    std::atomic<uint64_t> m_centerMenuVersion{0};
    uint64_t m_appliedCenterMenuVersion = 0;
    bool m_bCenterContentDirty = false;
    bool m_bCenterEventNeedsInit = true;
    std::chrono::steady_clock::time_point m_centerMessageEndTime;
    std::string m_sCenterMessageText;
    std::string m_sCenterMenuScratch;
    IGameEvent* m_pCenterMessageEvent = nullptr;

    std::mutex m_centerMenuMutex;
    std::string m_sCenterMenuText;

    std::mutex m_listeningGameEventsMutex;
    CBitVector<8192> m_listeningGameEvents = {};
};

#endif
