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

#ifndef src_extension_host_h
#define src_extension_host_h

#include "extension.h"

#include <filesystem>
#include <memory>
#include <string>
#include <vector>
#include <unordered_map>

struct ExtensionInfo
{
    std::string id;
    std::string name;
    std::string version;
    std::string author;
    std::string description;
    std::string path;
    bool initialized;
};

class CExtensionHost
{
public:
    ~CExtensionHost();
    void LoadExtensions(const std::filesystem::path& origin_path);
    void UnloadExtensions();
    bool LoadExtension(const std::string& id);
    bool LoadExtensionFromPath(const std::string& path);
    bool UnloadExtension(const std::string& id);
    bool UnloadExtensionFromPath(const std::string& path);
    std::vector<ExtensionInfo> GetExtensions();
    void* GetSharedPointer(const std::string& key);
    void SetSharedPointer(const std::string& key, void* value);
    bool HasSharedPointer(const std::string& key);
    void RemoveSharedPointer(const std::string& key);
private:
    bool LoadExtensionFromPath(const std::string& id, const std::string& path, bool hotreloaded);
    void NotifyAllExtensionsLoaded();

    std::filesystem::path extensions_folder_;
    std::vector<std::unique_ptr<Extension>> extensions_;
    std::unordered_map<std::string, void*> shared_pointers_;
    bool updating_extensions_ = false;

};

#endif
