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

#include <core/interfaces/interfaces.h>
#include <context/context.h>
#include <filesystem/filesystem.h>
#include <platform/platform.h>
#include <profiler/profiler.h>
#include <tools/string.h>


#include <filesystem>

#include <string>
#include <string_view>
#include <vector>

static std::string NormalizePathKey(std::string_view raw)
{
    std::string key(raw);
    Strings::Replace(key, "\\", "/");
    while (key.size() > 1 && key.ends_with('/'))
        key.pop_back();

#ifdef _WIN32
    Strings::ToLower(key);
#endif
    return key;
}

static bool IsLoaderAddonDirectory(std::string_view rawPath, const std::string& addonsPrefix)
{
    const std::string key = NormalizePathKey(rawPath);
    if (key != addonsPrefix && !key.starts_with(addonsPrefix + "/"))
        return false;

    std::error_code ec;
    const std::filesystem::path loaderBinary = Filesystem::FromUtf8(rawPath) / "bin" / WIN_LINUX("win64", "linuxsteamrt64") / WIN_LINUX("server.dll", "libserver.so");
    return std::filesystem::exists(loaderBinary, ec);
}

void FileSystemFix::Start()
{
    PROFILE_FUNCTION();

    const auto& filesystem = Filesystem::GetFilesystem();
    const std::string gamefolder_path = Filesystem::ToUtf8(filesystem.GetBasePath());
    const std::string swiftly_path = Filesystem::ToUtf8(filesystem.GetAbsolutePath(Context::GetContext().GetCorePath()));
    const std::string default_swiftly_path = Filesystem::ToUtf8(filesystem.GetAbsolutePath("addons/swiftlys2/"));

    // Remove both the active -sw_path core directory and any loader addon directory mounted ahead of
    // gamefolder_path in gameinfo.gi (e.g. default addons/swiftlys2 or a custom loader folder when
    // multi-instance servers share one gameinfo.gi and override -sw_path).
    Context::GetContext().GetFileSystem()->RemoveSearchPath(swiftly_path.c_str(), "GAME");
    Context::GetContext().GetFileSystem()->RemoveSearchPath(default_swiftly_path.c_str(), "GAME");

    CBufferStringGrowable<MAX_PATH> searchPathBuf;
    if (Context::GetContext().GetFileSystem()->GetSearchPath("GAME", GET_SEARCH_PATH_NO_PACK_FILES, searchPathBuf, 32))
    {
        const std::string gameFolderKey = NormalizePathKey(gamefolder_path);
        const std::string addonsPrefix = gameFolderKey + "/addons";
        std::vector<std::string> entries;
        Strings::ExplodeToVector(searchPathBuf.Get(), ";", entries);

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
                Context::GetContext().GetFileSystem()->RemoveSearchPath(entries[i].c_str(), "GAME");
        }
    }

    Context::GetContext().GetFileSystem()->RemoveSearchPaths("DEFAULT_WRITE_PATH");
    Context::GetContext().GetFileSystem()->AddSearchPath(gamefolder_path.c_str(), "DEFAULT_WRITE_PATH", PATH_ADD_TO_TAIL, SEARCH_PATH_PRIORITY_DEFAULT);
}
