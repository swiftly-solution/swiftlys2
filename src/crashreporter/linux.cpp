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

#ifndef _WIN32

#include "internal.h"
#include "tracer.h"
#ifdef PAGE_SIZE
#undef PAGE_SIZE
#endif

#include <loggingsystem/loggingsystem.h>
#include <filesystem/filesystem.h>
#include <profiler/profiler.h>

#include <csignal>
#include <cstring>
#include <format>
#include <iterator>
#include <limits>

#include <common/path_helper.h>
#include <common/scoped_ptr.h>
#include <google_breakpad/processor/basic_source_line_resolver.h>
#include <google_breakpad/processor/call_stack.h>
#include <google_breakpad/processor/minidump_processor.h>
#include <google_breakpad/processor/process_state.h>
#include <google_breakpad/processor/stack_frame.h>
#include <processor/pathname_stripper.h>
#include <processor/simple_symbol_supplier.h>
#include <processor/stackwalk_common.h>


extern std::filesystem::path g_dumpPath;
extern std::filesystem::path g_relativeDumpPath;
extern bool g_dumpWritten;
bool linuxDumpCallback(const google_breakpad::MinidumpDescriptor& descriptor, void* context, bool succeeded);

void (*SignalHandler)(int, siginfo_t*, void*);
const int kExceptionSignals[] = {SIGSEGV, SIGABRT, SIGFPE, SIGILL, SIGBUS};
const int kNumHandledSignals = std::size(kExceptionSignals);

static void CrashSignalHandler(int sig, siginfo_t* info, void* uctx)
{
    PROFILE_FUNCTION();

    if (exceptionHandler)
        exceptionHandler->HandleSignal(sig, info, uctx);
    _exit(1);
}

void InitCrashReporterLinux()
{
    PROFILE_FUNCTION();

    google_breakpad::MinidumpDescriptor descriptor(Filesystem::ToUtf8(g_dumpPath));

    exceptionHandler = new google_breakpad::ExceptionHandler(descriptor, NULL, linuxDumpCallback, NULL, true, -1);

    struct sigaction sa;
    memset(&sa, 0, sizeof(sa));
    sa.sa_sigaction = CrashSignalHandler;
    sa.sa_flags = SA_SIGINFO | SA_ONSTACK;
    sigemptyset(&sa.sa_mask);

    for (int i = 0; i < kNumHandledSignals; ++i)
    {
        sigaction(kExceptionSignals[i], &sa, nullptr);
    }
}

void CrashReporterOnTickLinux()
{
    PROFILE_FUNCTION();

    static uint32_t s_TickCounter = 0;
    if ((s_TickCounter++ & 63u) != 0) [[likely]]
        return;

    bool signalChanged = false;
    struct sigaction oact;

    for (int i = 0; i < kNumHandledSignals; ++i)
    {
        sigaction(kExceptionSignals[i], NULL, &oact);

        if (oact.sa_sigaction != CrashSignalHandler)
        {
            signalChanged = true;
            break;
        }
    }

    if (!signalChanged)
        return;

    struct sigaction act;
    memset(&act, 0, sizeof(act));
    sigemptyset(&act.sa_mask);

    for (int i = 0; i < kNumHandledSignals; ++i)
        sigaddset(&act.sa_mask, kExceptionSignals[i]);

    act.sa_sigaction = CrashSignalHandler;
    act.sa_flags = SA_ONSTACK | SA_SIGINFO;

    for (int i = 0; i < kNumHandledSignals; ++i)
        sigaction(kExceptionSignals[i], &act, NULL);
}

bool linuxDumpCallback(const google_breakpad::MinidumpDescriptor& descriptor, void* context, bool succeeded)
{
    PROFILE_FUNCTION();

    std::string mdmpPath = descriptor.path();

    std::map<uint32_t, std::vector<Event>> managedSnapshot;
    if (Profiler::GetTracer())
        managedSnapshot = Profiler::GetTracer()->TakeCrashSnapshot();

    if (!succeeded)
    {
        LoggingSystem::GetLoggingSystem().Error("Crash Reporter", std::format("Failed to write minidump to '{}'\n", mdmpPath));
        CrashReporter::GetCrashReporter().RunCrashFlushCallback();
        _exit(1);
        return succeeded;
    }

    g_dumpWritten = true;
    LoggingSystem::GetLoggingSystem().Info("Crash Reporter", std::format("Minidump written to '{}'\n", mdmpPath));

    google_breakpad::SimpleSymbolSupplier symbolSupplier("");
    google_breakpad::BasicSourceLineResolver resolver;
    google_breakpad::MinidumpProcessor minidump_processor(&symbolSupplier, &resolver);

    google_breakpad::MinidumpThreadList::set_max_threads(std::numeric_limits<uint32_t>::max());
    google_breakpad::MinidumpMemoryList::set_max_regions(std::numeric_limits<uint32_t>::max());

    google_breakpad::Minidump mdmp(mdmpPath);
    if (!mdmp.Read())
    {
        LoggingSystem::GetLoggingSystem().Error("Crash Reporter", std::format("Failed to read minidump from '{}'\n", mdmpPath));
        CrashReporter::GetCrashReporter().RunCrashFlushCallback();
        _exit(1);
        return succeeded;
    }
    else
    {
        google_breakpad::ProcessState processState;
        if (minidump_processor.Process(&mdmp, &processState) != google_breakpad::PROCESS_OK)
        {
            LoggingSystem::GetLoggingSystem().Error("Crash Reporter", "MinidumpProcessor::Process failed\n");
        }
        else
        {
            auto crashInfoJson = FormatProcessState(processState, &resolver, managedSnapshot);
            Filesystem::GetFilesystem().Write(g_relativeDumpPath / "crashinfo.json", crashInfoJson, false);
        }
    }

    CrashReporter::GetCrashReporter().RunCrashFlushCallback();
    _exit(1);
    return succeeded;
}

void ParseAndWriteCrashInfo(const std::filesystem::path& mdmpAbsPath, const std::filesystem::path& crashInfoRelPath)
{
    PROFILE_FUNCTION();

    const std::string mdmpPath = Filesystem::ToUtf8(mdmpAbsPath);

    google_breakpad::SimpleSymbolSupplier symbolSupplier("");
    google_breakpad::BasicSourceLineResolver resolver;
    google_breakpad::MinidumpProcessor minidump_processor(&symbolSupplier, &resolver);

    google_breakpad::MinidumpThreadList::set_max_threads(std::numeric_limits<uint32_t>::max());
    google_breakpad::MinidumpMemoryList::set_max_regions(std::numeric_limits<uint32_t>::max());

    google_breakpad::Minidump mdmp(mdmpPath);
    if (!mdmp.Read())
    {
        LoggingSystem::GetLoggingSystem().Error("Crash Reporter", std::format("Failed to read minidump from '{}'\n", mdmpPath));
        return;
    }

    google_breakpad::ProcessState processState;
    if (minidump_processor.Process(&mdmp, &processState) != google_breakpad::PROCESS_OK)
    {
        LoggingSystem::GetLoggingSystem().Error("Crash Reporter", std::format("MinidumpProcessor::Process failed for '{}'\n", mdmpPath));
        return;
    }

    std::map<uint32_t, std::vector<Event>> empty{};
    auto crashInfoJson = FormatProcessState(processState, &resolver, empty);
    Filesystem::GetFilesystem().Write(crashInfoRelPath, crashInfoJson, false);
}

#endif
