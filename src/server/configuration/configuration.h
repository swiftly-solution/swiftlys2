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

#ifndef src_server_configuration_h
#define src_server_configuration_h

#include <atomic>
#include <map>
#include <shared_mutex>
#include <string>
#include <variant>
#include <vector>

struct ValueStruct;

using ValueType = std::variant<int, float, double, bool, std::string, std::vector<ValueStruct>, std::map<ValueStruct, ValueStruct>>;

struct ValueStruct
{
    ValueType value;

    bool operator<(const ValueStruct& other) const
    {
        return value.index() < other.value.index() || (value.index() == other.value.index() && value < other.value);
    }

    bool operator==(const ValueStruct& other) const
    {
        return value == other.value;
    }
};

class Configuration
{
public:
    void InitializeExamples();

    bool Load();
    bool IsLoaded()
    {
        return m_bLoaded;
    }

    std::map<std::string, ValueType>& GetConfiguration()
    {
        return m_mConfiguration;
    }

    ValueType& GetValue(const std::string& key);
    void SetValue(const std::string& key, ValueType value);
    bool HasKey(const std::string& key);

    template <class T> [[nodiscard]] T GetValueOr(const std::string& key, T defaultValue)
    {
        std::shared_lock lock(m_mutex);
        if (const auto it = m_mConfiguration.find(key); it != m_mConfiguration.end())
        {
            if (const T* value = std::get_if<T>(&it->second); value != nullptr)
                return *value;
        }

        return defaultValue;
    }

private:
    std::shared_mutex m_mutex;
    std::map<std::string, ValueType> m_mConfiguration;
    std::atomic<bool> m_bLoaded = false;
};

#endif
