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

#include "filesystem.h"

#include <shared/plat.h>
#include <core/interfaces/interfaces.h>
#include <shared/profiler.h>
#include <shared/string.h>
#include <core/entrypoint.h>

#include <filesystem>
#include <format>
#include <string>
#include <string_view>
#include <vector>

namespace
{
    std::string NormalizePathKey(std::string_view raw)
    {
        std::string key(raw);
        for (char& ch : key)
        {
            if (ch == '\\')
                ch = '/';
        }

        while (key.size() > 1 && key.ends_with('/'))
            key.pop_back();

#ifdef _WIN32
        key = str_tolower(key);
#endif
        return key;
    }

    bool IsLoaderAddonDirectory(std::string_view rawPath, const std::string& addonsPrefix)
    {
        const std::string key = NormalizePathKey(rawPath);
        if (key != addonsPrefix && !key.starts_with(addonsPrefix + "/"))
            return false;

        std::error_code ec;
        const std::filesystem::path loaderBinary =
            std::filesystem::path(rawPath) / "bin" / WIN_LINUX("win64", "linuxsteamrt64") / WIN_LINUX("server.dll", "libserver.so");
        return std::filesystem::exists(loaderBinary, ec);
    }
}

void FileSystemFix::Start()
{
    PROFILE_FUNCTION();

    const std::string gamefolder_path = std::format("{}{}{}", Plat_GetGameDirectory(), WIN_LINUX("\\", "/"), g_sGameFolder);
    const std::string swiftly_path = std::format("{}{}{}", gamefolder_path, WIN_LINUX("\\", "/"), g_SwiftlyCore.GetCorePath());
    const std::string default_swiftly_path = std::format("{}{}{}", gamefolder_path, WIN_LINUX("\\", "/"), WIN_LINUX("addons\\swiftlys2\\", "addons/swiftlys2/"));

    // Remove both the active -sw_path core directory and any loader addon directory mounted ahead of
    // gamefolder_path in gameinfo.gi (e.g. default addons/swiftlys2 or a custom loader folder when
    // multi-instance servers share one gameinfo.gi and override -sw_path).
    g_pGameFileSystem->RemoveSearchPath(swiftly_path.c_str(), "GAME");
    g_pGameFileSystem->RemoveSearchPath(default_swiftly_path.c_str(), "GAME");

    CBufferStringGrowable<MAX_PATH> searchPathBuf;
    if (g_pGameFileSystem->GetSearchPath("GAME", GET_SEARCH_PATH_NO_PACK_FILES, searchPathBuf, 32))
    {
        const std::string gameFolderKey = NormalizePathKey(gamefolder_path);
        const std::string addonsPrefix = gameFolderKey + "/addons";
        const std::vector<std::string> entries = explode(searchPathBuf.Get(), ";");

        int gameFolderIndex = -1;
        for (int i = 0; i < static_cast<int>(entries.size()); ++i)
        {
            if (NormalizePathKey(entries[i]) == gameFolderKey)
            {
                gameFolderIndex = i;
                break;
            }
        }

        for (int i = 0; i < gameFolderIndex; ++i)
        {
            if (!entries[i].empty() && IsLoaderAddonDirectory(entries[i], addonsPrefix))
                g_pGameFileSystem->RemoveSearchPath(entries[i].c_str(), "GAME");
        }
    }

    g_pGameFileSystem->RemoveSearchPaths("DEFAULT_WRITE_PATH");
    g_pGameFileSystem->AddSearchPath(gamefolder_path.c_str(), "DEFAULT_WRITE_PATH", PATH_ADD_TO_TAIL, SEARCH_PATH_PRIORITY_DEFAULT);
}