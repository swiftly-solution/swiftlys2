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

#include "gameevents.h"
#include <memory/hooks/vfunction.h>

#include <memory/gamedata/manager.h>
#include <context/context.h>
#include <loggingsystem/loggingsystem.h>

#include <hasher/fnv1a.h>
#include <shared/hookresult.h>
#include <profiler/profiler.h>

#include <public/tier0/keyvalues.h>

#include <events/event_manager.h>
#include <public/engine2/gamesessionconfiguration.h>
#include <events/events.h>

#include <format>
#include <utility>

class ISource2WorldSession;

GameEventFireHandler g_fnEventFireHandler;
GameEventFireHandler g_fnPostEventFireHandler;

IGameEventManager2* g_gameEventManager = nullptr;

static IGameEventManager2* ResolveGameEventManager()
{
    PROFILE_FUNCTION();

    auto address = reinterpret_cast<uintptr_t>(GameDataManager::GetGameDataManager().GetSignatures().Fetch("CSource2Server::g_GameEventManager"));
    if (!address)
        return nullptr;

    address += 3;
    address += 4 + *reinterpret_cast<int*>(address);

    return *reinterpret_cast<IGameEventManager2**>(address);
}

static void PreworldUpdateHook(void* _this, bool simulate);
VFunctionHook g_PreworldUpdateHook(reinterpret_cast<void*>(PreworldUpdateHook), "server", "CSource2Server", "CSource2Server::PreWorldUpdate");

static void StartupServerEventHook(void* _this, const GameSessionConfiguration_t& config, ISource2WorldSession* a, const char* b);
VFunctionHook g_StartupServerEventHook(reinterpret_cast<void*>(StartupServerEventHook), "engine2", "CNetworkServerService", "CNetworkServerService::StartupServer");

static bool FireEventHook(IGameEventManager2* _this, IGameEvent* event, bool bDontBroadcast);
VFunctionHook g_FireEventHook(reinterpret_cast<void*>(FireEventHook), [] -> void* { return ResolveGameEventManager(); }, "CGameEventManager::FireEvent");

void CEventManager::Initialize()
{
    PROFILE_FUNCTION();

    g_gameEventManager = ResolveGameEventManager();

    QueueListener("player_spawn");
}

static void PreworldUpdateHook(void* _this, bool simulate)
{
    reinterpret_cast<decltype(&PreworldUpdateHook)>(g_PreworldUpdateHook.GetOriginal())(_this, simulate);

    PROFILE_FUNCTION();

    g_ExtensionEvent.DispatchGameVoid(ExtensionEventKind::WorldUpdate,
                                      [&](const ListenerCallEntry& e)
                                      {
                                          if (e.abi_version == 1)
                                          {
                                              reinterpret_cast<sw_on_world_update_00001_fn>(e.fn)(simulate ? 1 : 0, e.user_data);
                                          }
                                      });

    if (g_pOnPreworldUpdateCallback)
        g_pOnPreworldUpdateCallback(simulate);

    g_ExtensionEvent.AdvanceQuiescentEpoch();
}

static bool FireEventHook(IGameEventManager2* _this, IGameEvent* event, bool bDontBroadcast)
{
    PROFILE_FUNCTION();

    if (!event) [[unlikely]]
    {
        PROFILE_PAUSE();
        return reinterpret_cast<decltype(&FireEventHook)>(g_FireEventHook.GetOriginal())(_this, event, bDontBroadcast);
    }

    const uint32_t event_hash = hash_32_fnv1a_const(event->GetName());
    const uint32_t flags = CEventManager::GetEventManager().GetEventFlags(event_hash);
    if (flags == 0) [[likely]]
    {
        PROFILE_PAUSE();
        return reinterpret_cast<decltype(&FireEventHook)>(g_FireEventHook.GetOriginal())(_this, event, bDontBroadcast);
    }

    bool shouldBroadcast = bDontBroadcast;
    const bool runPre = (flags & (CEventManager::kEventHookPre | CEventManager::kEventHookDirect)) != 0 && static_cast<bool>(g_fnEventFireHandler);
    const bool runPost = (flags & (CEventManager::kEventHookPost | CEventManager::kEventHookDirect)) != 0 && static_cast<bool>(g_fnPostEventFireHandler);

    if (runPre)
    {
        auto res = g_fnEventFireHandler(event, shouldBroadcast, event_hash);
        if (res == HookResult_Stop || res == HookResult_CancelOriginal)
        {
            g_gameEventManager->FreeEvent(event);
            return false;
        }
    }

    IGameEvent* dupEvent = runPost ? g_gameEventManager->DuplicateEvent(event) : nullptr;

    PROFILE_PAUSE();

    bool result = reinterpret_cast<decltype(&FireEventHook)>(g_FireEventHook.GetOriginal())(_this, event, shouldBroadcast);

    PROFILE_RESUME();

    if (runPost && dupEvent)
    {
        auto res = g_fnPostEventFireHandler(dupEvent, shouldBroadcast, event_hash);
        if (res == HookResult_Stop || res == HookResult_CancelOriginal)
            result = false;
        g_gameEventManager->FreeEvent(dupEvent);
    }

    return result;
}

static void StartupServerEventHook(void* _this, const GameSessionConfiguration_t& config, ISource2WorldSession* a, const char* b)
{
    reinterpret_cast<decltype(&StartupServerEventHook)>(g_StartupServerEventHook.GetOriginal())(_this, config, a, b);

    PROFILE_FUNCTION();
    CEventManager::GetEventManager().OnServerStartup();
}

void CEventManager::OnServerStartup()
{
    PROFILE_FUNCTION();

    {
        std::lock_guard<std::mutex> lock(m_mtxLock);
        if (!g_gameEventManager || m_bListenersReady)
            return;
        m_bListenersReady = true;
        if (m_bDrainingListeners)
            return;
        m_bDrainingListeners = true;
    }

    DrainEngineListeners();
}

void CEventManager::PublishEventFlagsSnapshotLocked()
{
    if (m_eventFlags.empty())
    {
        m_activeEventFlags.store(nullptr, std::memory_order_release);
        return;
    }

    auto snapshot = std::make_unique<EventFlagsMap>(m_eventFlags);
    const EventFlagsMap* published = snapshot.get();
    m_eventFlagsSnapshots.push_back(std::move(snapshot));
    m_activeEventFlags.store(published, std::memory_order_release);
}

uint32_t CEventManager::GetEventFlags(uint32_t event_hash) const noexcept
{
    const EventFlagsMap* table = m_activeEventFlags.load(std::memory_order_acquire);
    if (!table) [[likely]]
        return 0;

    auto it = table->find(event_hash);
    return it != table->end() ? it->second : 0;
}

void CEventManager::SetEventHookMask(uint32_t event_hash, uint32_t mask) noexcept
{
    std::lock_guard<std::mutex> lock(m_mtxRegisteredEvents);
    auto it = m_eventFlags.find(event_hash);
    if (it == m_eventFlags.end())
        return;

    const uint32_t nextFlags = mask & (kEventHookPre | kEventHookPost);
    if (it->second == nextFlags)
        return;

    it->second = nextFlags;
    PublishEventFlagsSnapshotLocked();
}

void CEventManager::RegisterGameEventListener(std::string event_name)
{
    PROFILE_FUNCTION();

    const uint32_t h = hash_32_fnv1a_const(event_name.c_str());
    {
        std::lock_guard<std::mutex> lock(m_mtxRegisteredEvents);
        auto [it, inserted] = m_eventFlags.try_emplace(h, kEventHookDirect);
        if (inserted)
        {
            PublishEventFlagsSnapshotLocked();
        }
        else if (it->second == 0)
        {
            it->second = kEventHookDirect;
            PublishEventFlagsSnapshotLocked();
        }
    }

    QueueListener(event_name);
}

void CEventManager::UnregisterGameEventListener(std::string event_name)
{
    PROFILE_FUNCTION();

    const uint32_t h = hash_32_fnv1a_const(event_name.c_str());
    std::lock_guard<std::mutex> lock(m_mtxRegisteredEvents);
    if (m_eventFlags.erase(h) > 0)
    {
        PublishEventFlagsSnapshotLocked();
    }
}

bool CEventManager::IsEventRegistered(uint32_t event_hash)
{
    PROFILE_FUNCTION();

    return GetEventFlags(event_hash) != 0;
}

void CEventManager::SetGameEventFireHandler(GameEventFireHandler handler)
{
    PROFILE_FUNCTION();

    g_fnEventFireHandler = std::move(handler);
}

void CEventManager::SetPostGameEventFireHandler(GameEventFireHandler handler)
{
    PROFILE_FUNCTION();

    g_fnPostEventFireHandler = std::move(handler);
}

IGameEventManager2* CEventManager::GetGameEventManager()
{
    PROFILE_FUNCTION();

    return g_gameEventManager;
}

void CEventManager::FireGameEvent(IGameEvent* event)
{
    PROFILE_FUNCTION();
}

void CEventManager::QueueListener(const std::string& event_name)
{
    PROFILE_FUNCTION();

    bool registerImmediately = false;
    {
        std::lock_guard<std::mutex> lock(m_mtxLock);
        if (!m_bListenersReady || m_bDrainingListeners || !m_pendingListeners.empty())
        {
            m_pendingListeners.insert(event_name);
            if (!m_bListenersReady || m_bDrainingListeners)
                return;
        }
        else
        {
            registerImmediately = true;
        }
        m_bDrainingListeners = true;
    }

    if (registerImmediately)
    {
        try
        {
            AddEngineListener(event_name);
        }
        catch (...)
        {
            std::lock_guard<std::mutex> lock(m_mtxLock);
            m_bDrainingListeners = false;
            m_pendingListeners.insert(event_name);
            throw;
        }
    }

    DrainEngineListeners();
}

void CEventManager::DrainEngineListeners()
{
    PROFILE_FUNCTION();

    std::set<std::string> pending;
    try
    {
        while (true)
        {
            {
                std::lock_guard<std::mutex> lock(m_mtxLock);
                if (m_pendingListeners.empty())
                {
                    m_bDrainingListeners = false;
                    return;
                }
                pending.swap(m_pendingListeners);
            }

            for (const auto& event_name : pending)
                AddEngineListener(event_name);
            pending.clear();
        }
    }
    catch (...)
    {
        std::lock_guard<std::mutex> lock(m_mtxLock);
        m_pendingListeners.merge(pending);
        m_bDrainingListeners = false;
        throw;
    }
}

bool bInitializedEvents = false;

void CEventManager::AddEngineListener(const std::string& event_name)
{
    PROFILE_FUNCTION();

    if (!g_gameEventManager)
        return;

    if (!g_gameEventManager->FindListener(this, event_name.c_str()))
        g_gameEventManager->AddListener(this, event_name.c_str(), true);

    LoggingSystem::GetLoggingSystem().Debug("Game Events", std::format("Registered listener for event '{}'.\n", event_name));
    if (!bInitializedEvents)
    {
        bInitializedEvents = true;
        std::vector<std::string> fileNames = {"resource/mod.gameevents", "resource/core.gameevents", "resource/game.gameevents"};
        for (const auto& file : fileNames)
        {
            KeyValues v("");
            v.LoadFromFile(Context::GetContext().GetFileSystem(), file.c_str());
            FOR_EACH_SUBKEY((&v), sub)
            {
                RegisterGameEventListenerID(sub->GetName(), g_gameEventManager->LookupEventId(sub->GetName()));
                FOR_EACH_VALUE(sub, val)
                {
                    const char* keyName = val->GetName();
                    if (keyName && keyName[0])
                        RegisterGameEventKeyName(CUtlStringToken(keyName).GetHashCode(), keyName);
                }
            }
        }
    }
}

int CEventManager::GetGameEventListenerID(std::string event_name)
{
    PROFILE_FUNCTION();

    auto& bucket = m_eventListenerIDs[std::hash<std::string>{}(event_name) % m_eventListenerIDs.size()];
    for (auto* entry = bucket.load(std::memory_order_acquire); entry; entry = entry->next)
        if (entry->name == event_name)
            return entry->id.load(std::memory_order_acquire);

    return -1;
}

void CEventManager::RegisterGameEventListenerID(std::string event_name, int id)
{
    PROFILE_FUNCTION();

    std::lock_guard<std::mutex> lock(m_mtxRegisteredEvents);
    auto& bucket = m_eventListenerIDs[std::hash<std::string>{}(event_name) % m_eventListenerIDs.size()];
    auto* head = bucket.load(std::memory_order_relaxed);
    for (auto* entry = head; entry; entry = entry->next)
    {
        if (entry->name == event_name)
        {
            entry->id.store(id, std::memory_order_release);
            return;
        }
    }

    auto entry = std::make_unique<EventListenerID>(std::move(event_name), id, head);
    auto* published = entry.get();
    m_eventListenerIDEntries.push_back(std::move(entry));
    bucket.store(published, std::memory_order_release);
}

void CEventManager::RegisterGameEventKeyName(uint32_t hash, std::string key_name)
{
    if (key_name.empty())
        return;

    std::lock_guard<std::mutex> lock(m_mtxRegisteredEvents);
    auto& bucket = m_eventKeyNames[hash & (m_eventKeyNames.size() - 1)];
    auto* head = bucket.load(std::memory_order_relaxed);
    for (auto* entry = head; entry; entry = entry->next)
    {
        if (entry->hash == hash)
            return;
    }

    auto entry = std::make_unique<EventKeyName>(hash, std::move(key_name), head);
    auto* published = entry.get();
    m_eventKeyNameEntries.push_back(std::move(entry));
    bucket.store(published, std::memory_order_release);
}

const char* CEventManager::GetGameEventKeyName(uint32_t hash) const noexcept
{
    auto& bucket = m_eventKeyNames[hash & (m_eventKeyNames.size() - 1)];
    for (auto* entry = bucket.load(std::memory_order_acquire); entry; entry = entry->next)
    {
        if (entry->hash == hash)
            return entry->name.c_str();
    }

    return "";
}

CEventManager& CEventManager::GetEventManager()
{
    static CEventManager manager;
    return manager;
}
