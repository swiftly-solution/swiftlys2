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

#include "listener.h"

#include <core/interfaces/interfaces.h>
#include <extension/impl/entity/entity_manager.h>
#include <extension/impl/event/event_manager.h>
#include <scripting/engine/events.h>
#include <shared/profiler.h>

#include <server/players/manager.h>

#include <bit>
#include <mutex>
#include <string_view>

CEntityListener g_entityListener;
CBitVector<MAX_EDICTS> g_PlayerPawnAndWeaponEntities;

void CEntityListener::OnEntitySpawned(CEntityInstance* pEntity)
{
    PROFILE_FUNCTION();

    g_ExtensionEvent.DispatchGameVoid(ExtensionEventKind::EntitySpawned,
                                      [&](const ListenerCallEntry& e)
                                      {
                                          if (e.abi_version == 1)
                                          {
                                              reinterpret_cast<sw_on_entity_spawned_00001_fn>(e.fn)(pEntity, e.user_data);
                                          }
                                      });

    if (g_pOnEntitySpawnedCallback)
        g_pOnEntitySpawnedCallback(pEntity);
}

void CEntityListener::OnEntityParentChanged(CEntityInstance* pEntity, CEntityInstance* pNewParent)
{
    PROFILE_FUNCTION();

    g_ExtensionEvent.DispatchGameVoid(ExtensionEventKind::EntityParentChanged,
                                      [&](const ListenerCallEntry& e)
                                      {
                                          if (e.abi_version == 1)
                                          {
                                              reinterpret_cast<sw_on_entity_parent_changed_00001_fn>(e.fn)(pEntity, pNewParent, e.user_data);
                                          }
                                      });

    if (g_pOnEntityParentChangedCallback)
        g_pOnEntityParentChangedCallback(pEntity, pNewParent);
}

void CEntityListener::OnEntityCreated(CEntityInstance* pEntity)
{
    PROFILE_FUNCTION();

    const std::string_view classname = pEntity->GetClassname();
    if (classname == "player" || classname.starts_with("weapon_"))
        g_PlayerPawnAndWeaponEntities.Set(pEntity->m_pEntity->m_EHandle.GetEntryIndex());

    g_ExtensionEntity.OnEntityCreated(pEntity);

    g_ExtensionEvent.DispatchGameVoid(ExtensionEventKind::EntityCreated,
                                      [&](const ListenerCallEntry& e)
                                      {
                                          if (e.abi_version == 1)
                                          {
                                              reinterpret_cast<sw_on_entity_created_00001_fn>(e.fn)(pEntity, e.user_data);
                                          }
                                      });

    if (g_pOnEntityCreatedCallback)
        g_pOnEntityCreatedCallback(pEntity);
}

void CEntityListener::OnEntityDeleted(CEntityInstance* pEntity)
{
    PROFILE_FUNCTION();

    auto entindex = pEntity->m_pEntity->m_EHandle.GetEntryIndex();
    g_PlayerPawnAndWeaponEntities.Clear(entindex);

    if (entindex >= 0 && entindex < MAX_EDICTS)
    {
        uint64_t blockedPlayers = g_BlockedTransmitPlayerMask.load(std::memory_order_acquire);
        while (blockedPlayers != 0)
        {
            const int slot = std::countr_zero(blockedPlayers);
            blockedPlayers &= (blockedPlayers - 1ULL);

            auto* player = g_PlayerManager.GetPlayer(slot);
            if (!player)
                continue;

            auto& transmittingBits = player->GetBlockedTransmittingBits();
            if (transmittingBits.blockedCount.load(std::memory_order_acquire) == 0)
                continue;

            std::lock_guard lock(transmittingBits.mutex);
            transmittingBits.Unblock(entindex);
        }
    }

    g_ExtensionEvent.DispatchGameVoid(ExtensionEventKind::EntityDeleted,
                                      [&](const ListenerCallEntry& e)
                                      {
                                          if (e.abi_version == 1)
                                          {
                                              reinterpret_cast<sw_on_entity_deleted_00001_fn>(e.fn)(pEntity, e.user_data);
                                          }
                                      });

    if (g_pOnEntityDeletedCallback)
        g_pOnEntityDeletedCallback(pEntity);

    g_ExtensionEntity.OnEntityDeleted(pEntity);
}
