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

#include "internal.h"
#ifdef PAGE_SIZE
#undef PAGE_SIZE
#endif

#include <context/context.h>
#include <loggingsystem/loggingsystem.h>
#include <filesystem/filesystem.h>
#include <platform/platform.h>
#include <profiler/profiler.h>
#include <tools/random.h>


#include <format>

std::filesystem::path g_dumpPath;
std::filesystem::path g_relativeDumpPath;
bool g_dumpWritten = false;
google_breakpad::ExceptionHandler* exceptionHandler = nullptr;

CrashReporter& CrashReporter::GetCrashReporter()
{
    static CrashReporter crashReporter;
    return crashReporter;
}

void CrashReporter::Init()
{
    PROFILE_FUNCTION();

    auto& filesystem = Filesystem::GetFilesystem();
    const auto dumps = Context::GetContext().GetCorePath() / "dumps";

    if (!filesystem.ExistsPath(dumps))
    {
        if (!filesystem.CreateDir(dumps))
        {
            LoggingSystem::GetLoggingSystem().Error("Crash Listener", "Couldn't create dumps folder.\n");
            return;
        }
    }

    if (!filesystem.ExistsPath(dumps / "crashreport"))
    {
        if (!filesystem.CreateDir(dumps / "crashreport"))
        {
            LoggingSystem::GetLoggingSystem().Error("Crash Listener", "Couldn't create dumps crashreport folder.\n");
            return;
        }
    }

    if (!filesystem.ExistsPath(dumps / "prevention"))
    {
        if (!filesystem.CreateDir(dumps / "prevention"))
        {
            LoggingSystem::GetLoggingSystem().Error("Crash Listener", "Couldn't create dumps prevention folder.\n");
            return;
        }
    }

    for (const auto& dir : filesystem.FetchDirectories(dumps / "crashreport"))
    {
        if (filesystem.FetchFileNames(dir).empty() && filesystem.FetchDirectories(dir).empty())
            filesystem.Delete(dir);
    }

    for (const auto& dir : filesystem.FetchDirectories(dumps / "crashreport"))
    {
        auto fileNames = filesystem.FetchFileNames(dir);

        bool hasCrashInfo = false;
        std::filesystem::path dmpRelPath;

        for (const auto& f : fileNames)
        {
            if (f.filename() == "crashinfo.json")
            {
                hasCrashInfo = true;
                break;
            }
        }

        if (hasCrashInfo)
            continue;

        for (const auto& f : fileNames)
        {
            if (f.extension() == ".dmp")
            {
                dmpRelPath = f;
                break;
            }
        }

        if (dmpRelPath.empty())
            continue;

        LoggingSystem::GetLoggingSystem().Info("Crash Reporter", std::format("Recovering crashinfo.json for: {}\n", Filesystem::ToUtf8(dir)));
        ParseAndWriteCrashInfo(filesystem.GetAbsolutePath(dmpRelPath), dir / "crashinfo.json");
    }

    std::string dumpId;
    Random::CreateUUID(dumpId);
    g_relativeDumpPath = dumps / "crashreport" / dumpId;
    g_dumpPath = filesystem.GetAbsolutePath(g_relativeDumpPath);

    if (!filesystem.CreateDir(g_relativeDumpPath))
    {
        LoggingSystem::GetLoggingSystem().Error("Crash Listener", "Couldn't create dump directory.\n");
        return;
    }

#ifdef _WIN32
    InitCrashReporterWindows();
#else
    InitCrashReporterLinux();
#endif
}

void CrashReporter::Shutdown()
{
    PROFILE_FUNCTION();

#ifdef _WIN32
    ShutdownCrashReporterWindows();
#endif

    delete exceptionHandler;

    if (!g_dumpWritten && !g_relativeDumpPath.empty())
        Filesystem::GetFilesystem().Delete(g_relativeDumpPath);
}

void CrashReporter::ReportPreventionIncident(std::string category, std::string reason)
{
    PROFILE_FUNCTION();

    LoggingSystem::GetLoggingSystem().Warning("Crash Prevention", "A crash has been prevented by Swiftly Core and the details will be listed below:\n");
    LoggingSystem::GetLoggingSystem().Warning("Crash Prevention", std::format("Category: {}\n", category));
    LoggingSystem::GetLoggingSystem().Warning("Crash Prevention", std::format("Message: {}\n", reason));

    std::string incidentId;
    Random::CreateUUID(incidentId);
    const auto file_path = Context::GetContext().GetCorePath() / "dumps" / "prevention" / std::format("incident.{}.log", incidentId);
    if (Filesystem::GetFilesystem().ExistsPath(file_path))
    {
        Filesystem::GetFilesystem().Delete(file_path);
    }

    Filesystem::GetFilesystem().Append(file_path, std::format("================================\nCategory: {}\nDetails: {}", category, reason), false);
    LoggingSystem::GetLoggingSystem().Warning("Crash Prevention", std::format("A log file has been created at: {}\n", Filesystem::ToUtf8(file_path)));
}

#ifndef _WIN32
void CrashReporterOnTickLinux();
#endif

void CrashReporter::OnTick()
{
    PROFILE_FUNCTION();

#ifndef _WIN32
    CrashReporterOnTickLinux();
#endif
}
