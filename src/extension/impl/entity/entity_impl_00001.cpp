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

#include "entity_impl_00001.h"
#include <entities/entity_manager.h>

static sw_status iter_init(
    const sw_entity_00001* self,
    sw_entity_iter_00001* iter,
    const char* designer_pattern
)
{
    if (!self) [[unlikely]]
    {
        return SW_E_INVALID_ARG;
    }
    return g_ExtensionEntity.IterInit(iter, designer_pattern);
}

static sw_status iter_reset(
    const sw_entity_00001* self,
    sw_entity_iter_00001* iter
)
{
    if (!self) [[unlikely]]
    {
        return SW_E_INVALID_ARG;
    }
    return g_ExtensionEntity.IterReset(iter);
}

static void* iter_next(
    const sw_entity_00001* self,
    sw_entity_iter_00001* iter
)
{
    if (!self) [[unlikely]]
    {
        return nullptr;
    }
    return g_ExtensionEntity.IterNext(iter);
}

static sw_entity_handle iter_next_handle(
    const sw_entity_00001* self,
    sw_entity_iter_00001* iter
)
{
    if (!self) [[unlikely]]
    {
        return SW_INVALID_ENTITY_HANDLE;
    }
    return g_ExtensionEntity.IterNextHandle(iter);
}

static uint32_t iter_next_batch(
    const sw_entity_00001* self,
    sw_entity_iter_00001* iter,
    sw_ptr_out entities_out,
    uint32_t capacity
)
{
    if (!self) [[unlikely]]
    {
        return 0;
    }
    return g_ExtensionEntity.IterNextBatch(iter, entities_out, capacity);
}

static uint32_t iter_next_handle_batch(
    const sw_entity_00001* self,
    sw_entity_iter_00001* iter,
    sw_entity_handle* handles_out,
    uint32_t capacity
)
{
    if (!self) [[unlikely]]
    {
        return 0;
    }
    return g_ExtensionEntity.IterNextHandleBatch(iter, handles_out, capacity);
}

static int32_t is_valid(
    const sw_entity_00001* self,
    const void* entity
)
{
    if (!self) [[unlikely]]
    {
        return 0;
    }
    return g_ExtensionEntity.IsValid(entity) ? 1 : 0;
}

static int32_t is_handle_valid(
    const sw_entity_00001* self,
    sw_entity_handle handle
)
{
    if (!self) [[unlikely]]
    {
        return 0;
    }
    return g_ExtensionEntity.IsHandleValid(handle) ? 1 : 0;
}

static void* get_by_handle(
    const sw_entity_00001* self,
    sw_entity_handle handle
)
{
    if (!self) [[unlikely]]
    {
        return nullptr;
    }
    return g_ExtensionEntity.GetByHandle(handle);
}

static void* get_by_index(
    const sw_entity_00001* self,
    uint32_t index
)
{
    if (!self) [[unlikely]]
    {
        return nullptr;
    }
    return g_ExtensionEntity.GetByIndex(index);
}

static sw_entity_handle get_handle(
    const sw_entity_00001* self,
    const void* entity
)
{
    if (!self) [[unlikely]]
    {
        return SW_INVALID_ENTITY_HANDLE;
    }
    return g_ExtensionEntity.GetHandle(entity);
}

static sw_entity_handle handle_from_packed(
    const sw_entity_00001* self,
    uint32_t packed_handle
)
{
    if (!self) [[unlikely]]
    {
        return SW_INVALID_ENTITY_HANDLE;
    }
    return g_ExtensionEntity.HandleFromPacked(packed_handle);
}

static uint32_t handle_to_packed(
    const sw_entity_00001* self,
    sw_entity_handle handle
)
{
    if (!self) [[unlikely]]
    {
        return SW_INVALID_PACKED_ENTITY_HANDLE;
    }
    return g_ExtensionEntity.HandleToPacked(handle);
}

static void* get_entity_system(
    const sw_entity_00001* self
)
{
    if (!self) [[unlikely]]
    {
        return nullptr;
    }
    return g_ExtensionEntity.GetEntitySystem();
}

static void* get_game_rules(
    const sw_entity_00001* self
)
{
    if (!self) [[unlikely]]
    {
        return nullptr;
    }
    return g_ExtensionEntity.GetGameRules();
}

static uint32_t get_index(
    const sw_entity_00001* self,
    const void* entity
)
{
    if (!self) [[unlikely]]
    {
        return SW_INVALID_ENTITY_INDEX;
    }
    return g_ExtensionEntity.GetIndex(entity);
}

static const char* get_designer_name(
    const sw_entity_00001* self,
    const void* entity
)
{
    if (!self) [[unlikely]]
    {
        return nullptr;
    }
    return g_ExtensionEntity.GetDesignerName(entity);
}

static const char* get_name(
    const sw_entity_00001* self,
    const void* entity
)
{
    if (!self) [[unlikely]]
    {
        return nullptr;
    }
    return g_ExtensionEntity.GetName(entity);
}

static sw_status create_by_name(
    const sw_entity_00001* self,
    const char* designer_name,
    int32_t forced_index,
    sw_ptr_out entity_out
)
{
    if (!self) [[unlikely]]
    {
        return SW_E_INVALID_ARG;
    }
    return g_ExtensionEntity.CreateByName(designer_name, forced_index, entity_out);
}

static sw_status spawn(
    const sw_entity_00001* self,
    void* entity,
    void* entity_key_values
)
{
    if (!self) [[unlikely]]
    {
        return SW_E_INVALID_ARG;
    }
    return g_ExtensionEntity.Spawn(entity, entity_key_values);
}

static sw_status despawn(
    const sw_entity_00001* self,
    void* entity
)
{
    if (!self) [[unlikely]]
    {
        return SW_E_INVALID_ARG;
    }
    return g_ExtensionEntity.Despawn(entity);
}

static sw_status set_transmit_state(
    const sw_entity_00001* self,
    const void* entity,
    int32_t player_id,
    int32_t transmitting
)
{
    if (!self) [[unlikely]]
    {
        return SW_E_INVALID_ARG;
    }
    return g_ExtensionEntity.SetTransmitState(entity, player_id, transmitting != 0);
}

static sw_status is_transmitting(
    const sw_entity_00001* self,
    const void* entity,
    int32_t player_id,
    int32_t* transmitting_out
)
{
    if (!self) [[unlikely]]
    {
        return SW_E_INVALID_ARG;
    }
    return g_ExtensionEntity.IsTransmitting(entity, player_id, transmitting_out);
}

SwEntityImpl00001 g_SwEntityImpl00001{
    .api = {
        .iter_init = iter_init,
        .iter_reset = iter_reset,
        .iter_next = iter_next,
        .iter_next_handle = iter_next_handle,
        .iter_next_batch = iter_next_batch,
        .iter_next_handle_batch = iter_next_handle_batch,
        .is_valid = is_valid,
        .is_handle_valid = is_handle_valid,
        .get_by_handle = get_by_handle,
        .get_by_index = get_by_index,
        .get_handle = get_handle,
        .handle_from_packed = handle_from_packed,
        .handle_to_packed = handle_to_packed,
        .get_entity_system = get_entity_system,
        .get_game_rules = get_game_rules,
        .get_index = get_index,
        .get_designer_name = get_designer_name,
        .get_name = get_name,
        .create_by_name = create_by_name,
        .spawn = spawn,
        .despawn = despawn,
        .set_transmit_state = set_transmit_state,
        .is_transmitting = is_transmitting,
    }
};
