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

#ifndef src_memory_gamedata_manager_h
#define src_memory_gamedata_manager_h

#include "offsets.h"
#include "patches.h"
#include "signatures.h"

#include <string>

class GameDataManager
{
public:
    static GameDataManager& GetGameDataManager();

    [[nodiscard]] GameDataSignatures& GetSignatures() noexcept { return m_signatures; }
    [[nodiscard]] GameDataOffsets& GetOffsets() noexcept { return m_offsets; }
    [[nodiscard]] GameDataPatches& GetPatches() noexcept { return m_patches; }

private:
    GameDataSignatures m_signatures;
    GameDataOffsets m_offsets;
    GameDataPatches m_patches;
};

void* FindSignature(const std::string& library, const std::string& pattern);

#endif
