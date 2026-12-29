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

#ifndef src_memory_gamedata_internal_h
#define src_memory_gamedata_internal_h

#include "manager.h"

#include <core/interfaces/interfaces.h>
#include <loggingsystem/loggingsystem.h>

#include <nlohmann/json.hpp>

#include <format>
#include <functional>
#include <optional>
#include <string>
#include <type_traits>

void ForEachGameDataEntry(const std::string& game, const std::string& suffix, const std::function<void(const std::string&, const nlohmann::json&)>& callback);

template <typename T>
[[nodiscard]] std::optional<T> ReadGameDataField(const nlohmann::json& entry, const char* kind, const std::string& key, const char* field)
{
    auto it = entry.find(field);
    bool valid = it != entry.end();
    if constexpr (std::is_same_v<T, std::string>)
        valid = valid && it->is_string();
    else
        valid = valid && it->is_number_integer();

    if (!valid) {
        LoggingSystem::GetLoggingSystem().Error("GameData", std::format("Failed to parse {} '{}'.\nError: Field '{}.{}' is missing or has the wrong type.\n", kind, key, key, field));
        return std::nullopt;
    }
    return it->template get<T>();
}

#endif
