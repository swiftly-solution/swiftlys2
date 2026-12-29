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

#include "host.h"

#include <algorithm>
#include <filesystem>

#include <format>

#include <platform/platform.h>
#include <profiler/profiler.h>
#include <core/interfaces/interfaces.h>
#include <loggingsystem/loggingsystem.h>
#include <core/managed/host/dynlib.h>
#include <filesystem/filesystem.h>
#include <extension/impl/event/event_manager.h>
#include "extension.h"
#include "init.h"

namespace
{

struct ExtensionUpdateScope
{
    bool& updating;

    explicit ExtensionUpdateScope(bool& value): updating(value)
    {
        PROFILE_FUNCTION();

        updating = true;
    }

    ~ExtensionUpdateScope()
    {
        PROFILE_FUNCTION();

        updating = false;
    }
};

bool IsSameExtensionPath(const std::string& loaded_path, const std::filesystem::path& path)
{
    PROFILE_FUNCTION();

    std::error_code error;
    return loaded_path == Filesystem::ToUtf8(path) || std::filesystem::equivalent(Filesystem::FromUtf8(loaded_path), path, error);
}

}

CExtensionHost::~CExtensionHost()
{
    PROFILE_FUNCTION();

    UnloadExtensions();
}

void CExtensionHost::UnloadExtensions()
{
    PROFILE_FUNCTION();

    if (updating_extensions_)
        return;
    ExtensionUpdateScope update(updating_extensions_);

    while (!extensions_.empty())
    {
        auto ext = std::move(extensions_.back());
        extensions_.pop_back();
        ext.reset();
        NotifyAllExtensionsLoaded();
    }
}

void CExtensionHost::LoadExtensions(const std::filesystem::path& origin_path)
{
    PROFILE_FUNCTION();

    if (updating_extensions_)
        return;
    ExtensionUpdateScope update(updating_extensions_);

    const std::filesystem::path ext_folder = origin_path / "extensions";
    extensions_folder_ = ext_folder;
    if (!std::filesystem::is_directory(ext_folder))
    {
        NotifyAllExtensionsLoaded();
        return;
    }

    for (const auto& entry : std::filesystem::directory_iterator(ext_folder))
    {
        if (!entry.is_directory())
        {
            continue;
        }

        const auto id = Filesystem::ToUtf8(entry.path().filename());
        const auto module_path = entry.path() / Filesystem::FromUtf8(id + WIN_LINUX(".dll", ".so"));
        if (!std::filesystem::is_regular_file(module_path))
        {
            continue;
        }

        LoadExtensionFromPath(id, Filesystem::ToUtf8(module_path), false);
    }
    NotifyAllExtensionsLoaded();
}

bool CExtensionHost::LoadExtension(const std::string& id)
{
    PROFILE_FUNCTION();

    if (updating_extensions_ || id.empty() || extensions_folder_.empty())
    {
        return false;
    }

    ExtensionUpdateScope update(updating_extensions_);
    const auto module_path = extensions_folder_ / Filesystem::FromUtf8(id) / Filesystem::FromUtf8(id + WIN_LINUX(".dll", ".so"));
    if (!LoadExtensionFromPath(id, Filesystem::ToUtf8(module_path), true))
        return false;

    NotifyAllExtensionsLoaded();
    return true;
}

bool CExtensionHost::LoadExtensionFromPath(const std::string& path)
{
    PROFILE_FUNCTION();

    const auto module_path = Filesystem::FromUtf8(path);
    if (updating_extensions_ || !module_path.is_absolute())
        return false;

    const auto id = Filesystem::ToUtf8(module_path.stem());
    if (id.empty())
        return false;

    ExtensionUpdateScope update(updating_extensions_);
    if (!LoadExtensionFromPath(id, path, true))
        return false;

    NotifyAllExtensionsLoaded();
    return true;
}

bool CExtensionHost::LoadExtensionFromPath(const std::string& id, const std::string& path, bool hotreloaded)
{
    PROFILE_FUNCTION();

    std::error_code error;
    const auto module_path = std::filesystem::canonical(Filesystem::FromUtf8(path), error);
    if (error || !std::filesystem::is_regular_file(module_path, error))
    {
        LoggingSystem::GetLoggingSystem().Error("Extension", std::format("Extension path does not exist: {}\n", path));
        return false;
    }

    const auto normalized_path = Filesystem::ToUtf8(module_path);
    const auto it = std::find_if(extensions_.begin(), extensions_.end(), [&](const auto& ext) {
        return ext->GetId() == id || IsSameExtensionPath(ext->GetPath(), module_path);
    });
    if (it != extensions_.end())
    {
        LoggingSystem::GetLoggingSystem().Warning("Extension", std::format("Extension is already loaded: {}\n", id));
        return false;
    }

    void* lib = load_library(module_path.c_str());
    if (!lib)
    {
        LoggingSystem::GetLoggingSystem().Error("Extension", std::format("Failed to load extension: {}\n", path));
        return false;
    }

    sw_extension_init_fn init_fn = (sw_extension_init_fn)get_export(lib, "sw_extension_init");
    if (!init_fn)
    {
        LoggingSystem::GetLoggingSystem().Error("Extension", std::format("Extension missing entry function sw_extension_init: {}\n", path));
        unload_library(lib);
        return false;
    }

    auto ext = std::make_unique<Extension>(id, normalized_path, lib);
    ext->SetHotReloaded(hotreloaded);

    auto ctx = CreateContext(ext.get());

    int32_t status = init_fn(&ctx.api);
    ext->FinishInitialization();
    if (status != SW_OK)
    {
        LoggingSystem::GetLoggingSystem().Error("Extension", std::format("Extension initialization failed with status {}: {}\n", status, path));
        return false;
    }

    if (!ext->IsInitialized())
    {
        LoggingSystem::GetLoggingSystem().Warning("Extension", std::format("Extension is not properly initialized: {}\n", path));
    }

    extensions_.push_back(std::move(ext));
    return true;
}

bool CExtensionHost::UnloadExtension(const std::string& id)
{
    PROFILE_FUNCTION();

    if (updating_extensions_ || id.empty())
        return false;

    if (g_ExtensionEvent.IsInAsyncDispatch())
    {
        LoggingSystem::GetLoggingSystem().Error("Extension", std::format("Cannot synchronously unload extension '{}' from inside an async event callback.\n", id));
        return false;
    }

    const auto it = std::find_if(extensions_.begin(), extensions_.end(), [&](const auto& ext) { return ext->GetId() == id; });
    if (it == extensions_.end())
    {
        LoggingSystem::GetLoggingSystem().Warning("Extension", std::format("Extension is not loaded: {}\n", id));
        return false;
    }

    ExtensionUpdateScope update(updating_extensions_);
    auto ext = std::move(*it);
    extensions_.erase(it);
    ext.reset();
    NotifyAllExtensionsLoaded();
    return true;
}

bool CExtensionHost::UnloadExtensionFromPath(const std::string& path)
{
    PROFILE_FUNCTION();

    const auto module_path = Filesystem::FromUtf8(path);
    if (updating_extensions_ || !module_path.is_absolute())
        return false;

    std::error_code error;
    const auto normalized_path = std::filesystem::weakly_canonical(module_path, error);
    if (error)
        return false;

    const auto it = std::find_if(extensions_.begin(), extensions_.end(), [&](const auto& ext) { return IsSameExtensionPath(ext->GetPath(), normalized_path); });
    if (it == extensions_.end())
        return false;

    const auto id = (*it)->GetId();
    return UnloadExtension(id);
}

void CExtensionHost::NotifyAllExtensionsLoaded()
{
    PROFILE_FUNCTION();

    for (const auto& ext : extensions_)
        ext->OnAllExtensionsLoaded();
}

std::vector<ExtensionInfo> CExtensionHost::GetExtensions()
{
    PROFILE_FUNCTION();

    std::vector<ExtensionInfo> result;
    result.reserve(extensions_.size());
    for (const auto& ext : extensions_)
    {
        result.push_back({
            ext->GetId(),
            ext->GetName(),
            ext->GetVersion(),
            ext->GetAuthor(),
            ext->GetDescription(),
            ext->GetPath(),
            ext->IsInitialized()
        });
    }
    return result;
}

void* CExtensionHost::GetSharedPointer(const std::string& key)
{
    PROFILE_FUNCTION();

    const auto it = shared_pointers_.find(key);
    return it != shared_pointers_.end() ? it->second : nullptr;
}

void CExtensionHost::SetSharedPointer(const std::string& key, void* value)
{
    PROFILE_FUNCTION();

    shared_pointers_.insert_or_assign(key, value);
}

bool CExtensionHost::HasSharedPointer(const std::string& key)
{
    PROFILE_FUNCTION();

    return shared_pointers_.find(key) != shared_pointers_.end();
}

void CExtensionHost::RemoveSharedPointer(const std::string& key)
{
    PROFILE_FUNCTION();

    shared_pointers_.erase(key);
}
