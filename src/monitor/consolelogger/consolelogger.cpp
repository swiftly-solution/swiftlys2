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

#include "consolelogger.h"

#include <core/entrypoint.h>
#include <core/interfaces/interfaces.h>
#include <engine/consoleoutput/consoleoutput.h>
#include <filesystem/filesystem.h>
#include <server/configuration/configuration.h>
#include <platform/platform.h>
#include <profiler/profiler.h>
#include <tools/terminal.h>


#include <format>

#include <algorithm>
#include <chrono>
#include <cstdio>
#include <ctime>
#include <filesystem>
#include <vector>

ConsoleLogger g_ConsoleLogger;

namespace fs = std::filesystem;

static std::string GetTimestampString()
{
    PROFILE_FUNCTION();

    std::time_t now = std::time(nullptr);
    char buf[32];
#ifdef _WIN32
    struct tm tm_info;
    localtime_s(&tm_info, &now);
    std::strftime(buf, sizeof(buf), "%Y-%m-%d %H:%M:%S", &tm_info);
#else
    struct tm tm_info;
    localtime_r(&now, &tm_info);
    std::strftime(buf, sizeof(buf), "%Y-%m-%d %H:%M:%S", &tm_info);
#endif
    return buf;
}

static std::string GetDateString()
{
    PROFILE_FUNCTION();

    std::time_t now = std::time(nullptr);
    char buf[32];
#ifdef _WIN32
    struct tm tm_info;
    localtime_s(&tm_info, &now);
    std::strftime(buf, sizeof(buf), "%Y-%m-%d_%H-%M-%S", &tm_info);
#else
    struct tm tm_info;
    localtime_r(&now, &tm_info);
    std::strftime(buf, sizeof(buf), "%Y-%m-%d_%H-%M-%S", &tm_info);
#endif
    return buf;
}

void ConsoleLogger::Initialize()
{
    PROFILE_FUNCTION();

    if (bool* b = std::get_if<bool>(&g_Configuration.GetValue("core.ConsoleLogger.Enable")))
        m_enabled = *b;

    if (!m_enabled)
        return;

    if (int* i = std::get_if<int>(&g_Configuration.GetValue("core.ConsoleLogger.WriteIntervalMs")))
        m_writeIntervalMs = (*i > 0) ? *i : 2000;

    if (bool* b = std::get_if<bool>(&g_Configuration.GetValue("core.ConsoleLogger.ManagedEnable")))
        m_managedEnabled = *b;

    if (bool* b = std::get_if<bool>(&g_Configuration.GetValue("core.ConsoleLogger.Rotation.Enable")))
        m_rotationEnabled = *b;

    if (std::string* s = std::get_if<std::string>(&g_Configuration.GetValue("core.ConsoleLogger.Rotation.Mode")))
        m_rotationMode = *s;

    if (int* i = std::get_if<int>(&g_Configuration.GetValue("core.ConsoleLogger.Rotation.MaximumFiles")))
        m_maxFiles = *i;

    if (int* i = std::get_if<int>(&g_Configuration.GetValue("core.ConsoleLogger.Rotation.DeleteOlderThanHours")))
        m_deleteOlderThanHours = *i;

    const auto logsBase = Filesystem::GetFilesystem().GetAbsolutePath(g_SwiftlyCore.GetCorePath() / "logs");
    m_logDir = logsBase / "console";

    std::error_code mkdirEc;
    std::filesystem::create_directories(m_logDir, mkdirEc);

    if (m_managedEnabled)
    {
        m_managedLogDir = logsBase / "managed";
        std::filesystem::create_directories(m_managedLogDir, mkdirEc);
    }

    m_currentLogFile = GetDailyLogPath();
    if (m_rotationEnabled)
    {
        if (m_rotationMode == "file_count")
        {
            ApplyFileCountRotation(m_logDir);
            if (m_managedEnabled)
                ApplyFileCountRotation(m_managedLogDir);
        }
        else if (m_rotationMode == "time_interval")
        {
            ApplyTimeIntervalRotation(m_logDir);
            if (m_managedEnabled)
                ApplyTimeIntervalRotation(m_managedLogDir);
        }
    }

    StopWorker();
    m_running = true;
    m_thread = std::thread(&ConsoleLogger::WorkerThread, this);

    m_listenerId = g_ConsoleOutput.AddConsoleListener(
        [this](const std::string& message)
        {
            std::lock_guard<std::mutex> lock(m_mutex);
            m_queue.push(std::format("[{}] {}", GetTimestampString(), message));
        });
}

void ConsoleLogger::Shutdown()
{
    PROFILE_FUNCTION();

    if (!m_enabled)
        return;

    if (m_listenerId != UINT64_MAX)
    {
        g_ConsoleOutput.RemoveConsoleListener(m_listenerId);
        m_listenerId = UINT64_MAX;
    }

    StopWorker();
    FlushQueue();
}

ConsoleLogger::~ConsoleLogger()
{
    PROFILE_FUNCTION();

    StopWorker();
}

void ConsoleLogger::StopWorker()
{
    PROFILE_FUNCTION();

    {
        std::lock_guard<std::mutex> lock(m_mutex);
        m_running = false;
    }
    m_cv.notify_all();
    if (m_thread.joinable())
        m_thread.join();
}

void ConsoleLogger::FlushQueue()
{
    PROFILE_FUNCTION();

    if (!m_enabled)
        return;

    auto targetFile = m_currentLogFile;
    if (targetFile.empty())
        targetFile = GetDailyLogPath();

    if (targetFile.empty())
        return;

    std::queue<std::string> local;
    {
        std::lock_guard<std::mutex> lock(m_mutex);
        std::swap(local, m_queue);
    }

    if (local.empty())
        return;

    WriteEntries(local, targetFile);
}

void ConsoleLogger::WorkerThread()
{
    PROFILE_FUNCTION();

    std::unique_lock<std::mutex> lock(m_mutex);
    while (m_running)
    {
        m_cv.wait_for(lock, std::chrono::milliseconds(m_writeIntervalMs), [this] { return !m_running.load(); });

        std::queue<std::string> local;
        std::swap(local, m_queue);
        lock.unlock();

        ProcessBatch(local);

        lock.lock();
    }
}

void ConsoleLogger::ProcessBatch(std::queue<std::string>& entries)
{
    PROFILE_FUNCTION();

    if (entries.empty())
        return;

    const auto dayPath = GetDailyLogPath();
    if (dayPath.filename().string().compare(0, 10, m_currentLogFile.filename().string(), 0, 10) != 0)
        m_currentLogFile = dayPath;

    if (m_currentLogFile.empty())
        return;

    WriteEntries(entries, m_currentLogFile);

    if (m_rotationEnabled)
    {
        if (m_rotationMode == "file_count")
        {
            ApplyFileCountRotation(m_logDir);
            if (m_managedEnabled)
                ApplyFileCountRotation(m_managedLogDir);
        }
        else if (m_rotationMode == "time_interval")
        {
            ApplyTimeIntervalRotation(m_logDir);
            if (m_managedEnabled)
                ApplyTimeIntervalRotation(m_managedLogDir);
        }
    }
}

void ConsoleLogger::WriteEntries(std::queue<std::string>& entries, const std::filesystem::path& targetFile)
{
    PROFILE_FUNCTION();

    if (targetFile.empty() || entries.empty())
        return;

    FILE* f = WIN_LINUX(_wfopen(targetFile.c_str(), L"a"), std::fopen(targetFile.c_str(), "a"));
    if (!f)
        return;

    while (!entries.empty())
    {
        std::string entry = std::move(entries.front());
        Terminal::ClearColors(entry);
        Terminal::StripANSIEscapes(entry);
        entry.erase(std::remove(entry.begin(), entry.end(), '\r'), entry.end());
        std::fwrite(entry.c_str(), 1, entry.size(), f);
        if (entry.empty() || entry.back() != '\n')
            std::fputc('\n', f);
        entries.pop();
    }

    std::fflush(f);
    std::fclose(f);
}

std::filesystem::path ConsoleLogger::GetDailyLogPath() const
{
    PROFILE_FUNCTION();

    if (m_logDir.empty())
        return {};
    return m_logDir / (GetDateString() + ".log");
}

void ConsoleLogger::ApplyFileCountRotation(const std::filesystem::path& dir)
{
    PROFILE_FUNCTION();

    if (dir.empty() || m_maxFiles <= 0)
        return;

    std::error_code ec;
    std::vector<std::pair<fs::file_time_type, fs::path>> files;

    for (const auto& entry : fs::directory_iterator(dir, ec))
    {
        if (ec)
            break;
        if (!entry.is_regular_file(ec) || ec)
            continue;
        if (entry.path().extension() != ".log")
            continue;
        auto mtime = entry.last_write_time(ec);
        if (!ec)
            files.emplace_back(mtime, entry.path());
    }

    int excess = static_cast<int>(files.size()) - m_maxFiles;
    if (excess <= 0)
        return;

    std::sort(files.begin(), files.end());
    for (int i = 0; i < excess; ++i)
        fs::remove(files[i].second, ec);
}

void ConsoleLogger::ApplyTimeIntervalRotation(const std::filesystem::path& dir)
{
    PROFILE_FUNCTION();

    if (dir.empty() || m_deleteOlderThanHours <= 0)
        return;

    std::error_code ec;
    auto now = fs::file_time_type::clock::now();
    auto maxAge = std::chrono::hours(m_deleteOlderThanHours);

    for (const auto& entry : fs::directory_iterator(dir, ec))
    {
        if (ec)
            break;
        if (!entry.is_regular_file(ec) || ec)
            continue;
        if (entry.path().extension() != ".log")
            continue;
        auto mtime = entry.last_write_time(ec);
        if (!ec && (now - mtime) > maxAge)
            fs::remove(entry.path(), ec);
    }
}

void ConsoleLogger_FlushForCrash()
{
    PROFILE_FUNCTION();

    g_ConsoleLogger.FlushQueue();
}
