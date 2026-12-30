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

#include "scripting.h"
#include <core/interfaces/interfaces.h>
#include <profiler/profiler.h>

#include <cstring>

NativeFunction g_NativeFunctions[MAX_NATIVE_FUNCTIONS];
int g_NativeFunctionCount = 0;

NativeFunction* CScriptingAPI::GetNativeFunctions() {
    PROFILE_FUNCTION();

    return g_NativeFunctions;
}

int CScriptingAPI::GetNativeFunctionsCount() {
    PROFILE_FUNCTION();

    return g_NativeFunctionCount;
}

char* Bridge_CopyString(const char* value, size_t len, int* size)
{
    PROFILE_FUNCTION();

    const int outSize = static_cast<int>(len);
    *size = outSize;

    char* out = static_cast<char*>(MemoryAllocator::GetMemoryAllocator().Alloc(static_cast<uint64_t>(outSize) + 1));
    if (outSize > 0 && value != nullptr)
    {
        std::memcpy(out, value, len);
    }
    out[outSize] = '\0';
    return out;
}

char* Bridge_CopyString(const std::string& value, int* size)
{
    PROFILE_FUNCTION();

    return Bridge_CopyString(value.data(), value.size(), size);
}

char* Bridge_CopyString(const char* value, int* size)
{
    PROFILE_FUNCTION();

    if (!value || value[0] == '\0')
    {
        return Bridge_CopyString("", 0, size);
    }
    return Bridge_CopyString(value, std::strlen(value), size);
}
