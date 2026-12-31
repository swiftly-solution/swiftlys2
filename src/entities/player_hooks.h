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

#ifndef _src_entities_player_hooks_h
#define _src_entities_player_hooks_h

#include <entities/blocked_transmit.h>

#include <cstdint>
#include <functional>

// Entities reach players only through these hooks, which core sets at startup. The entities
// module doesn't depend on the player manager.
struct EntityPlayerHooks
{
    // Blocked-transmit state of the player in a slot, or null when no player is connected there
    std::function<BlockedTransmitInfo*(int slot)> findBlockedTransmitInfo;
    std::function<int32_t()> getPlayerCap;
    std::function<void()> cleanupStaleFakePlayers;
};

inline EntityPlayerHooks& GetEntityPlayerHooks()
{
    static EntityPlayerHooks hooks;
    return hooks;
}

#endif
