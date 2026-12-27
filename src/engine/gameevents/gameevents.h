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

#ifndef src_engine_gameevents_gameevents_h
#define src_engine_gameevents_gameevents_h

#include <ankerl/unordered_dense.h>

#include <array>
#include <atomic>
#include <cstdint>
#include <functional>
#include <memory>
#include <mutex>

#include <set>
#include <string>
#include <utility>
#include <vector>

#include <public/game/igameevents.h>
 // WHY THE ACTUAL FUCK YOU NEED THIS TO COMPILE ?????????????
#include <public/entity2/entitysystem.h>

// to supercede, return 1
// IGameEvent* event, bool& dont_broadcast, uint32_t hash
using GameEventFireHandler = std::function<int(IGameEvent*, bool&, uint32_t)>;

class CEventManager : public IGameEventListener2
{
public:
    static constexpr uint32_t kEventHookPre = 1u << 0;
    static constexpr uint32_t kEventHookPost = 1u << 1;
    static constexpr uint32_t kEventHookDirect = 1u << 2;

    void Initialize();

    void OnServerStartup();

    void RegisterGameEventListener(std::string event_name);
    void UnregisterGameEventListener(std::string event_name);
    [[nodiscard]] bool IsEventRegistered(uint32_t event_hash);

    void SetGameEventFireHandler(GameEventFireHandler handler);
    void SetPostGameEventFireHandler(GameEventFireHandler handler);
    
    [[nodiscard]] int GetGameEventListenerID(std::string event_name);
    void RegisterGameEventKeyName(uint32_t hash, std::string key_name);
    [[nodiscard]] const char* GetGameEventKeyName(uint32_t hash) const noexcept;

    [[nodiscard]] IGameEventManager2* GetGameEventManager();

    void FireGameEvent(IGameEvent* event) override;

    void SetEventHookMask(uint32_t event_hash, uint32_t mask) noexcept;
    [[nodiscard]] uint32_t GetEventFlags(uint32_t event_hash) const noexcept;

private:
    using EventFlagsMap = ankerl::unordered_dense::map<uint32_t, uint32_t>;

    void PublishEventFlagsSnapshotLocked();
    void RegisterGameEventListenerID(std::string event_name, int id);
    void QueueListener(const std::string& event_name);
    void AddEngineListener(const std::string& event_name);
    void DrainEngineListeners();

    std::mutex m_mtxLock;
    std::set<std::string> m_pendingListeners;
    bool m_bListenersReady = false;
    bool m_bDrainingListeners = false;

    std::mutex m_mtxRegisteredEvents;
    EventFlagsMap m_eventFlags;
    std::atomic<const EventFlagsMap*> m_activeEventFlags{nullptr};
    std::vector<std::unique_ptr<EventFlagsMap>> m_eventFlagsSnapshots;

    struct EventListenerID
    {
        const std::string name;
        std::atomic<int> id;
        EventListenerID* const next;

        EventListenerID(std::string event_name, int value, EventListenerID* next_entry)
            : name(std::move(event_name)), id(value), next(next_entry) {}
    };

    // Entries stay alive until manager destruction; published names and links never change.
    std::array<std::atomic<EventListenerID*>, 256> m_eventListenerIDs{};
    std::vector<std::unique_ptr<EventListenerID>> m_eventListenerIDEntries;

    struct EventKeyName
    {
        const uint32_t hash;
        const std::string name;
        EventKeyName* const next;

        EventKeyName(uint32_t key_hash, std::string key_name, EventKeyName* next_entry)
            : hash(key_hash), name(std::move(key_name)), next(next_entry) {}
    };

    // Entries stay alive until manager destruction; published names and links never change.
    std::array<std::atomic<EventKeyName*>, 256> m_eventKeyNames{};
    std::vector<std::unique_ptr<EventKeyName>> m_eventKeyNameEntries;
};

extern CEventManager g_GameEventManager;

#endif
