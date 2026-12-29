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

#include "signatures.h"
#include "internal.h"

#include <core/interfaces/interfaces.h>
#include <context/context.h>
#include <loggingsystem/loggingsystem.h>
#include <platform/platform.h>
#include <profiler/profiler.h>

#include <algorithm>
#include <array>
#include <deque>
#include <format>
#include <stdexcept>
#include <string_view>
#include <utility>
#include <vector>

static constexpr std::array<std::pair<std::string_view, S2FuncRefKind>, 5> kRefKinds = {{
    { "string", S2FuncRef_String },
    { "convar", S2FuncRef_ConVar },
    { "concommand", S2FuncRef_ConCommand },
    { "vtable", S2FuncRef_VTable },
    { "vfunc", S2FuncRef_VFunc },
}};

// Owns the arrays the structs point to. The JSON the strings come from has to outlive it.
class FuncSearchReader
{
public:
    const std::vector<S2FuncSearch>& Read(const nlohmann::json& value)
    {
        std::vector<S2FuncSearch> searches;
        ForEachItem(value, [&](const nlohmann::json& item) {
            S2FuncSearch search{};
            SetArray(search.refs, search.ref_count, ReadRefs(item, { "argument", "call" }));

            if (auto argument = item.find("argument"); argument != item.end()) {
                SetArray(search.arguments, search.argument_count, ReadRefs(*argument, { "base" }));
                if (!search.argument_count) throw std::invalid_argument("'argument' has nothing to search for");
                if (auto base = argument->find("base"); base != argument->end()) SetArray(search.callers, search.caller_count, Read(*base));
            }

            if (auto call = item.find("call"); call != item.end()) {
                for (const auto& [key, value] : call->items()) {
                    if (key == "base") SetArray(search.call_bases, search.call_base_count, Read(value));
                    else if (key == "after") SetArray(search.after, search.after_count, ReadRefs(value, {}));
                    else throw std::invalid_argument(std::format("unknown field 'call.{}'", key));
                }
                if (!search.call_base_count) throw std::invalid_argument("'call' has no 'base'");
            }

            if (!search.ref_count && !search.argument_count && !search.call_base_count) throw std::invalid_argument("search has no conditions");
            searches.push_back(search);
        });
        return m_searches.emplace_back(std::move(searches));
    }

private:
    static void ForEachItem(const nlohmann::json& value, auto callback)
    {
        if (!value.is_array()) return callback(value);
        for (const auto& item : value) callback(item);
    }

    static void SetArray(auto*& data, size_t& count, const auto& array)
    {
        data = array.data();
        count = array.size();
    }

    const std::vector<S2FuncRef>& ReadRefs(const nlohmann::json& object, std::initializer_list<std::string_view> otherKeys)
    {
        if (!object.is_object()) throw std::invalid_argument("expected an object");

        std::vector<S2FuncRef> refs;
        for (const auto& [key, value] : object.items()) {
            if (std::ranges::find(otherKeys, std::string_view(key)) != otherKeys.end()) continue;

            auto kind = std::ranges::find(kRefKinds, std::string_view(key), &std::pair<std::string_view, S2FuncRefKind>::first);
            if (kind == kRefKinds.end()) throw std::invalid_argument(std::format("unknown field '{}'", key));
            ForEachItem(value, [&](const nlohmann::json& item) { refs.push_back({ kind->second, item.get_ref<const std::string&>().c_str() }); });
        }
        return m_refs.emplace_back(std::move(refs));
    }

    std::deque<std::vector<S2FuncRef>> m_refs;
    std::deque<std::vector<S2FuncSearch>> m_searches;
};

static void* SearchFunction(const std::string& key, const std::string& library, const nlohmann::json& value)
{
    PROFILE_FUNCTION();

    try {
        FuncSearchReader reader;
        const auto& searches = reader.Read(value);

        void* address = nullptr;
        if (Context::GetContext().GetS2BinLib()->FindFuncBySearch(library.c_str(), searches.data(), searches.size(), &address) == -5)
            LoggingSystem::GetLoggingSystem().Error("GameData", std::format("The search of signature '{}' matches several functions.\n", key));
        return address;
    }
    catch (const std::exception& e) {
        LoggingSystem::GetLoggingSystem().Error("GameData", std::format("Failed to parse the search of signature '{}'.\nError: {}.\n", key, e.what()));
        return nullptr;
    }
}

void GameDataSignatures::Load(const std::string& game)
{
    PROFILE_FUNCTION();

    ForEachGameDataEntry(game, "signatures.jsonc", [this](const std::string& key, const nlohmann::json& value) {
        auto lib = ReadGameDataField<std::string>(value, "signature", key, "lib");
        auto search = value.find("search");
        bool hasSearch = search != value.end();

        std::optional<std::string> win, lin;
        if (!hasSearch || value.contains("windows")) win = ReadGameDataField<std::string>(value, "signature", key, "windows");
        if (!hasSearch || value.contains("linux")) lin = ReadGameDataField<std::string>(value, "signature", key, "linux");
        if (!lib || (!hasSearch && (!win || !lin))) return;

        const std::string signature = WIN_LINUX(win, lin).value_or("");

        void* address = nullptr;
        if (signature.starts_with('@') && !signature.contains(' ')) Context::GetContext().GetS2BinLib()->FindSymbol(lib->c_str(), signature.c_str() + 1, &address);
        else if (!signature.empty()) address = FindSignature(*lib, signature);

        if (!address && hasSearch) {
            address = SearchFunction(key, *lib, *search);
            if (address && !signature.empty()) LoggingSystem::GetLoggingSystem().Warning("GameData", std::format("The pattern of signature '{}' is outdated, it was found by its search.\n", key));
        }

        if (!address) {
            LoggingSystem::GetLoggingSystem().Error("GameData", std::format("Couldn't find signature '{}'. (lib='{}')\n", key, *lib));
            return;
        }

        m_mSignatures.emplace(key, address);
    });

    LoggingSystem::GetLoggingSystem().Info("GameData", std::format("Loaded {} signatures.\n", m_mSignatures.size()));
}

void* GameDataSignatures::Fetch(const std::string& name)
{
    PROFILE_FUNCTION();

    auto it = m_mSignatures.find(name);
    return it != m_mSignatures.end() ? it->second : nullptr;
}
