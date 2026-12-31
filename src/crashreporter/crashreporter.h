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

#ifndef _src_crashreporter_crashreporter_h
#define _src_crashreporter_crashreporter_h

#include <string>

class CrashReporter
{
public:
    static CrashReporter& GetCrashReporter();

    void Init();
    void Shutdown();

    void ReportPreventionIncident(std::string category, std::string reason);
    void OnTick();

    // Run from inside the crash handler, so logs reach disk before the process dies
    void SetCrashFlushCallback(void (*callback)()) { m_pFlushCallback = callback; }
    void RunCrashFlushCallback() const
    {
        if (m_pFlushCallback)
            m_pFlushCallback();
    }

private:
    void (*m_pFlushCallback)() = nullptr;
};

#endif
