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

#ifndef src_api_server_players_player_h
#define src_api_server_players_player_h

#include <atomic>
#include <bit>
#include <cstdint>
#include <optional>
#include <string>

#include <api/engine/voicemanager/voicemanager.h>
#include <mutex>

#include <api/utils/bitvec.h>
#include <public/tier0/bitvec.h>
#include <public/const.h>
#include <public/game/igameevents.h>

#include "networkbasetypes.pb.h"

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

struct BlockedTransmitInfo
{
    static_assert(MAX_EDICTS == 16384, "BlockedTransmitInfo summaryMask assumes MAX_EDICTS == 16384");

    CBitVector<MAX_EDICTS> blockedTransmitBits;
    uint64_t summaryMask[4] = {};
    std::mutex mutex;
    std::atomic<int> blockedCount{0};
    int ownerSlot = -1;

    void Block(int entityidx)
    {
        if (entityidx < 0 || entityidx >= MAX_EDICTS) return;
        if (blockedTransmitBits.IsBitSet(entityidx)) return;
        blockedTransmitBits.Set(entityidx);
        const int qword = entityidx >> 6;
        summaryMask[qword >> 6] |= (1ULL << (qword & 63));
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
            summaryMask[qword >> 6] &= ~(1ULL << (qword & 63));
        }
        const int prev = blockedCount.fetch_sub(1, std::memory_order_release);
        if (prev == 1 && static_cast<uint32_t>(ownerSlot) < 64u)
        {
            g_BlockedTransmitPlayerMask.fetch_and(~(1ULL << ownerSlot), std::memory_order_release);
        }
    }

    void UnblockAll()
    {
        for (int s = 0; s < 4; ++s)
        {
            uint64_t m = summaryMask[s];
            while (m != 0)
            {
                const int bit = std::countr_zero(m);
                m &= (m - 1ULL);
                blockedTransmitBits.ClearQWordUnchecked((s << 6) + bit);
            }
            summaryMask[s] = 0ULL;
        }
        blockedCount.store(0, std::memory_order_release);
        if (static_cast<uint32_t>(ownerSlot) < 64u)
        {
            g_BlockedTransmitPlayerMask.fetch_and(~(1ULL << ownerSlot), std::memory_order_release);
        }
    }

    void FilterFast(CBitVector<MAX_EDICTS>& target) const noexcept
    {
        for (int s = 0; s < 4; ++s)
        {
            uint64_t m = summaryMask[s];
            while (m != 0)
            {
                const int bit = std::countr_zero(m);
                m &= (m - 1ULL);
                const int qword = (s << 6) + bit;
                target.MaskOutQWordUnchecked(qword, blockedTransmitBits.GetQWordUnchecked(qword));
            }
        }
    }
};

class IPlayer
{
public:
    virtual void Initialize(int playerid) = 0;
    virtual void Shutdown() = 0;

    virtual void SendMsg(MessageType type, const std::string& message, int duration) = 0;

    /** Player SDK Classes **/
    virtual void* GetController() = 0;
    virtual void* GetPawn() = 0;
    virtual void* GetPlayerPawn() = 0;
    virtual std::optional<int> GetTeam() = 0;
    virtual int32_t GetKills() = 0;
    virtual const char* GetName() = 0;

    /** Voice Manager **/
    virtual ListenOverride& GetListenOverride(int targetid) = 0;
    virtual VoiceFlagValue& GetVoiceFlags() = 0;
    virtual CPlayerBitVec& GetSelfMutes() = 0;

    /** Engine Stuff **/
    virtual std::string GetIPAddress() = 0;
    virtual void Kick(const std::string& sReason, int uReason) = 0;
    virtual void SetListeningGameEvents(CBitVector<8192>& eventIDs) = 0;
    virtual bool IsListeningGameEvent(int eventID) = 0;
    virtual void SendGameEvent(IGameEvent* event) = 0;
    virtual void SetUnauthorizedSteamID(uint64_t steamID) = 0;
    virtual uint64_t GetUnauthorizedSteamID() = 0;
    virtual bool TryTransitionSteamAuthState(bool authorized) = 0;

    /** Transmit Stuff **/
    virtual BlockedTransmitInfo& GetBlockedTransmittingBits() = 0;

    virtual void Think() = 0;

    /** Menus! **/
    virtual void RenderMenuCenterText(const std::string& text) = 0;
    virtual void ClearRenderMenuCenterText() = 0;
    virtual bool HasMenuShown() = 0;

};

#endif
