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

#ifndef src_server_players_manager_h
#define src_server_players_manager_h

#include "player.h"

#include <public/steamworks/isteamuser.h>
#include <public/steamworks/steam_api_common.h>
#include <public/steamworks/steamclientpublic.h>


#include <array>
#include <atomic>

#define MAX_PLAYERS 64

class CPlayerManager
{
public:
    void Initialize();
    void Shutdown();

    CPlayer* RegisterPlayer(int playerid);
    void UnregisterPlayer(int playerid);

    CPlayer* GetPlayer(int playerid) noexcept
    {
        if (static_cast<uint32_t>(playerid) >= MAX_PLAYERS)
            return nullptr;
        auto& slot = m_players[playerid];
        return slot.IsConnected() ? &slot : nullptr;
    }

    CPlayer* GetPlayerSlot(int playerid) noexcept
    {
        if (static_cast<uint32_t>(playerid) >= MAX_PLAYERS)
            return nullptr;
        return &m_players[playerid];
    }

    int GetPlayerCount();
    int GetPlayerCap();

    void SendMsg(MessageType type, const std::string& message, int duration);

    uint64_t GetActiveMask() const noexcept
    {
        return m_activeMask.load(std::memory_order_acquire);
    }

    void RequestButtonSync() noexcept
    {
        m_bNeedsButtonSync.store(true, std::memory_order_release);
    }

    bool ConsumeButtonSyncRequest() noexcept
    {
        return m_bNeedsButtonSync.load(std::memory_order_relaxed) && m_bNeedsButtonSync.exchange(false, std::memory_order_acquire);
    }

    void SyncAllPlayerButtons() noexcept;
    void CleanupStaleFakePlayers();

private:
    std::array<CPlayer, MAX_PLAYERS> m_players;
    std::atomic<uint64_t> m_activeMask{0};
    std::atomic<bool> m_bNeedsButtonSync{false};
};

extern CPlayerManager g_PlayerManager;

#endif
