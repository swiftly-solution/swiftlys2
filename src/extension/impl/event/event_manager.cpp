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

#include "event_manager.h"

#include <core/interfaces/interfaces.h>
#include <extension/extension.h>
#include <profiler/profiler.h>
#include <events/events.h>
#include <server/players/manager.h>

#include <algorithm>
#include <limits>
#include <new>
#include <thread>

extern std::thread::id g_mainThreadId;

ExtensionEventManager g_ExtensionEvent;

static constexpr std::align_val_t kSnapshotAlignment{64};
static thread_local std::array<uint32_t, kAsyncEventCount> tl_AsyncDispatchDepth{};
static thread_local uint32_t tl_TotalAsyncDispatchDepth = 0;

struct ScopedAsyncDispatchGuard
{
    size_t async_idx;
    std::shared_lock<std::shared_mutex> lock;

    ScopedAsyncDispatchGuard(std::shared_mutex& mtx, size_t idx)
        : async_idx(idx)
    {
        if (tl_AsyncDispatchDepth[async_idx] == 0)
        {
            lock = std::shared_lock<std::shared_mutex>(mtx);
        }
        ++tl_AsyncDispatchDepth[async_idx];
        ++tl_TotalAsyncDispatchDepth;
    }

    ~ScopedAsyncDispatchGuard() noexcept
    {
        --tl_TotalAsyncDispatchDepth;
        --tl_AsyncDispatchDepth[async_idx];
    }

    ScopedAsyncDispatchGuard(const ScopedAsyncDispatchGuard&) = delete;
    ScopedAsyncDispatchGuard& operator=(const ScopedAsyncDispatchGuard&) = delete;
};

static constexpr std::array<sw_key_kind, 64> BuildButtonToKeyKindTable() noexcept
{
    std::array<sw_key_kind, 64> table{};
    for (auto& entry : table)
    {
        entry = SW_KEY_UNKNOWN;
    }

    table[0] = SW_KEY_MOUSE1;
    table[1] = SW_KEY_SPACE;
    table[2] = SW_KEY_CTRL;
    table[3] = SW_KEY_W;
    table[4] = SW_KEY_S;
    table[5] = SW_KEY_E;
    table[6] = SW_KEY_ESC;
    table[7] = SW_KEY_A;
    table[8] = SW_KEY_D;
    table[9] = SW_KEY_A;
    table[10] = SW_KEY_D;
    table[11] = SW_KEY_MOUSE2;
    table[13] = SW_KEY_R;
    table[14] = SW_KEY_ALT;
    table[16] = SW_KEY_SHIFT;
    table[20] = SW_KEY_WEAPON1;
    table[21] = SW_KEY_WEAPON2;
    table[23] = SW_KEY_GRENADE1;
    table[24] = SW_KEY_GRENADE2;
    table[33] = SW_KEY_TAB;
    table[35] = SW_KEY_F;
    return table;
}

static constexpr std::array<sw_key_kind, 64> kButtonToKeyKind = BuildButtonToKeyKindTable();

static constexpr size_t AsyncIndex(ExtensionEventKind kind) noexcept
{
    return static_cast<size_t>(kind) - kGameThreadEventCount;
}

sw_key_kind MapButtonToKeyKind(uint32_t button) noexcept
{
    return button < kButtonToKeyKind.size() ? kButtonToKeyKind[button] : SW_KEY_UNKNOWN;
}

ListenerSnapshot* ListenerSnapshot::Allocate(uint32_t count)
{
    static_assert(sizeof(ListenerSnapshot) % alignof(ListenerCallEntry) == 0);
    const size_t total_bytes = sizeof(ListenerSnapshot) + static_cast<size_t>(count) * sizeof(ListenerCallEntry);
    void* raw = ::operator new(total_bytes, kSnapshotAlignment);
    auto* snapshot = ::new (raw) ListenerSnapshot{count};
    return snapshot;
}

void ListenerSnapshot::Destroy(ListenerSnapshot* snapshot) noexcept
{
    if (!snapshot)
    {
        return;
    }

    snapshot->~ListenerSnapshot();
    ::operator delete(snapshot, kSnapshotAlignment);
}

ExtensionEventManager::~ExtensionEventManager()
{
    Shutdown();
}

void ExtensionEventManager::Shutdown()
{
    PROFILE_FUNCTION();

    std::array<uint64_t, kTotalExtensionEventCount - kGameThreadEventCount> listener_ids_to_remove{};
    {
        std::lock_guard<std::mutex> lock(m_Mutex);

        for (auto& slot : m_Slots)
        {
            slot.active_gen.store(0, std::memory_order_release);
            slot.owner = nullptr;
            slot.fn = nullptr;
            slot.user_data = nullptr;
        }

        for (auto& channel : m_ChannelSlots)
        {
            channel.clear();
        }
        m_FreeSlots.clear();

        for (auto& snap_atomic : m_GameSnapshots)
        {
            ListenerSnapshot* snap = snap_atomic.exchange(nullptr, std::memory_order_acq_rel);
            ListenerSnapshot::Destroy(snap);
        }

        for (const auto& retired : m_RetiredSnapshots)
        {
            ListenerSnapshot::Destroy(retired.snapshot);
        }
        m_RetiredSnapshots.clear();
        m_HasRetiredSnapshots.store(false, std::memory_order_release);

        {
            std::lock_guard<std::mutex> async_lock(m_AsyncSnapshotMutex);
            for (auto& snap : m_AsyncSnapshots)
            {
                snap.reset();
            }
        }

        for (size_t i = 0; i < m_AsyncCounts.size(); ++i)
        {
            m_AsyncCounts[i].store(0, std::memory_order_release);
            listener_ids_to_remove[i] = m_EngineListenerIds[i];
            m_EngineListenerIds[i] = 0;
        }
        m_PendingAsyncBarriers.clear();
    }

    if (listener_ids_to_remove[AsyncIndex(ExtensionEventKind::ConVarValueChanged)] != 0)
    {
        g_ConvarManager.RemoveGlobalChangeListener(listener_ids_to_remove[AsyncIndex(ExtensionEventKind::ConVarValueChanged)]);
    }
    if (listener_ids_to_remove[AsyncIndex(ExtensionEventKind::ConVarCreated)] != 0)
    {
        g_ConvarManager.RemoveConvarCreatedListener(listener_ids_to_remove[AsyncIndex(ExtensionEventKind::ConVarCreated)]);
    }
    if (listener_ids_to_remove[AsyncIndex(ExtensionEventKind::ConCommandCreated)] != 0)
    {
        g_ConvarManager.RemoveConCommandCreatedListener(listener_ids_to_remove[AsyncIndex(ExtensionEventKind::ConCommandCreated)]);
    }
    if (listener_ids_to_remove[AsyncIndex(ExtensionEventKind::ConsoleOutput)] != 0)
    {
        CConsoleOutput::GetConsoleOutput().RemoveConsoleListener(listener_ids_to_remove[AsyncIndex(ExtensionEventKind::ConsoleOutput)]);
    }

    for (size_t async_idx = 0; async_idx < kAsyncEventCount; ++async_idx)
    {
        if (tl_AsyncDispatchDepth[async_idx] == 0)
        {
            std::unique_lock<std::shared_mutex> barrier(m_AsyncDispatchMutexes[async_idx]);
        }
    }
}

sw_event_listener ExtensionEventManager::Register(
    Extension* owner,
    ExtensionEventKind kind,
    uint8_t abi_version,
    void* callback,
    void* user_data
)
{
    PROFILE_FUNCTION();

    if (!owner || !callback || static_cast<size_t>(kind) >= kTotalExtensionEventCount)
    {
        return SW_INVALID_LISTENER;
    }

    std::lock_guard<std::mutex> lock(m_Mutex);
    if (owner->event_registration_closed_)
    {
        return SW_INVALID_LISTENER;
    }

    uint32_t slot_idx = 0;
    if (!m_FreeSlots.empty())
    {
        slot_idx = m_FreeSlots.back();
        m_FreeSlots.pop_back();
    }
    else
    {
        if (m_Slots.size() >= static_cast<size_t>((std::numeric_limits<uint32_t>::max)() - 1))
        {
            return SW_INVALID_LISTENER;
        }
        slot_idx = static_cast<uint32_t>(m_Slots.size());
        m_Slots.emplace_back();
    }

    RegistrationSlot& slot = m_Slots[slot_idx];
    uint32_t gen = slot.next_gen++;
    if (gen == 0)
    {
        gen = slot.next_gen++;
    }

    slot.owner = owner;
    slot.kind = kind;
    slot.abi_version = abi_version;
    slot.fn = callback;
    slot.user_data = user_data;
    slot.active_gen.store(gen, std::memory_order_release);

    auto& channel = m_ChannelSlots[static_cast<size_t>(kind)];
    const bool was_empty = channel.empty();
    channel.push_back(slot_idx);

    if (was_empty &&
        kind == ExtensionEventKind::ClientKeyStateChanged &&
        std::atomic_ref(g_pOnClientKeyStateChangedCallback).load(std::memory_order_acquire) == nullptr)
    {
        g_PlayerManager.RequestButtonSync();
    }

    RebuildChannelLocked(kind);
    if (was_empty)
    {
        OnFirstListenerLocked(kind);
    }

    return (static_cast<uint64_t>(gen) << 32) | static_cast<uint64_t>(slot_idx + 1);
}

bool ExtensionEventManager::Unregister(Extension* owner, sw_event_listener handle)
{
    PROFILE_FUNCTION();

    if (!owner || handle == SW_INVALID_LISTENER)
    {
        return false;
    }

    const uint32_t raw_slot = static_cast<uint32_t>(handle & 0xFFFFFFFFu);
    const uint32_t gen = static_cast<uint32_t>(handle >> 32);
    if (raw_slot == 0 || gen == 0)
    {
        return false;
    }

    const uint32_t slot_idx = raw_slot - 1;

    ExtensionEventKind removed_kind = ExtensionEventKind::Tick;
    bool wait_now = false;
    {
        std::lock_guard<std::mutex> lock(m_Mutex);
        if (slot_idx >= m_Slots.size())
        {
            return false;
        }

        RegistrationSlot& slot = m_Slots[slot_idx];
        if (slot.owner != owner || slot.active_gen.load(std::memory_order_relaxed) != gen)
        {
            return false;
        }

        removed_kind = slot.kind;
        slot.active_gen.store(0, std::memory_order_release);
        slot.owner = nullptr;
        slot.fn = nullptr;
        slot.user_data = nullptr;
        m_FreeSlots.push_back(slot_idx);

        auto& channel = m_ChannelSlots[static_cast<size_t>(removed_kind)];
        std::erase(channel, slot_idx);

        RebuildChannelLocked(removed_kind);
        if (channel.empty())
        {
            OnLastListenerLocked(removed_kind);
        }

        if (static_cast<size_t>(removed_kind) >= kGameThreadEventCount)
        {
            const size_t async_idx = AsyncIndex(removed_kind);
            if (tl_TotalAsyncDispatchDepth == 0)
            {
                // Track in-flight unregister waits under m_Mutex so a concurrent PurgeExtension
                // cannot observe an empty slot list and return before the barrier completes.
                ++m_PendingAsyncBarriers[owner].inflight_unregisters[async_idx];
                wait_now = true;
            }
            else
            {
                // Defer waiting when called from inside any async dispatch to prevent cross-channel AB-BA deadlocks.
                m_PendingAsyncBarriers[owner].deferred_mask |= static_cast<uint8_t>(1u << async_idx);
            }
        }
    }

    if (wait_now)
    {
        WaitAsyncDispatchBarrier(removed_kind);

        std::lock_guard<std::mutex> lock(m_Mutex);
        if (auto it = m_PendingAsyncBarriers.find(owner); it != m_PendingAsyncBarriers.end())
        {
            const size_t async_idx = AsyncIndex(removed_kind);
            if (it->second.inflight_unregisters[async_idx] > 0)
            {
                --it->second.inflight_unregisters[async_idx];
            }
            if (it->second.Empty())
            {
                m_PendingAsyncBarriers.erase(it);
            }
        }
    }
    return true;
}

void ExtensionEventManager::PurgeExtension(Extension* owner)
{
    PROFILE_FUNCTION();

    if (!owner)
    {
        return;
    }

    std::array<bool, kAsyncEventCount> purged_async_channels{};
    {
        std::lock_guard<std::mutex> lock(m_Mutex);
        // In-flight callbacks can still try to register while we wait for them below.
        owner->event_registration_closed_ = true;

        std::array<bool, kTotalExtensionEventCount> dirty_channels{};
        for (uint32_t slot_idx = 0; slot_idx < static_cast<uint32_t>(m_Slots.size()); ++slot_idx)
        {
            RegistrationSlot& slot = m_Slots[slot_idx];
            if (slot.owner != owner || slot.active_gen.load(std::memory_order_relaxed) == 0)
            {
                continue;
            }

            const ExtensionEventKind kind = slot.kind;
            if (static_cast<size_t>(kind) >= kGameThreadEventCount)
            {
                purged_async_channels[AsyncIndex(kind)] = true;
            }

            slot.active_gen.store(0, std::memory_order_release);
            slot.owner = nullptr;
            slot.fn = nullptr;
            slot.user_data = nullptr;
            m_FreeSlots.push_back(slot_idx);

            std::erase(m_ChannelSlots[static_cast<size_t>(kind)], slot_idx);
            dirty_channels[static_cast<size_t>(kind)] = true;
        }

        for (size_t i = 0; i < kTotalExtensionEventCount; ++i)
        {
            if (!dirty_channels[i])
            {
                continue;
            }

            const auto kind = static_cast<ExtensionEventKind>(i);
            RebuildChannelLocked(kind);
            if (m_ChannelSlots[i].empty())
            {
                OnLastListenerLocked(kind);
            }
        }

        if (auto pending_it = m_PendingAsyncBarriers.find(owner); pending_it != m_PendingAsyncBarriers.end())
        {
            PendingAsyncBarrierState& state = pending_it->second;
            for (size_t async_idx = 0; async_idx < kAsyncEventCount; ++async_idx)
            {
                if (state.inflight_unregisters[async_idx] > 0 ||
                    (state.deferred_mask & static_cast<uint8_t>(1u << async_idx)) != 0)
                {
                    purged_async_channels[async_idx] = true;
                }
            }
            state.deferred_mask = 0;
            if (state.Empty())
            {
                m_PendingAsyncBarriers.erase(pending_it);
            }
        }
    }

    // Ensure any in-flight async callbacks on other threads return before dlclose/FreeLibrary.
    // Wait on every purged channel not currently active on this thread's call stack.
    for (size_t async_idx = 0; async_idx < kAsyncEventCount; ++async_idx)
    {
        if (purged_async_channels[async_idx] && tl_AsyncDispatchDepth[async_idx] == 0)
        {
            std::unique_lock<std::shared_mutex> barrier(m_AsyncDispatchMutexes[async_idx]);
        }
    }
}

bool ExtensionEventManager::IsInAsyncDispatch() const noexcept
{
    return tl_TotalAsyncDispatchDepth != 0;
}

void ExtensionEventManager::WaitAsyncDispatchBarrier(ExtensionEventKind kind)
{
    if (static_cast<size_t>(kind) < kGameThreadEventCount)
    {
        return;
    }

    if (tl_TotalAsyncDispatchDepth == 0)
    {
        const size_t async_idx = AsyncIndex(kind);
        std::unique_lock<std::shared_mutex> barrier(m_AsyncDispatchMutexes[async_idx]);
    }
}

void ExtensionEventManager::RebuildChannelLocked(ExtensionEventKind kind)
{
    const size_t kind_idx = static_cast<size_t>(kind);
    const auto& slot_indices = m_ChannelSlots[kind_idx];

    ListenerSnapshot* new_snapshot = nullptr;
    if (!slot_indices.empty())
    {
        new_snapshot = ListenerSnapshot::Allocate(static_cast<uint32_t>(slot_indices.size()));
        ListenerCallEntry* entries = new_snapshot->Entries();
        for (size_t i = 0; i < slot_indices.size(); ++i)
        {
            const RegistrationSlot& slot = m_Slots[slot_indices[i]];
            entries[i] = ListenerCallEntry{
                .fn = slot.fn,
                .user_data = slot.user_data,
                .active_gen = &slot.active_gen,
                .expected_gen = slot.active_gen.load(std::memory_order_relaxed),
                .abi_version = slot.abi_version,
            };
        }
    }

    if (kind_idx < kGameThreadEventCount)
    {
        ListenerSnapshot* old_snapshot = m_GameSnapshots[kind_idx].exchange(new_snapshot, std::memory_order_acq_rel);
        if (old_snapshot)
        {
            old_snapshot->has_removed.store(true, std::memory_order_release);
            RetireGameSnapshotLocked(old_snapshot);
        }
    }
    else
    {
        const size_t async_idx = AsyncIndex(kind);
        AsyncSnapshotPtr new_ptr(new_snapshot, AsyncSnapshotDeleter{});
        AsyncSnapshotPtr old_ptr;
        {
            std::lock_guard<std::mutex> async_lock(m_AsyncSnapshotMutex);
            old_ptr = std::move(m_AsyncSnapshots[async_idx]);
            m_AsyncSnapshots[async_idx] = std::move(new_ptr);
        }
        if (old_ptr)
        {
            old_ptr->has_removed.store(true, std::memory_order_release);
        }
        m_AsyncCounts[async_idx].store(static_cast<uint32_t>(slot_indices.size()), std::memory_order_release);
    }
}

void ExtensionEventManager::RetireGameSnapshotLocked(ListenerSnapshot* old_snapshot)
{
    if (!old_snapshot)
    {
        return;
    }

    if (std::this_thread::get_id() == g_mainThreadId && GameDispatchScope::s_Depth == 0)
    {
        ListenerSnapshot::Destroy(old_snapshot);
        return;
    }

    m_RetiredSnapshots.push_back(RetiredSnapshot{
        .snapshot = old_snapshot,
        .retire_epoch = m_QuiescentEpoch.load(std::memory_order_acquire),
    });
    m_HasRetiredSnapshots.store(true, std::memory_order_release);
}

void ExtensionEventManager::AdvanceQuiescentEpoch() noexcept
{
    if (GameDispatchScope::s_Depth != 0)
    {
        return;
    }

    m_QuiescentEpoch.fetch_add(1, std::memory_order_acq_rel);
    if (m_HasRetiredSnapshots.load(std::memory_order_acquire)) [[unlikely]]
    {
        CollectRetiredSnapshots();
    }
}

void ExtensionEventManager::CollectRetiredSnapshots()
{
    PROFILE_FUNCTION();

    std::vector<ListenerSnapshot*> reclaimable;
    {
        std::lock_guard<std::mutex> lock(m_Mutex);
        const uint64_t current_epoch = m_QuiescentEpoch.load(std::memory_order_acquire);

        auto it = m_RetiredSnapshots.begin();
        while (it != m_RetiredSnapshots.end())
        {
            if (current_epoch - it->retire_epoch >= 2)
            {
                reclaimable.push_back(it->snapshot);
                it = m_RetiredSnapshots.erase(it);
            }
            else
            {
                ++it;
            }
        }

        if (m_RetiredSnapshots.empty())
        {
            m_HasRetiredSnapshots.store(false, std::memory_order_release);
        }
    }

    for (ListenerSnapshot* snap : reclaimable)
    {
        ListenerSnapshot::Destroy(snap);
    }
}

void ExtensionEventManager::OnFirstListenerLocked(ExtensionEventKind kind)
{
    if (static_cast<size_t>(kind) < kGameThreadEventCount)
    {
        return;
    }

    const size_t async_idx = AsyncIndex(kind);
    if (m_EngineListenerIds[async_idx] != 0)
    {
        return;
    }

    switch (kind)
    {
        case ExtensionEventKind::ConVarValueChanged:
            m_EngineListenerIds[async_idx] = g_ConvarManager.AddGlobalChangeListener(
                [](const char* name, int slot, const char* new_val, const char* old_val) {
                    g_ExtensionEvent.DispatchConVarValueChanged(name, slot, new_val, old_val);
                }
            );
            break;
        case ExtensionEventKind::ConVarCreated:
            m_EngineListenerIds[async_idx] = g_ConvarManager.AddConvarCreatedListener(
                [](const char* name) {
                    g_ExtensionEvent.DispatchConVarCreated(name);
                }
            );
            break;
        case ExtensionEventKind::ConCommandCreated:
            m_EngineListenerIds[async_idx] = g_ConvarManager.AddConCommandCreatedListener(
                [](const char* name) {
                    g_ExtensionEvent.DispatchConCommandCreated(name);
                }
            );
            break;
        case ExtensionEventKind::ConsoleOutput:
            m_EngineListenerIds[async_idx] = CConsoleOutput::GetConsoleOutput().AddConsoleListener(
                [](const std::string& message) {
                    g_ExtensionEvent.DispatchConsoleOutput(message.c_str());
                }
            );
            break;
        default:
            break;
    }
}

void ExtensionEventManager::OnLastListenerLocked(ExtensionEventKind kind)
{
    if (static_cast<size_t>(kind) < kGameThreadEventCount)
    {
        return;
    }

    const size_t async_idx = AsyncIndex(kind);
    const uint64_t id = m_EngineListenerIds[async_idx];
    if (id == 0)
    {
        return;
    }
    m_EngineListenerIds[async_idx] = 0;

    switch (kind)
    {
        case ExtensionEventKind::ConVarValueChanged:
            g_ConvarManager.RemoveGlobalChangeListener(id);
            break;
        case ExtensionEventKind::ConVarCreated:
            g_ConvarManager.RemoveConvarCreatedListener(id);
            break;
        case ExtensionEventKind::ConCommandCreated:
            g_ConvarManager.RemoveConCommandCreatedListener(id);
            break;
        case ExtensionEventKind::ConsoleOutput:
            CConsoleOutput::GetConsoleOutput().RemoveConsoleListener(id);
            break;
        default:
            break;
    }
}

ExtensionEventManager::AsyncSnapshotPtr ExtensionEventManager::LoadAsyncSnapshot(ExtensionEventKind kind) const
{
    std::lock_guard<std::mutex> lock(m_AsyncSnapshotMutex);
    return m_AsyncSnapshots[AsyncIndex(kind)];
}

void ExtensionEventManager::DispatchConVarValueChanged(const char* name, int32_t player_id, const char* new_value, const char* old_value)
{
    PROFILE_FUNCTION();

    const size_t async_idx = AsyncIndex(ExtensionEventKind::ConVarValueChanged);
    ScopedAsyncDispatchGuard dispatch_guard(m_AsyncDispatchMutexes[async_idx], async_idx);

    AsyncSnapshotPtr snap = LoadAsyncSnapshot(ExtensionEventKind::ConVarValueChanged);
    if (!snap)
    {
        return;
    }

    const ListenerCallEntry* entries = snap->Entries();
    const uint32_t count = snap->count;
    const char* safe_name = name ? name : "";
    const char* safe_new = new_value ? new_value : "";
    const char* safe_old = old_value ? old_value : "";

    for (uint32_t i = 0; i < count; ++i)
    {
        if (entries[i].active_gen->load(std::memory_order_acquire) == entries[i].expected_gen)
        {
            if (entries[i].abi_version == 1)
            {
                reinterpret_cast<sw_on_convar_value_changed_00001_fn>(entries[i].fn)(
                    safe_name,
                    player_id,
                    safe_new,
                    safe_old,
                    entries[i].user_data
                );
            }
        }
    }
}

void ExtensionEventManager::DispatchConVarCreated(const char* name)
{
    PROFILE_FUNCTION();

    const size_t async_idx = AsyncIndex(ExtensionEventKind::ConVarCreated);
    ScopedAsyncDispatchGuard dispatch_guard(m_AsyncDispatchMutexes[async_idx], async_idx);

    AsyncSnapshotPtr snap = LoadAsyncSnapshot(ExtensionEventKind::ConVarCreated);
    if (!snap)
    {
        return;
    }

    const ListenerCallEntry* entries = snap->Entries();
    const uint32_t count = snap->count;
    const char* safe_name = name ? name : "";

    for (uint32_t i = 0; i < count; ++i)
    {
        if (entries[i].active_gen->load(std::memory_order_acquire) == entries[i].expected_gen)
        {
            if (entries[i].abi_version == 1)
            {
                reinterpret_cast<sw_on_convar_created_00001_fn>(entries[i].fn)(safe_name, entries[i].user_data);
            }
        }
    }
}

void ExtensionEventManager::DispatchConCommandCreated(const char* name)
{
    PROFILE_FUNCTION();

    const size_t async_idx = AsyncIndex(ExtensionEventKind::ConCommandCreated);
    ScopedAsyncDispatchGuard dispatch_guard(m_AsyncDispatchMutexes[async_idx], async_idx);

    AsyncSnapshotPtr snap = LoadAsyncSnapshot(ExtensionEventKind::ConCommandCreated);
    if (!snap)
    {
        return;
    }

    const ListenerCallEntry* entries = snap->Entries();
    const uint32_t count = snap->count;
    const char* safe_name = name ? name : "";

    for (uint32_t i = 0; i < count; ++i)
    {
        if (entries[i].active_gen->load(std::memory_order_acquire) == entries[i].expected_gen)
        {
            if (entries[i].abi_version == 1)
            {
                reinterpret_cast<sw_on_concommand_created_00001_fn>(entries[i].fn)(safe_name, entries[i].user_data);
            }
        }
    }
}

void ExtensionEventManager::DispatchConsoleOutput(const char* message)
{
    PROFILE_FUNCTION();

    const size_t async_idx = AsyncIndex(ExtensionEventKind::ConsoleOutput);
    ScopedAsyncDispatchGuard dispatch_guard(m_AsyncDispatchMutexes[async_idx], async_idx);

    AsyncSnapshotPtr snap = LoadAsyncSnapshot(ExtensionEventKind::ConsoleOutput);
    if (snap)
    {
        const ListenerCallEntry* entries = snap->Entries();
        const uint32_t count = snap->count;
        const char* safe_msg = message ? message : "";

        for (uint32_t i = 0; i < count; ++i)
        {
            if (entries[i].active_gen->load(std::memory_order_acquire) == entries[i].expected_gen)
            {
                if (entries[i].abi_version == 1)
                {
                    reinterpret_cast<sw_on_console_output_00001_fn>(entries[i].fn)(safe_msg, entries[i].user_data);
                }
            }
        }
    }
}
