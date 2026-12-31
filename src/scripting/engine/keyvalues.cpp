/************************************************************************************************
 * SwiftlyS2 is a scripting framework for Source2-based games.
 * Copyright (C) 2023-2026 Swiftly Solution SRL via Sava Andrei-Sebastian and it's contributors
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <https://www.gnu.org/licenses/>.
 ************************************************************************************************/

#include <core/interfaces/interfaces.h>
#include <profiler/profiler.h>
#include <public/tier0/keyvalues.h>
#include <public/tier0/keyvaluessystem.h>
#include <scripting/scripting.h>

uint32_t Bridge_KeyValuesSystem_GetSymbolForString(const char* str)
{
    PROFILE_FUNCTION();

    return KeyValuesSystem()->GetSymbolForString(str, true).Get();
}

char* Bridge_KeyValuesSystem_GetStringForSymbol(int* size, int32_t symbol)
{
    PROFILE_FUNCTION();

    std::string str = KeyValuesSystem()->GetStringForSymbol(HKeySymbol(symbol));
    return Bridge_CopyString(str, size);
}

uint32_t Bridge_KeyValuesSystem_GetSymbol(IKeyValuesSystem* system, const char* name)
{
    PROFILE_FUNCTION();

    return (system ? system : KeyValuesSystem())->GetSymbolForString(name, true).Get();
}

const char* Bridge_KeyValuesSystem_GetSymbolName(IKeyValuesSystem* system, uint32_t symbol)
{
    PROFILE_FUNCTION();

    return (system ? system : KeyValuesSystem())->GetStringForSymbol(HKeySymbol(symbol));
}

void Bridge_KeyValuesSystem_Clear(KeyValues* key)
{
    PROFILE_FUNCTION();

    if (key)
        key->Clear();
}

KeyValues* Bridge_KeyValuesSystem_CreateKey(IKeyValuesSystem* system, uint32_t symbol)
{
    PROFILE_FUNCTION();

    const char* name = (system ? system : KeyValuesSystem())->GetStringForSymbol(HKeySymbol(symbol));
    return name ? new KeyValues(name, system) : nullptr;
}

void Bridge_KeyValuesSystem_SetString(KeyValues* key, const char* value)
{
    PROFILE_FUNCTION();

    if (key)
        key->SetString(nullptr, value);
}

DEFINE_NATIVE("KeyValuesSystem.GetSymbolForString", Bridge_KeyValuesSystem_GetSymbolForString);
DEFINE_NATIVE("KeyValuesSystem.GetStringForSymbol", Bridge_KeyValuesSystem_GetStringForSymbol);
DEFINE_NATIVE("KeyValuesSystem.GetSymbol", Bridge_KeyValuesSystem_GetSymbol);
DEFINE_NATIVE("KeyValuesSystem.GetSymbolName", Bridge_KeyValuesSystem_GetSymbolName);
DEFINE_NATIVE("KeyValuesSystem.Clear", Bridge_KeyValuesSystem_Clear);
DEFINE_NATIVE("KeyValuesSystem.CreateKey", Bridge_KeyValuesSystem_CreateKey);
DEFINE_NATIVE("KeyValuesSystem.SetString", Bridge_KeyValuesSystem_SetString);
