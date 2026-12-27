/************************************************************************************************
 * SwiftlyS2 is a scripting framework for Source2-based games.
 * Copyright (C) 2023-2026 Swiftly Solution SRL via Sava Andrei-Sebastian and it's contributors
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <https://www.gnu.org/licenses/>.
 ************************************************************************************************/

#include <core/interfaces/interfaces.h>

#include <engine/gameevents/gameevents.h>
#include <server/players/manager.h>
#include <shared/profiler.h>

#include <public/entity2/entityhandle.h>

#include <scripting/scripting.h>

enum GameEventValueKind
{
    GameEventValueKind_Bool,
    GameEventValueKind_Int32,
    GameEventValueKind_UInt64,
    GameEventValueKind_Float,
    GameEventValueKind_Ptr,
    GameEventValueKind_Entity,
    GameEventValueKind_EntityIndex,
    GameEventValueKind_PlayerSlot,
    GameEventValueKind_PlayerController,
    GameEventValueKind_PlayerPawn,
    GameEventValueKind_PawnEntityIndex
};

static GameEventKeySymbol_t Sym(uint32_t hash)
{
    return GameEventKeySymbol_t(CUtlStringToken(hash));
}

static GameEventKeySymbol_t SymForSet(uint32_t hash)
{
    return GameEventKeySymbol_t(CUtlStringToken(hash), g_GameEventManager.GetGameEventKeyName(hash));
}

static void WriteDefaultValue(int kind, void* out)
{
    PROFILE_FUNCTION();

    switch (kind)
    {
    case GameEventValueKind_Bool:
        *static_cast<bool*>(out) = false;
        break;
    case GameEventValueKind_Int32:
        *static_cast<int32_t*>(out) = 0;
        break;
    case GameEventValueKind_UInt64:
        *static_cast<uint64_t*>(out) = 0;
        break;
    case GameEventValueKind_Float:
        *static_cast<float*>(out) = 0.0f;
        break;
    case GameEventValueKind_Ptr:
    case GameEventValueKind_Entity:
    case GameEventValueKind_PlayerController:
    case GameEventValueKind_PlayerPawn:
        *static_cast<void**>(out) = nullptr;
        break;
    case GameEventValueKind_EntityIndex:
    case GameEventValueKind_PlayerSlot:
    case GameEventValueKind_PawnEntityIndex:
        *static_cast<int32_t*>(out) = -1;
        break;
    }
}

bool Bridge_GameEvents_GetValue(void* pevent, uint32_t key, int kind, void* out)
{
    PROFILE_FUNCTION();

    if (!pevent)
    {
        WriteDefaultValue(kind, out);
        return false;
    }

    auto* event = static_cast<IGameEvent*>(pevent);
    CPlayer* player = nullptr;
    switch (kind)
    {
    case GameEventValueKind_Bool:
        *static_cast<bool*>(out) = event->GetBool(Sym(key));
        break;
    case GameEventValueKind_Int32:
        *static_cast<int32_t*>(out) = event->GetInt(Sym(key));
        break;
    case GameEventValueKind_UInt64:
        *static_cast<uint64_t*>(out) = event->GetUint64(Sym(key));
        break;
    case GameEventValueKind_Float:
        *static_cast<float*>(out) = event->GetFloat(Sym(key));
        break;
    case GameEventValueKind_Ptr:
        *static_cast<void**>(out) = event->GetPtr(Sym(key));
        break;
    case GameEventValueKind_Entity:
        *static_cast<void**>(out) = event->GetEntity(Sym(key));
        break;
    case GameEventValueKind_EntityIndex:
        *static_cast<int32_t*>(out) = event->GetEntityIndex(Sym(key)).Get();
        break;
    case GameEventValueKind_PlayerSlot:
        *static_cast<int32_t*>(out) = event->GetPlayerSlot(Sym(key)).Get();
        break;
    case GameEventValueKind_PlayerController:
        *static_cast<void**>(out) = event->GetPlayerController(Sym(key));
        break;
    case GameEventValueKind_PlayerPawn:
        player = g_PlayerManager.GetPlayer(event->GetPlayerController(Sym(key))->GetEntityIndex().Get() - 1);
        if (!player)
        {
            WriteDefaultValue(kind, out);
            break;
        }

        *static_cast<void**>(out) = player->GetPlayerPawn();
        break;
    case GameEventValueKind_PawnEntityIndex:
        player = g_PlayerManager.GetPlayer(event->GetPlayerController(Sym(key))->GetEntityIndex().Get() - 1);
        if (!player)
        {
            WriteDefaultValue(kind, out);
            break;
        }

        *static_cast<int32_t*>(out) = reinterpret_cast<CEntityInstance*>(player->GetPlayerPawn())->GetEntityIndex().Get();
        break;
    default:
        WriteDefaultValue(kind, out);
        return false;
    }

    return true;
}

bool Bridge_GameEvents_SetValue(void* pevent, uint32_t key, int kind, const void* value)
{
    PROFILE_FUNCTION();

    if (!pevent)
        return false;

    auto* event = static_cast<IGameEvent*>(pevent);
    const GameEventKeySymbol_t symbol = SymForSet(key);
    switch (kind)
    {
    case GameEventValueKind_Bool:
        event->SetBool(symbol, *static_cast<const bool*>(value));
        break;
    case GameEventValueKind_Int32:
        event->SetInt(symbol, *static_cast<const int32_t*>(value));
        break;
    case GameEventValueKind_UInt64:
        event->SetUint64(symbol, *static_cast<const uint64_t*>(value));
        break;
    case GameEventValueKind_Float:
        event->SetFloat(symbol, *static_cast<const float*>(value));
        break;
    case GameEventValueKind_Ptr:
        event->SetPtr(symbol, *static_cast<void* const*>(value));
        break;
    case GameEventValueKind_Entity:
        event->SetEntity(symbol, *static_cast<CEntityInstance* const*>(value));
        break;
    case GameEventValueKind_EntityIndex:
        event->SetEntity(symbol, CEntityHandle(*static_cast<const int32_t*>(value)));
        break;
    case GameEventValueKind_PlayerSlot:
        event->SetPlayer(symbol, CPlayerSlot(*static_cast<const int32_t*>(value)));
        break;
    default:
        return false;
    }

    return true;
}

char* Bridge_GameEvents_GetString(int* size, void* event, uint32_t key)
{
    PROFILE_FUNCTION();

    if (!event)
    {
        return Bridge_CopyString("", 0, size);
    }

    const char* s = static_cast<IGameEvent*>(event)->GetString(Sym(key));
    return Bridge_CopyString(s ? s : "", size);
}

void Bridge_GameEvents_SetString(void* event, uint32_t key, const char* value)
{
    PROFILE_FUNCTION();

    if (!event)
        return;
    static_cast<IGameEvent*>(event)->SetString(SymForSet(key), value);
}

void Bridge_GameEvents_RegisterKeyName(uint32_t hash, const char* keyName)
{
    PROFILE_FUNCTION();

    if (!keyName || !keyName[0])
        return;
    g_GameEventManager.RegisterGameEventKeyName(hash, keyName);
}

bool Bridge_GameEvents_IsReliable(void* event)
{
    PROFILE_FUNCTION();

    if (!event)
        return false;
    return static_cast<IGameEvent*>(event)->IsReliable();
}

bool Bridge_GameEvents_IsLocal(void* event)
{
    PROFILE_FUNCTION();

    if (!event)
        return false;
    return static_cast<IGameEvent*>(event)->IsLocal();
}

void Bridge_GameEvents_RegisterListener(const char* eventName)
{
    PROFILE_FUNCTION();

    g_GameEventManager.RegisterGameEventListener(eventName);
}

using GameEventCallbackType = int (*)(uint32_t hash, void* event, bool* dont_broadcast);

void Bridge_GameEvents_UnregisterListener(const char* eventName)
{
    PROFILE_FUNCTION();

    g_GameEventManager.UnregisterGameEventListener(eventName);
}

void Bridge_GameEvents_SetEventHookMask(uint32_t hash, uint32_t mask)
{
    PROFILE_FUNCTION();

    g_GameEventManager.SetEventHookMask(hash, mask);
}

void Bridge_GameEvents_SetListenerPreHandler(void* callback_ptr)
{
    PROFILE_FUNCTION();

    g_GameEventManager.SetGameEventFireHandler([callback_ptr](IGameEvent* event, bool& dont_broadcast, uint32_t hash) -> int { return reinterpret_cast<GameEventCallbackType>(callback_ptr)(hash, event, &dont_broadcast); });
}

void Bridge_GameEvents_SetListenerPostHandler(void* callback_ptr)
{
    PROFILE_FUNCTION();

    g_GameEventManager.SetPostGameEventFireHandler([callback_ptr](IGameEvent* event, bool& dont_broadcast, uint32_t hash) -> int { return reinterpret_cast<GameEventCallbackType>(callback_ptr)(hash, event, &dont_broadcast); });
}

void* Bridge_GameEvents_CreateEvent(const char* eventName)
{
    PROFILE_FUNCTION();

    return g_GameEventManager.GetGameEventManager()->CreateEvent(eventName);
}

void Bridge_GameEvents_FreeEvent(void* event)
{
    PROFILE_FUNCTION();

    g_GameEventManager.GetGameEventManager()->FreeEvent(static_cast<IGameEvent*>(event));
}

void Bridge_GameEvents_FireEvent(void* event, bool dontBroadcast)
{
    PROFILE_FUNCTION();

    if (!event)
        return;

    g_GameEventManager.GetGameEventManager()->FireEvent(static_cast<IGameEvent*>(event), dontBroadcast);
}

void Bridge_GameEvents_FireEventToClient(void* event, int playerid)
{
    PROFILE_FUNCTION();

    if (!event)
        return;
    auto* player = g_PlayerManager.GetPlayer(playerid);
    if (!player)
        return;
    auto* gameEvent = static_cast<IGameEvent*>(event);
    if (!player->IsListeningGameEvent(gameEvent->GetID()))
        return;
    player->SendGameEvent(gameEvent);
}

void Bridge_GameEvents_FireEventToClients(void* event, uint64_t playerMask)
{
    PROFILE_FUNCTION();

    if (!event || playerMask == 0)
        return;

    auto* gameEvent = static_cast<IGameEvent*>(event);
    const int eventId = gameEvent->GetID();
    uint64_t remaining = playerMask & g_PlayerManager.GetActiveMask();
    uint64_t listeningMask = 0;

    while (remaining != 0)
    {
        const int slot = static_cast<int>(std::countr_zero(remaining));
        remaining &= (remaining - 1);

        if (auto* player = g_PlayerManager.GetPlayer(slot))
        {
            if (player->IsListeningGameEvent(eventId))
            {
                listeningMask |= (1ULL << slot);
            }
        }
    }

    if (listeningMask != 0)
    {
        SendGameEventToPlayerMask(gameEvent, listeningMask);
    }
}

bool Bridge_GameEvents_IsPlayerListeningToEventName(int playerid, const char* eventName)
{
    PROFILE_FUNCTION();

    auto* player = g_PlayerManager.GetPlayer(playerid);
    if (!player)
        return false;

    return player->IsListeningGameEvent(g_GameEventManager.GetGameEventListenerID(eventName));
}

DEFINE_NATIVE("GameEvents.GetValue", Bridge_GameEvents_GetValue);
DEFINE_NATIVE("GameEvents.SetValue", Bridge_GameEvents_SetValue);
DEFINE_NATIVE("GameEvents.GetString", Bridge_GameEvents_GetString);
DEFINE_NATIVE("GameEvents.SetString", Bridge_GameEvents_SetString);
DEFINE_NATIVE("GameEvents.RegisterKeyName", Bridge_GameEvents_RegisterKeyName);
DEFINE_NATIVE("GameEvents.IsReliable", Bridge_GameEvents_IsReliable);
DEFINE_NATIVE("GameEvents.IsLocal", Bridge_GameEvents_IsLocal);
DEFINE_NATIVE("GameEvents.RegisterListener", Bridge_GameEvents_RegisterListener);
DEFINE_NATIVE("GameEvents.UnregisterListener", Bridge_GameEvents_UnregisterListener);
DEFINE_NATIVE("GameEvents.SetEventHookMask", Bridge_GameEvents_SetEventHookMask);
DEFINE_NATIVE("GameEvents.SetListenerPreHandler", Bridge_GameEvents_SetListenerPreHandler);
DEFINE_NATIVE("GameEvents.SetListenerPostHandler", Bridge_GameEvents_SetListenerPostHandler);
DEFINE_NATIVE("GameEvents.CreateEvent", Bridge_GameEvents_CreateEvent);
DEFINE_NATIVE("GameEvents.FreeEvent", Bridge_GameEvents_FreeEvent);
DEFINE_NATIVE("GameEvents.FireEvent", Bridge_GameEvents_FireEvent);
DEFINE_NATIVE("GameEvents.FireEventToClient", Bridge_GameEvents_FireEventToClient);
DEFINE_NATIVE("GameEvents.FireEventToClients", Bridge_GameEvents_FireEventToClients);
DEFINE_NATIVE("GameEvents.IsPlayerListeningToEventName", Bridge_GameEvents_IsPlayerListeningToEventName);
