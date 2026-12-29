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

#include "loggingsystem.h"

#include <profiler/profiler.h>
#include <public/tier0/messages.h>
#include <tools/string.h>
#include <tools/terminal.h>

#include <cstdlib>
#include <format>
#include <string_view>
#include <utility>

static constexpr const char* PREFIX = "[Swiftly]";

static constexpr std::string_view LogTypeName(LogType type)
{
    switch (type) {
        case LogType::TRACE: return "TRACE";
        case LogType::DEBUG: return "DEBUG";
        case LogType::INFO: return "INFO";
        case LogType::WARNING: return "WARNING";
        case LogType::ERR: return "ERROR";
        case LogType::CRITICAL: return "CRITICAL";
        case LogType::NONE: return "NONE";
    }
    return "UNKNOWN";
}

static LogType s_minLevel = LogType::INFO;

LoggingSystem& LoggingSystem::GetLoggingSystem()
{
    static LoggingSystem loggingSystem;
    return loggingSystem;
}

void LoggingSystem::SetMinLevel(std::string_view name)
{
    PROFILE_FUNCTION();

    std::string level(name);
    Strings::ToUpper(level);

    s_minLevel = LogType::INFO;
    for (int i = 0; i <= std::to_underlying(LogType::NONE); ++i) {
        auto type = static_cast<LogType>(i);
        if (level == LogTypeName(type)) {
            s_minLevel = type;
            return;
        }
    }
}

bool LoggingSystem::ShouldLog(LogType type)
{
    PROFILE_FUNCTION();

    return type != LogType::NONE && type >= s_minLevel;
}

void LoggingSystem::Log(LogType type, const std::string& message)
{
    PROFILE_FUNCTION();

    if (!ShouldLog(type)) return;

    const auto name = LogTypeName(type);
    auto output = std::format("{} [{}{}[/]] {}", PREFIX, Terminal::GetTerminalStringColor(name), name, message);
    Terminal::ProcessColors(output);
    Msg("%s", output.c_str());
}

void LoggingSystem::Log(LogType type, const std::string& category, const std::string& message)
{
    PROFILE_FUNCTION();

    if (!ShouldLog(type)) return;

    Log(type, std::format("[{}{}[/]] {}", Terminal::GetTerminalStringColor(category), category, message));
}
