/************************************************************************************************
 *  SwiftlyS2 is a scripting framework for Source2-based games.
 *  Copyright (C) 2023-2026 Swiftly Solution SRL via Sava Andrei-Sebastian and it's contributors (samyycX)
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

#ifndef _src_tools_channel_h
#define _src_tools_channel_h

#include <chrono>
#include <condition_variable>
#include <mutex>
#include <utility>
#include <vector>

// A Go-like channel. Unlike a buffered Go channel it is unbounded, so senders never block,
// and receivers take everything queued in one batch. Passing the same vector back in reuses
// its allocation.
template <class T> class Channel
{
public:
    // Returns false, dropping the value, when the channel is closed
    bool Send(T value)
    {
        bool wasEmpty;
        {
            std::lock_guard lock(m_mutex);
            if (m_closed)
                return false;

            wasEmpty = m_buffer.empty();
            m_buffer.push_back(std::move(value));
        }

        // a receiver takes the whole buffer, so one wake-up per batch is enough
        if (wasEmpty)
            m_ready.notify_one();

        return true;
    }

    // Blocks until there is something to take. Like `for v := range ch`, it still returns what
    // was queued before Close, then returns false.
    bool Receive(std::vector<T>& batch)
    {
        batch.clear();

        std::unique_lock lock(m_mutex);
        m_ready.wait(lock, [this] { return !m_buffer.empty() || m_closed; });
        batch.swap(m_buffer);
        return !batch.empty();
    }

    // Receive without blocking
    bool TryReceive(std::vector<T>& batch)
    {
        batch.clear();

        std::lock_guard lock(m_mutex);
        batch.swap(m_buffer);
        return !batch.empty();
    }

    // Like a `select` on a done channel and `time.After`: true when closed, false on timeout
    bool WaitClosed(std::chrono::milliseconds timeout)
    {
        std::unique_lock lock(m_mutex);
        return m_closedSignal.wait_for(lock, timeout, [this] { return m_closed; });
    }

    // `discard` also drops what is still queued
    void Close(bool discard = false)
    {
        {
            std::lock_guard lock(m_mutex);
            m_closed = true;
            if (discard)
                m_buffer.clear();
        }

        m_ready.notify_all();
        m_closedSignal.notify_all();
    }

    // Go can't reopen a channel, this is for owners that restart their worker
    void Open()
    {
        std::lock_guard lock(m_mutex);
        m_closed = false;
    }

    void Clear()
    {
        std::lock_guard lock(m_mutex);
        m_buffer.clear();
    }

private:
    std::mutex m_mutex;
    std::condition_variable m_ready;
    std::condition_variable m_closedSignal;
    std::vector<T> m_buffer;
    bool m_closed = false;
};

#endif
