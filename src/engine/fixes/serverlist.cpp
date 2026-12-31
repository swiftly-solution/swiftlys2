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

#include <core/interfaces/interfaces.h>
#include <context/context.h>
#include <profiler/profiler.h>
#include <memory/hooks/vfunction.h>

#include <public/tier0/platform.h>
#include <public/steamworks/isteamclient.h>
#include <public/steamworks/isteamgameserver.h>
#include <players/manager.h>

#include <bit>

static constexpr double UPDATE_INTERVAL_SECONDS = 5.0;

static void GameFrame(void* _this, bool simulate, bool first, bool last);
VFunctionHook g_GameFrameHook(reinterpret_cast<void*>(GameFrame), "server", "CSource2Server", "CSource2Server::GameFrame");

static void GameFrame(void* _this, bool simulate, bool first, bool last)
{
    reinterpret_cast<decltype(&GameFrame)>(g_GameFrameHook.GetOriginal())(_this, simulate, first, last);

    PROFILE_FUNCTION();

    static double nextUpdate = 0.0;

    double curtime = Plat_FloatTime();
    if (curtime < nextUpdate) [[likely]] return;
    nextUpdate = curtime + UPDATE_INTERVAL_SECONDS;

    uint64_t activeMask = CPlayerManager::GetPlayerManager().GetActiveMask();
    if (activeMask == 0) return;

    auto steamGameServer = SteamGameServer();
    if (!steamGameServer) return;

    while (activeMask != 0)
    {
        const int i = std::countr_zero(activeMask);
        activeMask &= (activeMask - 1ULL);

        auto steamid = Context::GetContext().GetGameEngine()->GetClientSteamID(i);
        if (!steamid) continue;

        auto* player = CPlayerManager::GetPlayerManager().GetPlayer(i);
        if (!player || !player->GetController()) continue;

        steamGameServer->BUpdateUserData(*steamid, player->GetName(), player->GetKills());
    }
}
