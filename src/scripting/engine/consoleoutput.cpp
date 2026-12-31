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

#include <core/interfaces/interfaces.h>
#include <scripting/scripting.h>

#include <profiler/profiler.h>

using ConsoleListenerCallback = void (*)(const char*);

uint64_t Bridge_ConsoleOutput_AddConsoleListener(ConsoleListenerCallback callback)
{
    PROFILE_FUNCTION();

    return CConsoleOutput::GetConsoleOutput().AddConsoleListener([callback](const std::string& text) {
        callback(text.c_str());
        });
}

void Bridge_ConsoleOutput_RemoveConsoleListener(uint64_t listenerId)
{
    PROFILE_FUNCTION();

    CConsoleOutput::GetConsoleOutput().RemoveConsoleListener(listenerId);
}

bool Bridge_ConsoleOutput_IsEnabled()
{
    PROFILE_FUNCTION();

    return CConsoleOutput::GetConsoleOutput().IsEnabled();
}

void Bridge_ConsoleOutput_ToggleFilter()
{
    PROFILE_FUNCTION();

    CConsoleOutput::GetConsoleOutput().ToggleFilter();
}

void Bridge_ConsoleOutput_ReloadFilterConfiguration()
{
    PROFILE_FUNCTION();

    CConsoleOutput::GetConsoleOutput().ReloadFilterConfiguration();
}

bool Bridge_ConsoleOutput_NeedsFiltering(const char* text)
{
    PROFILE_FUNCTION();

    return CConsoleOutput::GetConsoleOutput().NeedsFiltering(const_cast<char*>(text));
}

char* Bridge_ConsoleOutput_GetCounterText(int* size)
{
    PROFILE_FUNCTION();

    std::string counterText = CConsoleOutput::GetConsoleOutput().GetCounterText();

    return Bridge_CopyString(counterText, size);
}

DEFINE_NATIVE("ConsoleOutput.AddConsoleListener", Bridge_ConsoleOutput_AddConsoleListener);
DEFINE_NATIVE("ConsoleOutput.RemoveConsoleListener", Bridge_ConsoleOutput_RemoveConsoleListener);
DEFINE_NATIVE("ConsoleOutput.IsEnabled", Bridge_ConsoleOutput_IsEnabled);
DEFINE_NATIVE("ConsoleOutput.ToggleFilter", Bridge_ConsoleOutput_ToggleFilter);
DEFINE_NATIVE("ConsoleOutput.ReloadFilterConfiguration", Bridge_ConsoleOutput_ReloadFilterConfiguration);
DEFINE_NATIVE("ConsoleOutput.NeedsFiltering", Bridge_ConsoleOutput_NeedsFiltering);
DEFINE_NATIVE("ConsoleOutput.GetCounterText", Bridge_ConsoleOutput_GetCounterText);
