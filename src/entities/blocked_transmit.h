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

#ifndef _src_entities_blocked_transmit_h
#define _src_entities_blocked_transmit_h

#include <public/const.h>
#include <public/tier0/bitvec.h>
#include <utils/bitvec.h>

#include <atomic>
#include <cstdint>
#include <mutex>

// Entities a player blocks from transmitting. The mask has a bit for every player that blocks at least one entity.
extern std::atomic<uint64_t> g_BlockedTransmitPlayerMask;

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
        if (entityidx < 0 || entityidx >= MAX_EDICTS)
            return;
        if (blockedTransmitBits.IsBitSet(entityidx))
            return;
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
        if (entityidx < 0 || entityidx >= MAX_EDICTS)
            return;
        if (!blockedTransmitBits.IsBitSet(entityidx))
            return;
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
        activeQWords.ForEachSetBit([this](int qword) { blockedTransmitBits.ClearQWordUnchecked(qword); });
        activeQWords.ClearAll();
        blockedCount.store(0, std::memory_order_release);
        if (static_cast<uint32_t>(ownerSlot) < 64u)
        {
            g_BlockedTransmitPlayerMask.fetch_and(~(1ULL << ownerSlot), std::memory_order_release);
        }
    }

    void Filter(CBitVector<MAX_EDICTS>& transmit, CBitVector<MAX_EDICTS>& nonTransmit) const noexcept
    {
        activeQWords.ForEachSetBit(
            [&](int qword)
            {
                const uint64_t blocked = blockedTransmitBits.GetQWordUnchecked(qword);
                nonTransmit.OrQWordUnchecked(qword, transmit.GetQWordUnchecked(qword) & blocked);
                transmit.MaskOutQWordUnchecked(qword, blocked);
            });
    }
};

#endif
