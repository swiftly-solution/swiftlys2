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

#include "profiler.h"
#include <core/interfaces/interfaces.h>

ProfilerScope::ProfilerScope(const char* name, std::source_location location) : m_name(name ? name : location.function_name())
{
    Resume();
}

void ProfilerScope::Resume()
{
    if (m_active || !g_pTracer)
        return;

    m_active = true;
    g_pTracer->CustomBegin(m_name, "SwiftlyS2-Core");
}

void ProfilerScope::Pause()
{
    if (!m_active)
        return;

    g_pTracer->CustomEnd(m_name);
    m_active = false;
}

ProfilerScope::~ProfilerScope()
{
    Pause();
}
