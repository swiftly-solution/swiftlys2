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

#ifndef _src_netmessages_netmessages_h
#define _src_netmessages_netmessages_h

#include <atomic>
#include <cstdint>
#include <functional>

 // ofc you need to stay here
#include <public/engine2/igameeventsystem.h>
#include <utils/bitvec.h>

enum NetMessageHookType : int
{
    NetMessageHook_Server = 0,
    NetMessageHook_Client = 1,
    NetMessageHook_ServerInternal = 2,
    NetMessageHook_Count
};

class CNetMessages
{
public:
    static CNetMessages& GetNetMessages();

    void RegisterMessageHook(NetMessageHookType type, int messageid);
    void UnregisterMessageHook(NetMessageHookType type, int messageid);

    void SetServerMessageSendHandler(std::function<int(uint64_t*, int, void*)> handler);
    void SetClientMessageSendHandler(std::function<int(int, int, void*)> handler);
    void SetServerMessageInternalSendHandler(std::function<int(int, int, void*)> handler);
    // Receives the events a client listens to, so the owning player can store them
    void SetListenEventsHandler(std::function<void(int, CBitVector<8192>&)> handler);

    [[nodiscard]] bool HasAnyHooks(NetMessageHookType type) const noexcept
    {
        return m_activeHookCounts[type].load(std::memory_order_acquire) != 0;
    }

    [[nodiscard]] bool IsMessageRegistered(NetMessageHookType type, int messageid) const noexcept
    {
        if (static_cast<uint32_t>(messageid) >= static_cast<uint32_t>(MESSAGE_COUNT)) [[unlikely]]
            return false;
        return (m_registeredMessages[type][messageid >> 6].load(std::memory_order_acquire) & (1ULL << (messageid & 63))) != 0;
    }

private:
    [[nodiscard]] static bool IsValidHook(NetMessageHookType type, int messageid);

    static constexpr int MESSAGE_COUNT = 16385;
    std::atomic<uint64_t> m_registeredMessages[NetMessageHook_Count][(MESSAGE_COUNT + 63) / 64]{};
    std::atomic<uint32_t> m_activeHookCounts[NetMessageHook_Count]{};
};

[[nodiscard]] bool IsPostEventAbstractHookBypassed() noexcept;

class ScopedBypassPostEventAbstractHook
{
public:
    ScopedBypassPostEventAbstractHook() noexcept;
    ~ScopedBypassPostEventAbstractHook() noexcept;

    ScopedBypassPostEventAbstractHook(const ScopedBypassPostEventAbstractHook&) = delete;
    ScopedBypassPostEventAbstractHook& operator=(const ScopedBypassPostEventAbstractHook&) = delete;
};

#endif
