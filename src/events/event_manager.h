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

#ifndef _src_events_event_manager_h
#define _src_events_event_manager_h

#include <api/extension/sw_extension.h>
#include <events/event_owner.h>

#include <array>
#include <atomic>
#include <cstddef>
#include <functional>
#include <cstdint>
#include <deque>
#include <memory>
#include <mutex>
#include <shared_mutex>
#include <string>
#include <thread>
#include <vector>

#include <ankerl/unordered_dense.h>

enum class ExtensionEventKind : uint8_t
{
    Tick = 0,
    WorldUpdate,
    StartupServer,
    MapLoad,
    MapUnload,
    SteamAPIActivated,
    PrecacheResource,
    ClientConnected,
    ClientConnectionEstablished,
    ClientPutInServer,
    ClientDisconnected,
    ClientKeyStateChanged,
    ClientVoice,
    ClientSettingsChanged,
    ClientSteamAuthorize,
    ClientSteamAuthorizeFail,
    EntityCreated,
    EntitySpawned,
    EntityDeleted,
    EntityParentChanged,
    CommandExecutePre,
    CommandExecutePost,
    // Async / engine-managed listener channels start here:
    ConVarValueChanged,
    ConVarCreated,
    ConCommandCreated,
    ConsoleOutput,
    Count
};

constexpr size_t kGameThreadEventCount = static_cast<size_t>(ExtensionEventKind::ConVarValueChanged);
constexpr size_t kTotalExtensionEventCount = static_cast<size_t>(ExtensionEventKind::Count);
constexpr size_t kAsyncEventCount = kTotalExtensionEventCount - kGameThreadEventCount;

struct ListenerCallEntry
{
    void* fn;
    void* user_data;
    const std::atomic<uint32_t>* active_gen;
    uint32_t expected_gen;
    uint8_t abi_version;
};

struct alignas(8) ListenerSnapshot
{
    uint32_t count;
    std::atomic<bool> has_removed{false};

    ListenerCallEntry* Entries() noexcept
    {
        return reinterpret_cast<ListenerCallEntry*>(this + 1);
    }

    const ListenerCallEntry* Entries() const noexcept
    {
        return reinterpret_cast<const ListenerCallEntry*>(this + 1);
    }

    static ListenerSnapshot* Allocate(uint32_t count);
    static void Destroy(ListenerSnapshot* snapshot) noexcept;
};

// What the engine provides to the event manager. Core sets it at startup, so this module
// doesn't depend on the convar or console managers or on the player manager.
struct ExtensionEventHooks
{
    std::function<uint64_t(std::function<void(const char*, int, const char*, const char*)>)> addConVarValueChanged;
    std::function<void(uint64_t)> removeConVarValueChanged;
    std::function<uint64_t(std::function<void(const char*)>)> addConVarCreated;
    std::function<void(uint64_t)> removeConVarCreated;
    std::function<uint64_t(std::function<void(const char*)>)> addConCommandCreated;
    std::function<void(uint64_t)> removeConCommandCreated;
    std::function<uint64_t(std::function<void(const std::string&)>)> addConsoleOutput;
    std::function<void(uint64_t)> removeConsoleOutput;
    std::function<void()> requestButtonSync;
};

class ExtensionEventManager
{
public:
    ExtensionEventManager() = default;
    ~ExtensionEventManager();

    ExtensionEventManager(const ExtensionEventManager&) = delete;
    ExtensionEventManager& operator=(const ExtensionEventManager&) = delete;

    void SetHooks(ExtensionEventHooks hooks);
    void SetMainThread(std::thread::id mainThread);

    sw_event_listener Register(
        EventOwner* owner,
        ExtensionEventKind kind,
        uint8_t abi_version,
        void* callback,
        void* user_data
    );

    bool Unregister(EventOwner* owner, sw_event_listener handle);
    void PurgeExtension(EventOwner* owner);
    bool IsInAsyncDispatch() const noexcept;
    void Shutdown();

    void AdvanceQuiescentEpoch() noexcept;

    [[nodiscard]] bool HasListeners(ExtensionEventKind kind) const noexcept
    {
        const size_t idx = static_cast<size_t>(kind);
        if (idx < kGameThreadEventCount)
        {
            return m_GameSnapshots[idx].load(std::memory_order_acquire) != nullptr;
        }
        return m_AsyncCounts[idx - kGameThreadEventCount].load(std::memory_order_acquire) != 0;
    }

    template <typename Invoker>
    void DispatchGameVoid(ExtensionEventKind kind, Invoker&& invoker) noexcept
    {
        const ListenerSnapshot* snap = m_GameSnapshots[static_cast<size_t>(kind)].load(std::memory_order_acquire);
        if (!snap) [[likely]]
        {
            return;
        }

        GameDispatchScope scope;
        const ListenerCallEntry* entries = snap->Entries();
        const uint32_t count = snap->count;

        for (uint32_t i = 0; i < count; ++i)
        {
            if (snap->has_removed.load(std::memory_order_relaxed)) [[unlikely]]
            {
                if (entries[i].active_gen->load(std::memory_order_acquire) != entries[i].expected_gen)
                {
                    continue;
                }
            }
            invoker(entries[i]);
        }
    }

    template <typename Invoker>
    sw_hook_result DispatchGameHook(ExtensionEventKind kind, Invoker&& invoker) noexcept
    {
        const ListenerSnapshot* snap = m_GameSnapshots[static_cast<size_t>(kind)].load(std::memory_order_acquire);
        if (!snap) [[likely]]
        {
            return SW_HOOK_CONTINUE;
        }

        GameDispatchScope scope;
        const ListenerCallEntry* entries = snap->Entries();
        const uint32_t count = snap->count;

        sw_hook_result final_result = SW_HOOK_CONTINUE;
        for (uint32_t i = 0; i < count; ++i)
        {
            if (snap->has_removed.load(std::memory_order_relaxed)) [[unlikely]]
            {
                if (entries[i].active_gen->load(std::memory_order_acquire) != entries[i].expected_gen)
                {
                    continue;
                }
            }

            const sw_hook_result res = invoker(entries[i]);
            if (res == SW_HOOK_STOP)
            {
                return SW_HOOK_STOP;
            }
            if (res == SW_HOOK_HANDLED)
            {
                return (final_result == SW_HOOK_CANCEL_ORIGINAL) ? SW_HOOK_STOP : SW_HOOK_HANDLED;
            }
            if (res == SW_HOOK_CANCEL_ORIGINAL)
            {
                final_result = SW_HOOK_CANCEL_ORIGINAL;
            }
        }

        return final_result;
    }

    void DispatchConVarValueChanged(const char* name, int32_t player_id, const char* new_value, const char* old_value);
    void DispatchConVarCreated(const char* name);
    void DispatchConCommandCreated(const char* name);
    void DispatchConsoleOutput(const char* message);

private:
    struct GameDispatchScope
    {
        GameDispatchScope() noexcept
        {
            ++s_Depth;
        }

        ~GameDispatchScope() noexcept
        {
            --s_Depth;
        }

        static inline thread_local uint32_t s_Depth = 0;
    };

    struct RegistrationSlot
    {
        std::atomic<uint32_t> active_gen{0};
        uint32_t next_gen = 1;
        EventOwner* owner = nullptr;
        ExtensionEventKind kind = ExtensionEventKind::Tick;
        uint8_t abi_version = 1;
        void* fn = nullptr;
        void* user_data = nullptr;
    };

    struct RetiredSnapshot
    {
        ListenerSnapshot* snapshot;
        uint64_t retire_epoch;
    };

    struct AsyncSnapshotDeleter
    {
        void operator()(ListenerSnapshot* snapshot) const noexcept
        {
            ListenerSnapshot::Destroy(snapshot);
        }
    };

    using AsyncSnapshotPtr = std::shared_ptr<ListenerSnapshot>;

    void RebuildChannelLocked(ExtensionEventKind kind);
    void RetireGameSnapshotLocked(ListenerSnapshot* old_snapshot);
    void CollectRetiredSnapshots();
    void OnFirstListenerLocked(ExtensionEventKind kind);
    void OnLastListenerLocked(ExtensionEventKind kind);
    void WaitAsyncDispatchBarrier(ExtensionEventKind kind);
    AsyncSnapshotPtr LoadAsyncSnapshot(ExtensionEventKind kind) const;

    mutable std::mutex m_Mutex;
    std::deque<RegistrationSlot> m_Slots;
    std::vector<uint32_t> m_FreeSlots;
    std::array<std::vector<uint32_t>, kTotalExtensionEventCount> m_ChannelSlots;

    std::array<std::atomic<ListenerSnapshot*>, kGameThreadEventCount> m_GameSnapshots{};
    std::vector<RetiredSnapshot> m_RetiredSnapshots;
    std::atomic<bool> m_HasRetiredSnapshots{false};
    std::atomic<uint64_t> m_QuiescentEpoch{1};

    mutable std::mutex m_AsyncSnapshotMutex;
    std::array<AsyncSnapshotPtr, kAsyncEventCount> m_AsyncSnapshots{};
    struct PendingAsyncBarrierState
    {
        std::array<uint32_t, kAsyncEventCount> inflight_unregisters{};
        uint8_t deferred_mask = 0;

        bool Empty() const noexcept
        {
            if (deferred_mask != 0)
            {
                return false;
            }
            for (uint32_t count : inflight_unregisters)
            {
                if (count != 0)
                {
                    return false;
                }
            }
            return true;
        }
    };

    std::array<std::atomic<uint32_t>, kAsyncEventCount> m_AsyncCounts{};
    std::array<uint64_t, kAsyncEventCount> m_EngineListenerIds{};
    ExtensionEventHooks m_Hooks;
    std::thread::id m_MainThread;
    std::array<std::shared_mutex, kAsyncEventCount> m_AsyncDispatchMutexes{};
    ankerl::unordered_dense::map<EventOwner*, PendingAsyncBarrierState> m_PendingAsyncBarriers;
};

extern ExtensionEventManager g_ExtensionEvent;

[[nodiscard]] sw_key_kind MapButtonToKeyKind(uint32_t button) noexcept;

#endif
