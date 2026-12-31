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

#include <context/context.h>
#include <core/entrypoint.h>

#include <core/dll/extern.h>
#include <filesystem/filesystem.h>
#include <public/tier0/platform.h>
#include <profiler/profiler.h>
#include <s2binlib/s2binlib.h>

SW_API bool StartCore(CreateIFaceFn serverFactory, CreateIFaceFn engineFactory, S2BinLib004* s2BinLib, const char* gameFolder)
{
    PROFILE_FUNCTION();

    Filesystem::GetFilesystem().SetBasePath(Filesystem::FromUtf8(Plat_GetGameDirectory()) / Filesystem::FromUtf8(gameFolder));
    Context::GetContext().Initialize(serverFactory, engineFactory, s2BinLib, gameFolder);
    return g_SwiftlyCore.Load(BridgeKind_t::SwiftlyLoader);
}

SW_API bool StopCore()
{
    PROFILE_FUNCTION();

    return g_SwiftlyCore.Unload();
}