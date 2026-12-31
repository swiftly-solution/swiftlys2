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

#include "event_impl_00001.h"
#include <events/event_manager.h>
#include <extension/extension.h>

#include <core/interfaces/interfaces.h>
#include <memory/virtual/call.h>
#include <profiler/profiler.h>

#include <atomic>

static constexpr uint8_t kAbiVersion00001 = 1;
static std::atomic<int32_t> g_AddResourceOffset{-2};

static SwEventImpl00001* from_self(const sw_event_00001* self) noexcept
{
    return reinterpret_cast<SwEventImpl00001*>(const_cast<sw_event_00001*>(self));
}

template <typename CallbackFn>
static sw_status register_listener(
    const sw_event_00001* self,
    ExtensionEventKind kind,
    CallbackFn callback,
    void* user_data,
    sw_event_listener* listener_out
)
{
    if (!self || !callback)
    {
        return SW_E_INVALID_ARG;
    }

    const sw_event_listener handle = g_ExtensionEvent.Register(
        from_self(self)->extension_->GetEventOwner(),
        kind,
        kAbiVersion00001,
        reinterpret_cast<void*>(callback),
        user_data
    );
    if (handle == SW_INVALID_LISTENER)
    {
        if (listener_out)
        {
            *listener_out = SW_INVALID_LISTENER;
        }
        return SW_E_FAILED;
    }

    if (listener_out)
    {
        *listener_out = handle;
    }
    return SW_OK;
}

static sw_status unregister(
    const sw_event_00001* self,
    sw_event_listener listener
)
{
    PROFILE_FUNCTION();

    if (!self || listener == SW_INVALID_LISTENER)
    {
        return SW_E_INVALID_ARG;
    }

    if (!g_ExtensionEvent.Unregister(from_self(self)->extension_->GetEventOwner(), listener))
    {
        return SW_E_INVALID_ARG;
    }

    return SW_OK;
}

static sw_status add_precache_resource(
    const sw_event_00001* self,
    void* resource_manifest,
    const char* path
)
{
    PROFILE_FUNCTION();

    if (!self || !resource_manifest || !path || path[0] == '\0')
    {
        return SW_E_INVALID_ARG;
    }

    int32_t offset = g_AddResourceOffset.load(std::memory_order_acquire);
    if (offset == -2) [[unlikely]]
    {
        if (GameDataManager::GetGameDataManager().GetOffsets().Exists("CEntityResourceManifest::AddResource"))
        {
            offset = static_cast<int32_t>(GameDataManager::GetGameDataManager().GetOffsets().Fetch("CEntityResourceManifest::AddResource"));
        }
        else
        {
            offset = -1;
        }
        g_AddResourceOffset.store(offset, std::memory_order_release);
    }

    if (offset < 0)
    {
        return SW_E_FAILED;
    }

    CALL_VIRTUAL(void, offset, resource_manifest, path);
    return SW_OK;
}

#define DEFINE_EVENT_REGISTRAR(fn_name, callback_type, event_kind) \
    static sw_status fn_name( \
        const sw_event_00001* self, \
        callback_type callback, \
        void* user_data, \
        sw_event_listener* listener_out \
    ) \
    { \
        PROFILE_FUNCTION(); \
        return register_listener(self, ExtensionEventKind::event_kind, callback, user_data, listener_out); \
    }

DEFINE_EVENT_REGISTRAR(on_tick, sw_on_tick_00001_fn, Tick)
DEFINE_EVENT_REGISTRAR(on_world_update, sw_on_world_update_00001_fn, WorldUpdate)
DEFINE_EVENT_REGISTRAR(on_startup_server, sw_on_startup_server_00001_fn, StartupServer)
DEFINE_EVENT_REGISTRAR(on_map_load, sw_on_map_load_00001_fn, MapLoad)
DEFINE_EVENT_REGISTRAR(on_map_unload, sw_on_map_unload_00001_fn, MapUnload)
DEFINE_EVENT_REGISTRAR(on_steam_api_activated, sw_on_steam_api_activated_00001_fn, SteamAPIActivated)
DEFINE_EVENT_REGISTRAR(on_precache_resource, sw_on_precache_resource_00001_fn, PrecacheResource)
DEFINE_EVENT_REGISTRAR(on_client_connected, sw_on_client_connected_00001_fn, ClientConnected)
DEFINE_EVENT_REGISTRAR(on_client_connection_established, sw_on_client_connection_established_00001_fn, ClientConnectionEstablished)
DEFINE_EVENT_REGISTRAR(on_client_put_in_server, sw_on_client_put_in_server_00001_fn, ClientPutInServer)
DEFINE_EVENT_REGISTRAR(on_client_disconnected, sw_on_client_disconnected_00001_fn, ClientDisconnected)
DEFINE_EVENT_REGISTRAR(on_client_key_state_changed, sw_on_client_key_state_changed_00001_fn, ClientKeyStateChanged)
DEFINE_EVENT_REGISTRAR(on_client_voice, sw_on_client_voice_00001_fn, ClientVoice)
DEFINE_EVENT_REGISTRAR(on_client_settings_changed, sw_on_client_settings_changed_00001_fn, ClientSettingsChanged)
DEFINE_EVENT_REGISTRAR(on_client_steam_authorize, sw_on_client_steam_authorize_00001_fn, ClientSteamAuthorize)
DEFINE_EVENT_REGISTRAR(on_client_steam_authorize_fail, sw_on_client_steam_authorize_fail_00001_fn, ClientSteamAuthorizeFail)
DEFINE_EVENT_REGISTRAR(on_entity_created, sw_on_entity_created_00001_fn, EntityCreated)
DEFINE_EVENT_REGISTRAR(on_entity_spawned, sw_on_entity_spawned_00001_fn, EntitySpawned)
DEFINE_EVENT_REGISTRAR(on_entity_deleted, sw_on_entity_deleted_00001_fn, EntityDeleted)
DEFINE_EVENT_REGISTRAR(on_entity_parent_changed, sw_on_entity_parent_changed_00001_fn, EntityParentChanged)
DEFINE_EVENT_REGISTRAR(on_convar_value_changed, sw_on_convar_value_changed_00001_fn, ConVarValueChanged)
DEFINE_EVENT_REGISTRAR(on_convar_created, sw_on_convar_created_00001_fn, ConVarCreated)
DEFINE_EVENT_REGISTRAR(on_concommand_created, sw_on_concommand_created_00001_fn, ConCommandCreated)
DEFINE_EVENT_REGISTRAR(on_console_output, sw_on_console_output_00001_fn, ConsoleOutput)

#undef DEFINE_EVENT_REGISTRAR

static sw_status on_command_execute(
    const sw_event_00001* self,
    sw_hook_mode mode,
    sw_on_command_execute_00001_fn callback,
    void* user_data,
    sw_event_listener* listener_out
)
{
    PROFILE_FUNCTION();

    if (!self || !callback)
    {
        return SW_E_INVALID_ARG;
    }

    ExtensionEventKind kind;
    if (mode == SW_HOOK_MODE_PRE)
    {
        kind = ExtensionEventKind::CommandExecutePre;
    }
    else if (mode == SW_HOOK_MODE_POST)
    {
        kind = ExtensionEventKind::CommandExecutePost;
    }
    else
    {
        return SW_E_INVALID_ARG;
    }

    return register_listener(self, kind, callback, user_data, listener_out);
}

SwEventImpl00001::SwEventImpl00001(Extension* extension)
    : api_{
          .unregister = unregister,
          .add_precache_resource = add_precache_resource,
          .on_tick = on_tick,
          .on_world_update = on_world_update,
          .on_startup_server = on_startup_server,
          .on_map_load = on_map_load,
          .on_map_unload = on_map_unload,
          .on_steam_api_activated = on_steam_api_activated,
          .on_precache_resource = on_precache_resource,
          .on_client_connected = on_client_connected,
          .on_client_connection_established = on_client_connection_established,
          .on_client_put_in_server = on_client_put_in_server,
          .on_client_disconnected = on_client_disconnected,
          .on_client_key_state_changed = on_client_key_state_changed,
          .on_client_voice = on_client_voice,
          .on_client_settings_changed = on_client_settings_changed,
          .on_client_steam_authorize = on_client_steam_authorize,
          .on_client_steam_authorize_fail = on_client_steam_authorize_fail,
          .on_entity_created = on_entity_created,
          .on_entity_spawned = on_entity_spawned,
          .on_entity_deleted = on_entity_deleted,
          .on_entity_parent_changed = on_entity_parent_changed,
          .on_command_execute = on_command_execute,
          .on_convar_value_changed = on_convar_value_changed,
          .on_convar_created = on_convar_created,
          .on_concommand_created = on_concommand_created,
          .on_console_output = on_console_output,
      },
      extension_(extension)
{
    PROFILE_FUNCTION();
}
