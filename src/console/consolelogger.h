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

#ifndef src_monitor_consolelogger_consolelogger_h
#define src_monitor_consolelogger_consolelogger_h

#include <tools/channel.h>

#include <cstdint>
#include <filesystem>
#include <string>
#include <thread>
#include <variant>
#include <vector>

class ConsoleLogger
{
public:
    static ConsoleLogger& GetConsoleLogger();

    ~ConsoleLogger();

    void Initialize();
    void Shutdown();
    void FlushQueue();

private:
    void        WorkerThread();
    void        ProcessBatch(std::vector<std::string>& entries);
    void        StopWorker();
    std::filesystem::path GetDailyLogPath() const;
    void        ApplyFileCountRotation(const std::filesystem::path& dir);
    void        ApplyTimeIntervalRotation(const std::filesystem::path& dir);
    void        WriteEntries(std::vector<std::string>& entries, const std::filesystem::path& targetFile);

    Channel<std::string>    m_entries;
    Channel<std::monostate> m_done; // never sent to, closing it stops the worker
    std::thread             m_thread;

    uint64_t    m_listenerId = UINT64_MAX;
    bool        m_enabled = false;
    bool        m_managedEnabled = false;
    bool        m_rotationEnabled = false;
    std::string m_rotationMode;
    int         m_writeIntervalMs = 2000;
    int         m_maxFiles = 60;
    int         m_deleteOlderThanHours = 168;

    std::filesystem::path m_logDir;
    std::filesystem::path m_managedLogDir;
    std::filesystem::path m_currentLogFile;
};


#endif
