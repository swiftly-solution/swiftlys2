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

#include <api/server/players/manager.h>

#include "player.h"

#include <public/steamworks/steam_api_common.h>
#include <public/steamworks/isteamuser.h>
#include <public/steamworks/steamclientpublic.h>

#include <array>
#include <atomic>
#include <optional>

class CPlayerManager : public IPlayerManager
{
public:
    virtual void Initialize() override;
    virtual void Shutdown() override;

    virtual IPlayer* RegisterPlayer(int playerid) override;
    virtual void UnregisterPlayer(int playerid) override;

    virtual IPlayer* GetPlayer(int playerid) override;

    virtual int GetPlayerCount() override;
    virtual int GetPlayerCap() override;

    virtual void SendMsg(MessageType type, const std::string& message, int duration) override;

    CPlayer* GetPlayerFast(int playerid) noexcept
    {
        if (static_cast<uint32_t>(playerid) >= MAX_PLAYERS) return nullptr;
        auto& slot = m_players[playerid];
        return slot ? &*slot : nullptr;
    }

    uint64_t GetActiveMask() const noexcept
    {
        return m_activeMask.load(std::memory_order_acquire);
    }

    void SyncAllPlayerButtons() noexcept;

private:
    std::array<std::optional<CPlayer>, MAX_PLAYERS> m_players;
    std::atomic<uint64_t> m_activeMask{0};
};

extern CPlayerManager g_PlayerManager;

#endif
