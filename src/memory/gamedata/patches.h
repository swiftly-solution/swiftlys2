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

#ifndef src_memory_gamedata_patches_h
#define src_memory_gamedata_patches_h

#include <cstdint>
#include <mutex>
#include <string>
#include <unordered_map>
#include <vector>

struct Patch
{
    std::string signature;
    std::vector<uint8_t> bytes;
    std::vector<uint8_t> original;
};

class GameDataPatches
{
public:
    void Load(const std::string& game);
    bool Exists(const std::string& name) { return m_mPatches.contains(name); }

    void Apply(const std::string& name);
    void Revert(const std::string& name);

private:
    std::unordered_map<std::string, Patch> m_mPatches;
    std::mutex m_mtxLock;
};

#endif
